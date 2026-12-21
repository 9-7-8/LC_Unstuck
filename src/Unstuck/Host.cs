using System.Collections.Generic;
using GameNetcodeStuff;
using UnityEngine;

namespace UnstuckMod
{
    /// <summary>The host's side: checks a /stuck request, finds where to put the player (<see cref="Finder"/>) and sends
    /// the move to everyone. Only the host's settings count here.</summary>
    internal static class Host
    {
        /// <summary>When each player (by player number) was last moved, in real time.</summary>
        static readonly Dictionary<int, float> lastMove = new Dictionary<int, float>();

        internal static void Reset() => lastMove.Clear();

        /// <param name="client">The Netcode client that asked.</param>
        /// <param name="reported">Where that client's own game has its player (more exact than the host's copy).</param>
        internal static void Handle(ulong client, Vector3 reported)
        {
            var sor = StartOfRound.Instance;
            if (sor == null) return;
            PlayerControllerB p = null;
            foreach (var q in sor.allPlayerScripts)
                if (q != null && q.actualClientId == client && (q.isPlayerControlled || q.isPlayerDead)) { p = q; break; }
            if (p == null) { Plugin.Log.LogWarning($"/stuck from client {client}, who controls no player: ignored"); return; }
            int index = (int)p.playerClientId;

            var why = Check(p, index, out float wait);
            if (why == null)
            {
                // the asking game's own position, unless it's far from where the host sees them (a stale or made-up one)
                var from = Vector3.Distance(reported, p.transform.position) <= 10f ? reported : p.transform.position;
                var spot = Finder.Find(p, from);
                if (spot == null) why = Why.NoGround;
                else
                {
                    lastMove[index] = Time.realtimeSinceStartup;
                    Plugin.Log.LogInfo($"/stuck: moving {p.playerUsername} (player {index}) {spot.Value.How} {Vector3.Distance(from, spot.Value.To):0.0} m, from {from} to {spot.Value.To} ({spot.Value.Place})");
                    Net.Move(index, spot.Value.To, spot.Value.Place, spot.Value.How);
                    return;
                }
            }
            Plugin.Log.LogInfo($"/stuck from {p.playerUsername} (player {index}) turned down: {why}" + (why == Why.Cooldown ? $" ({wait:0} s left)" : ""));
            Net.TurnDown(client, why.Value, wait);
        }

        internal static Why? Check(PlayerControllerB p, int index, out float wait)
        {
            wait = 0f;
            var sor = StartOfRound.Instance;
            if (!Plugin.On) return Why.Off;
            if (p.isPlayerDead || !p.isPlayerControlled) return Why.Dead;
            if (p.inAnimationWithEnemy != null) return Why.HeldByMonster;
            if (p.inVehicleAnimation) return Why.InVehicle;
            // landing or taking off: the ship and everyone in it are moving
            if (sor.shipIsLeaving || (!sor.inShipPhase && !sor.shipHasLanded)) return Why.ShipMoving;
            // in orbit there's nothing to get stuck on that the spawn spot would fix: turned down (the owner's pick, 2026-12-20)
            if (sor.inShipPhase) return Why.InOrbit;
            if (Finder.InShip(p, p.transform.position) && !Plugin.InShip.Value) return Why.InShipOff;
            foreach (var veto in Api.vetoes)
            {
                string no = null;
                try { no = veto(p); } catch (System.Exception e) { Plugin.Log.LogWarning("A /stuck veto threw: " + e); }
                if (!string.IsNullOrEmpty(no)) { Plugin.Log.LogInfo($"/stuck vetoed by another mod: {no}"); return Why.Vetoed; }
            }
            if (lastMove.TryGetValue(index, out var last))
            {
                wait = last + Plugin.CooldownSeconds.Value - Time.realtimeSinceStartup;
                if (wait > 0f) return Why.Cooldown;
            }
            return null;
        }
    }
}
