using System;
using System.Collections.Generic;
using GameNetcodeStuff;
using UnityEngine;

namespace UnstuckMod
{
    /// <summary>For other mods. Soft-depend on <c>nine78.unstuck</c> and only touch this class when it's loaded.</summary>
    public static class Api
    {
        internal static readonly List<Func<PlayerControllerB, string>> vetoes = new List<Func<PlayerControllerB, string>>();

        /// <summary>Fires on every game after a player was moved by /stuck: the player, where from, where to.</summary>
        public static event Action<PlayerControllerB, Vector3, Vector3> Moved;

        /// <summary>Host only: a check run on every /stuck request. Return a reason (logged) to turn it down, or null to allow it.
        /// For example, a mod with its own trap room can keep players in it.</summary>
        public static void AddVeto(Func<PlayerControllerB, string> veto) { if (veto != null) vetoes.Add(veto); }

        public static void RemoveVeto(Func<PlayerControllerB, string> veto) => vetoes.Remove(veto);

        /// <summary>Ask the host to move the local player, exactly as typing /stuck does (the same checks and cooldown).
        /// False when it couldn't be asked (no game, dead, or already waiting for an answer).</summary>
        public static bool Request() => Chat.Ask();

        internal static void RaiseMoved(PlayerControllerB p, Vector3 from, Vector3 to)
        {
            try { Moved?.Invoke(p, from, to); }
            catch (Exception e) { Plugin.Log.LogWarning("An Unstuck Moved listener threw: " + e); }
        }
    }
}
