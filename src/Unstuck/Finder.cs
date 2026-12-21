using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.AI;

namespace UnstuckMod
{
    /// <summary>Where to put a stuck player. In the ship (or in orbit): their own spawn spot, as the game picks it at the start
    /// of a round. Elsewhere: the nearest navmesh point on the player's own side (outside, or inside the facility) that has a
    /// floor under it, room for the player to stand, and a walkable path to an entrance on that side (or the ship, outside).
    /// The path check keeps players off navmesh islands (roofs, sealed pockets) and on their own side of the entrances.</summary>
    internal static class Finder
    {
        internal struct Spot { public Vector3 To; public Place Place; public How How; }

        static readonly Vector3[] Directions = Enumerable.Range(0, 8).Select(i => Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward).ToArray();
        static readonly float[] Rings = { 1.5f, 3f, 5f, 8f, 12f, 17f, 23f, 30f, 40f, 50f, 60f };
        const int MaxPathChecks = 16;

        static int Mask => StartOfRound.Instance.collidersAndRoomMaskAndDefault;

        internal static bool InShip(PlayerControllerB p, Vector3 at)
        {
            var sor = StartOfRound.Instance;
            if (sor.inShipPhase || p.isInHangarShipRoom) return true;
            return p.isInElevator && sor.shipInnerRoomBounds != null && sor.shipInnerRoomBounds.bounds.Contains(at);
        }

        internal static Spot? Find(PlayerControllerB p, Vector3 from)
        {
            var sor = StartOfRound.Instance;
            if (InShip(p, from)) return ShipSpawn(p);

            bool inside = p.isInsideFactory;
            float radius = Plugin.SearchRadius.Value;
            var refs = References(inside);
            var path = new NavMeshPath();
            int pathChecks = 0;
            foreach (var c in Candidates(from, radius))
            {
                if (!Standable(p, c, out var ground)) continue;
                if (refs.Count > 0)
                {
                    if (pathChecks++ >= MaxPathChecks) break;
                    if (!refs.Any(r => NavMesh.CalculatePath(c, r, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete)) continue;
                }
                var to = ground + Vector3.up * 0.05f;
                // outside, the nearest floor can be the ship's own: then the player is in the ship
                if (!inside && sor.shipInnerRoomBounds != null && sor.shipInnerRoomBounds.bounds.Contains(to + Vector3.up * 0.25f))
                    return new Spot { To = to, Place = Place.Ship, How = How.NearestGround };
                return new Spot { To = to, Place = inside ? Place.Inside : Place.Outside, How = How.NearestGround };
            }

            if (!Plugin.EntranceIfNoGround.Value) return null;
            var main = MainEntrance(inside);
            if (main != null) return new Spot { To = main.Value, Place = inside ? Place.Inside : Place.Outside, How = How.MainEntrance };
            return inside ? (Spot?)null : ShipSpawn(p);
        }

        static Spot ShipSpawn(PlayerControllerB p)
        {
            var sor = StartOfRound.Instance;
            int n = sor.playerSpawnPositions.Length;
            // the game's own pick: the player's spot, or a free one nearby when something stands on it
            var at = sor.GetPlayerSpawnPosition((int)p.playerClientId % n);
            return new Spot { To = at, Place = Place.Ship, How = How.ShipSpawn };
        }

        /// <summary>Navmesh points near <paramref name="from"/>, nearest first, within <paramref name="radius"/>.</summary>
        static IEnumerable<Vector3> Candidates(Vector3 from, float radius)
        {
            var found = new List<Vector3>();
            void Add(Vector3 start, float reach)
            {
                if (!NavMesh.SamplePosition(start, out var hit, reach, NavMesh.AllAreas)) return;
                if (Vector3.Distance(hit.position, from) > radius) return;
                if (found.Any(f => (f - hit.position).sqrMagnitude < 0.25f)) return;
                found.Add(hit.position);
            }
            Add(from, radius);   // the nearest of all
            foreach (var dy in new[] { 0f, 1.5f, -1.5f, 3f, -3f }) Add(from + Vector3.up * dy, 2f);
            foreach (var r in Rings)
            {
                if (r > radius) break;
                foreach (var d in Directions) Add(from + d * r, Mathf.Max(2f, r * 0.4f));
            }
            return found.OrderBy(f => Vector3.Distance(f, from));
        }

        /// <summary>A floor right under the point (not too steep) and room for the player's capsule above it.</summary>
        internal static bool Standable(PlayerControllerB p, Vector3 point, out Vector3 ground)
        {
            ground = point;
            if (!Physics.Raycast(point + Vector3.up * 1f, Vector3.down, out var hit, 2.5f, Mask, QueryTriggerInteraction.Ignore)) return false;
            if (hit.normal.y < 0.6f) return false;
            ground = hit.point;
            var cc = p != null ? p.thisController : null;
            float r = cc != null ? cc.radius * 0.9f : 0.35f;
            float h = cc != null ? cc.height : 2.4f;
            var bottom = ground + Vector3.up * (r + 0.1f);
            var top = ground + Vector3.up * Mathf.Max(r + 0.1f, h - r);
            return !Physics.CheckCapsule(bottom, top, r, Mask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Navmesh points a reachable spot must have a path to: every entrance's standing point on that side
        /// (main entrance and fire exits) and, outside, the ship's door.</summary>
        static List<Vector3> References(bool inside)
        {
            var list = new List<Vector3>();
            foreach (var e in Object.FindObjectsOfType<EntranceTeleport>())
            {
                // an entrance's own point is on its own side: isEntranceToBuilding = the door outside
                if (e == null || e.entrancePoint == null || e.isEntranceToBuilding == inside) continue;
                if (NavMesh.SamplePosition(e.entrancePoint.position, out var hit, 4f, NavMesh.AllAreas)) list.Add(hit.position);
            }
            var door = StartOfRound.Instance.shipDoorNode;
            if (!inside && door != null && NavMesh.SamplePosition(door.position, out var dh, 4f, NavMesh.AllAreas)) list.Add(dh.position);
            return list;
        }

        /// <summary>The main entrance's standing point on the player's side, if this moon has one.</summary>
        static Vector3? MainEntrance(bool inside)
        {
            foreach (var e in Object.FindObjectsOfType<EntranceTeleport>())
                if (e != null && e.entranceId == 0 && e.entrancePoint != null && e.isEntranceToBuilding != inside)
                    return e.entrancePoint.position;
            return null;
        }

        /// <summary>The reverb the main entrance gives a player arriving on this side (-1 if none).</summary>
        internal static int EntranceReverb(bool inside)
        {
            // the door you go through sets the reverb of where you arrive: the door outside leads inside
            foreach (var e in Object.FindObjectsOfType<EntranceTeleport>())
                if (e != null && e.entranceId == 0 && e.isEntranceToBuilding == inside) return e.audioReverbPreset;
            return -1;
        }
    }
}
