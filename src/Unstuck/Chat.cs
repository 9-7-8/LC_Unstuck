using System.Collections;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UnstuckMod
{
    /// <summary>The /stuck command. A prefix on <c>HUDManager.SubmitChat_performed</c> takes the line out of the chat box
    /// before the game sends it, so nobody else sees it, then asks the host. Answers show as the game's own tip pop-up.</summary>
    [HarmonyPatch]
    internal static class Chat
    {
        internal const string Header = "Unstuck";
        static float askedAt = -1f;

        internal static void Reset() => askedAt = -1f;

        internal static bool IsCommand(string text)
        {
            var t = (text ?? "").Trim().ToLowerInvariant();
            return t == "/stuck" || t == "/unstuck";
        }

        [HarmonyPatch(typeof(HUDManager), "SubmitChat_performed"), HarmonyPrefix]
        static void Submit(HUDManager __instance)
        {
            if (!Plugin.On || __instance?.chatTextField == null || !IsCommand(__instance.chatTextField.text)) return;
            var me = GameNetworkManager.Instance?.localPlayerController;
            if (me == null || !me.isTypingChat) return;
            __instance.chatTextField.text = "";   // the game sends nothing for an empty line and just closes the chat
            if (me.isPlayerDead)
            {
                // the game skips closing the chat for dead players: close it here
                me.isTypingChat = false;
                EventSystem.current?.SetSelectedGameObject(null);
                if (__instance.typingIndicator != null) __instance.typingIndicator.enabled = false;
                TurnedDown(Why.Dead, 0f);
                return;
            }
            Ask(__instance);
        }

        /// <summary>Ask for a move for the local player (the chat command, or <see cref="Api.Request"/>).</summary>
        internal static bool Ask(MonoBehaviour runner = null)
        {
            var me = GameNetworkManager.Instance?.localPlayerController;
            if (me == null || !Net.Connected) return false;
            if (me.isPlayerDead) { TurnedDown(Why.Dead, 0f); return false; }
            if (askedAt >= 0f && Time.realtimeSinceStartup - askedAt < 5f) return false;   // still waiting for the host
            askedAt = Time.realtimeSinceStartup;
            Plugin.Log.LogInfo("/stuck: asking the host to move this game's player from " + me.transform.position);
            Net.Request(me.transform.position);
            (runner ?? HUDManager.Instance)?.StartCoroutine(WaitForHost(askedAt));
            return true;
        }

        static IEnumerator WaitForHost(float asked)
        {
            yield return new WaitForSecondsRealtime(5f);
            if (askedAt != asked) yield break;   // answered
            askedAt = -1f;
            Tip("No answer from the host. The host needs Unstuck installed for /stuck to work.", true);
        }

        internal static void Moved(float metres, How how)
        {
            askedAt = -1f;
            switch (how)
            {
                case How.ShipSpawn: Tip("Moved to your spot in the ship."); break;
                case How.MainEntrance: Tip("No solid ground near you. Moved to the main entrance."); break;
                default: Tip($"Moved to solid ground, {metres:0.0} m away."); break;
            }
        }

        internal static void TurnedDown(Why why, float wait)
        {
            askedAt = -1f;
            string text;
            switch (why)
            {
                case Why.Off: text = "The host has /stuck turned off."; break;
                case Why.Dead: text = "Dead players can't use /stuck."; break;
                case Why.HeldByMonster: text = "Can't move you while something has hold of you."; break;
                case Why.InVehicle: text = "Get out of the vehicle first."; break;
                case Why.ShipMoving: text = "Wait until the ship has landed."; break;
                case Why.InShipOff: text = "The host has /stuck turned off in the ship."; break;
                case Why.Cooldown: text = $"Wait {Mathf.CeilToInt(wait)} s before using /stuck again."; break;
                case Why.InOrbit: text = "Not in orbit. /stuck works once the ship has landed."; break;
                case Why.NoGround: text = "No solid ground found near you."; break;
                default: text = "Not right now."; break;
            }
            Tip(text, true);
        }

        static void Tip(string text, bool warning = false) => HUDManager.Instance?.DisplayTip(Header, text, warning);
    }
}
