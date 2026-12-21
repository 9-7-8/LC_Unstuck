using GameNetcodeStuff;
using UnityEngine;

namespace UnstuckMod
{
    /// <summary>Moves a player on this game, the way the game's own entrances and teleporters do: the inside/outside/ship
    /// flags (and those of the items they carry), the reverb, the lighting and voice effects, then
    /// <see cref="PlayerControllerB.TeleportPlayer"/>. Runs on every game, so the others see the player jump there instead
    /// of gliding; the player's own game is the one that really moves them.</summary>
    internal static class Mover
    {
        internal static void Apply(int index, Vector3 to, Place place, How how)
        {
            var sor = StartOfRound.Instance;
            if (sor == null || index < 0 || index >= sor.allPlayerScripts.Length) return;
            var p = sor.allPlayerScripts[index];
            if (p == null || p.isPlayerDead || !p.isPlayerControlled) return;
            bool local = p == GameNetworkManager.Instance?.localPlayerController;
            bool inside = place == Place.Inside, ship = place == Place.Ship;
            bool changed = p.isInsideFactory != inside || p.isInHangarShipRoom != ship;
            var from = p.transform.position;

            // no fall damage from the speed they had (falling through the map, say)
            p.averageVelocity = 0f;
            p.velocityLastFrame = Vector3.zero;
            p.fallValue = 0f;
            p.fallValueUncapped = 0f;
            p.takingFallDamage = false;

            p.isInElevator = ship;
            p.isInHangarShipRoom = ship;
            p.isInsideFactory = inside;
            foreach (var item in p.ItemSlots)
                if (item != null) item.isInFactory = inside;
            if (p.ItemOnlySlot != null) p.ItemOnlySlot.isInFactory = inside;
            if (changed && p.isHoldingObject && p.currentlyHeldObjectServer != null)
                p.SetItemInElevator(ship, ship, p.currentlyHeldObjectServer);

            p.TeleportPlayer(to);

            if (changed)
            {
                // reverb: the game's ship preset (3) and facility preset (2), as the teleporters use; outside, the main entrance's
                int preset = ship ? 3 : Finder.EntranceReverb(inside);
                if (preset < 0 && inside) preset = 2;
                var presets = Object.FindObjectOfType<AudioReverbPresets>();
                if (presets != null && preset >= 0 && preset < presets.audioPresets.Length)
                    presets.audioPresets[preset].ChangeAudioReverbForPlayer(p);
                if (ship) sor.SetPlayerSafeInShip();
                sor.UpdatePlayerVoiceEffects();
            }
            if (local && TimeOfDay.Instance != null)
            {
                TimeOfDay.Instance.insideLighting = inside || ship;
                TimeOfDay.Instance.SetInsideLightingDimness(doNotLerp: true, setValueTo: inside || ship);
            }
            if (local) Chat.Moved(Vector3.Distance(from, to), how);
            Plugin.Log.LogInfo($"Moved {p.playerUsername} (player {index}) to {to} ({place}, {how})" + (local ? ", this game's player" : ""));
            Api.RaiseMoved(p, from, to);
        }
    }
}
