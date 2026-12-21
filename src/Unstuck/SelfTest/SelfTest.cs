using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace UnstuckMod
{
    /// <summary>Debug builds only (never in a release): type "/stuck selftest" in chat as the host, landed (standing anywhere) or in orbit.
    /// The finder is run from 30 spots around you: in the floor, in the air, shifted into walls. Each answer must be solid
    /// ground (floor under it, room to stand) on your side, within the search radius, or the main entrance.
    /// In orbit it checks instead that the host turns /stuck down with "InOrbit".
    /// Log lines start with "UNSTUCK TEST"; the last one says how many passed. Nobody is moved.</summary>
    [HarmonyPatch]
    internal static class SelfTest
    {
        [HarmonyPatch(typeof(HUDManager), "SubmitChat_performed"), HarmonyPrefix, HarmonyPriority(Priority.First)]
        static void Submit(HUDManager __instance)
        {
            var text = __instance?.chatTextField?.text?.Trim().ToLowerInvariant();
            if (text != "/stuck selftest") return;
            __instance.chatTextField.text = "";
            Run();
        }

        static void Run()
        {
            var me = GameNetworkManager.Instance?.localPlayerController;
            if (me == null || !Net.IsHost) { Plugin.Log.LogWarning("UNSTUCK TEST needs the host's own player"); return; }
            if (StartOfRound.Instance.inShipPhase)
            {
                var why = Host.Check(me, (int)me.playerClientId, out _);
                bool okOrbit = why == Why.InOrbit;
                Plugin.Log.LogInfo($"UNSTUCK TEST orbit: the host answers {(why == null ? "allowed" : why.ToString())}: {(okOrbit ? "pass" : "FAIL")}");
                Plugin.Log.LogInfo($"UNSTUCK TEST done: {(okOrbit ? 1 : 0)}/1 passed");
                HUDManager.Instance?.DisplayTip(Chat.Header, $"Self-test (orbit): {(okOrbit ? "pass" : "FAIL")}. Details in the log.", !okOrbit);
                return;
            }
            var rng = new System.Random(81);
            var origin = me.transform.position;
            int pass = 0, total = 30;
            for (int i = 0; i < total; i++)
            {
                var off = i == 0 ? Vector3.zero : new Vector3((float)rng.NextDouble() * 8f - 4f, (float)rng.NextDouble() * 4f - 2f, (float)rng.NextDouble() * 8f - 4f);
                var from = origin + off;
                var spot = Finder.Find(me, from);
                bool ok;
                string why;
                if (spot == null) { ok = false; why = "nothing found"; }
                else if (spot.Value.How == How.NearestGround)
                {
                    bool ground = Finder.Standable(me, spot.Value.To + Vector3.up * 0.1f, out _);
                    bool near = Vector3.Distance(spot.Value.To, from) <= Plugin.SearchRadius.Value + 1f;
                    bool side = spot.Value.Place == Place.Ship || (spot.Value.Place == Place.Inside) == me.isInsideFactory;
                    ok = ground && near && side;
                    why = $"ground {ground}, within radius {near}, same side {side}";
                }
                else { ok = true; why = spot.Value.How.ToString(); }
                if (ok) pass++;
                Plugin.Log.LogInfo($"UNSTUCK TEST {i}: from {from} -> {(spot == null ? "none" : spot.Value.To + " " + spot.Value.Place + " " + spot.Value.How)}: {(ok ? "pass" : "FAIL")} ({why})");
            }
            Plugin.Log.LogInfo($"UNSTUCK TEST done: {pass}/{total} passed");
            HUDManager.Instance?.DisplayTip(Chat.Header, $"Self-test: {pass}/{total} passed. Details in the log.", pass != total);
        }
    }
}
