using Unity.Netcode;

namespace Script.NetWorking.ChatScene
{
    public struct PlayerNetworkData : INetworkSerializable
    {
        public ulong PlayerID;
        public string PlayerName;

        public PlayerNetworkData(ulong id, string name)
        {
            PlayerID = id;
            PlayerName = name;
        }
        
        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref PlayerID);
            serializer.SerializeValue(ref PlayerName);
        }
    }
}