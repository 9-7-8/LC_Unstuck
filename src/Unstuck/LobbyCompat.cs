using System;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using BepInEx.Logging;

namespace UnstuckMod
{
    /// <summary>LobbyCompatibility support (soft dependency): lobbies list this mod as needed by the host and optional for guests (a guest without it can't use /stuck, and sees a moved player glide rather than jump).
    /// Only <see cref="Register"/> touches LobbyCompatibility's types, and only when it's installed.</summary>
    internal static class LobbyCompat
    {
        internal const string Guid = "BMX.LobbyCompatibility";

        internal static void TryRegister(ManualLogSource log)
        {
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
            try { Register(); }
            catch (Exception e) { log.LogWarning("Couldn't register with LobbyCompatibility: " + e.Message); }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static void Register() =>
            LobbyCompatibility.Features.PluginHelper.RegisterPlugin(Plugin.Guid, new Version(Plugin.Version),
                LobbyCompatibility.Enums.CompatibilityLevel.ClientOptional, LobbyCompatibility.Enums.VersionStrictness.Minor);
    }
}
