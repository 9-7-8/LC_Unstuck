using HarmonyLib;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace UnstuckMod
{
    /// <summary>The three named messages. A guest asks the host (<c>nine78.unstuck.ask</c>, with where the guest's own game
    /// has them); the host checks the request (<see cref="Host"/>) and either tells everyone to move that player
    /// (<c>nine78.unstuck.move</c>) or tells the guest why not (<c>nine78.unstuck.no</c>). A move is only taken from the host.</summary>
    [HarmonyPatch]
    internal static class Net
    {
        const string Ask = "nine78.unstuck.ask", MoveMsg = "nine78.unstuck.move", No = "nine78.unstuck.no";

        static NetworkManager NM => NetworkManager.Singleton;
        internal static bool IsHost => NM != null && NM.IsServer;
        internal static bool Connected => NM != null && NM.IsListening;

        [HarmonyPatch(typeof(StartOfRound), "Start"), HarmonyPostfix]
        static void Started()
        {
            Host.Reset();
            Chat.Reset();
            var mm = NM?.CustomMessagingManager;
            if (mm == null) return;
            if (NM.IsServer)
                mm.RegisterNamedMessageHandler(Ask, (sender, r) =>
                {
                    r.ReadValueSafe(out Vector3 pos);
                    Host.Handle(sender, pos);
                });
            mm.RegisterNamedMessageHandler(MoveMsg, (sender, r) =>
            {
                if (sender != NetworkManager.ServerClientId) return;   // only the host moves players
                r.ReadValueSafe(out int player);
                r.ReadValueSafe(out Vector3 to);
                r.ReadValueSafe(out byte place);
                r.ReadValueSafe(out byte how);
                Mover.Apply(player, to, (Place)place, (How)how);
            });
            mm.RegisterNamedMessageHandler(No, (sender, r) =>
            {
                if (sender != NetworkManager.ServerClientId) return;
                r.ReadValueSafe(out byte why);
                r.ReadValueSafe(out float wait);
                Chat.TurnedDown((Why)why, wait);
            });
        }

        /// <summary>The local player typed /stuck: the host handles its own request at once; a guest asks the host.</summary>
        internal static void Request(Vector3 myPosition)
        {
            if (IsHost) { Host.Handle(NM.LocalClientId, myPosition); return; }
            using (var w = new FastBufferWriter(32, Allocator.Temp))
            {
                w.WriteValueSafe(myPosition);
                NM.CustomMessagingManager.SendNamedMessage(Ask, NetworkManager.ServerClientId, w, NetworkDelivery.Reliable);
            }
        }

        /// <summary>Host: move a player on every game, the host's own first.</summary>
        internal static void Move(int player, Vector3 to, Place place, How how)
        {
            Mover.Apply(player, to, place, how);
            using (var w = new FastBufferWriter(64, Allocator.Temp))
            {
                w.WriteValueSafe(player);
                w.WriteValueSafe(to);
                w.WriteValueSafe((byte)place);
                w.WriteValueSafe((byte)how);
                foreach (var id in NM.ConnectedClientsIds)
                    if (id != NetworkManager.ServerClientId)
                        NM.CustomMessagingManager.SendNamedMessage(MoveMsg, id, w, NetworkDelivery.Reliable);
            }
        }

        /// <summary>Host: tell the player who asked why the move was turned down.</summary>
        internal static void TurnDown(ulong client, Why why, float wait)
        {
            if (client == NM.LocalClientId) { Chat.TurnedDown(why, wait); return; }
            using (var w = new FastBufferWriter(16, Allocator.Temp))
            {
                w.WriteValueSafe((byte)why);
                w.WriteValueSafe(wait);
                NM.CustomMessagingManager.SendNamedMessage(No, client, w, NetworkDelivery.Reliable);
            }
        }
    }

    internal enum Place : byte { Outside, Inside, Ship }
    internal enum How : byte { NearestGround, MainEntrance, ShipSpawn }
    internal enum Why : byte { Off, Dead, HeldByMonster, InVehicle, ShipMoving, InShipOff, Cooldown, NoGround, Vetoed, InOrbit }
}
