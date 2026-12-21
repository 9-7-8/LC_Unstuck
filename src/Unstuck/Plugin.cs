using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace UnstuckMod
{
    /// <summary>Unstuck: type /stuck in chat and the host moves you to the nearest solid ground you can walk from
    /// (a navmesh point near you, outside or inside the facility; your spawn spot when you're in the ship).
    /// The chat line is never sent to the others. The host checks every request (alive, not mid-animation, cooldown).</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(LethalConfigSupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(LobbyCompat.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.unstuck", Name = "Unstuck", Version = "0.1.1";
        internal const string Description = "Type /stuck in chat to be moved to the nearest solid ground you can walk from, outside or inside the facility. The host checks each request; there's a cooldown.";
        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled, InShip, EntranceIfNoGround;
        internal static ConfigEntry<int> CooldownSeconds;
        internal static ConfigEntry<float> SearchRadius;

        internal static bool On => Enabled == null || Enabled.Value;

        void Awake()
        {
            Log = Logger;
            Enabled = Config.Bind("General", "Enabled", true,
                "The mod's main switch. On your own game: whether /stuck works when you type it (off: the line goes to chat as normal text). " +
                "On the host: whether the host accepts anyone's /stuck.");
            CooldownSeconds = Config.Bind("General", "CooldownSeconds", 30, new ConfigDescription(
                "Host only: how long each player waits between two /stuck moves, in seconds. 0 = no wait. A request turned down doesn't start the wait.",
                new AcceptableValueRange<int>(0, 600)));
            SearchRadius = Config.Bind("General", "SearchRadius", 20f, new ConfigDescription(
                "Host only: how far from the player to look for solid ground, in metres. The nearest spot that has a floor, room to stand, " +
                "and a walkable way to the main entrance (or the ship) wins.",
                new AcceptableValueRange<float>(5f, 60f)));
            EntranceIfNoGround = Config.Bind("General", "MainEntranceIfNoGround", true,
                "Host only: when there's no solid ground within SearchRadius, move the player to the main entrance on their side " +
                "(just inside it when they're in the facility, just outside it when they're outside). Off: the request is turned down.");
            InShip = Config.Bind("General", "AllowInShip", true,
                "Host only: /stuck works in the ship while it's landed on a moon; it moves the player to their own spawn spot in the ship, " +
                "where the game puts players at the start of a round. Off: turned down in the landed ship. In orbit /stuck is always turned down.");

            LethalConfigSupport.TryRegister(Config, Description, Logger,
                "General/Enabled", "General/CooldownSeconds", "General/SearchRadius", "General/MainEntranceIfNoGround", "General/AllowInShip");
            LobbyCompat.TryRegister(Logger);
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo($"{Name} {Version} loaded");
        }
    }
}
