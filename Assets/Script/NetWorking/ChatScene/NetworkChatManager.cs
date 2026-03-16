using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Script.NetWorking.ChatScene
{
    public class NetworkChatManager : NetworkBehaviour
    {
        public static NetworkChatManager Instance;
        public List<ulong> ClientsID = new List<ulong>();

        public List<Player> NetworkObjects = new List<Player>();
        
        public Dictionary<ulong, string> PlayerNames = new Dictionary<ulong, string>();


        // Start is called once before the first execution of Update after the MonoBehaviour is created

        private void Awake()
        {
            Instance = this;
        }

        private void OnDisable()
        {
            if (NetworkManager != null)
            {
                NetworkManager.OnServerStarted -= NetworkManagerOnOnServerStarted;
                NetworkManager.OnServerStopped -= NetworkManagerOnOnServerStopped;
            }
        }

        void Start()
        {
            NetworkManager.OnServerStarted += NetworkManagerOnOnServerStarted;
            NetworkManager.OnServerStopped += NetworkManagerOnOnServerStopped;
        }

        private void NetworkManagerOnOnServerStopped(bool wasHost)
        {
            NetworkManager.OnClientConnectedCallback -= NetworkManagerOnOnClientConnectedCallback;
            NetworkManager.OnClientDisconnectCallback -= NetworkManagerOnOnClientDisconnectCallback;
        }

        private void NetworkManagerOnOnServerStarted()
        {
            NetworkManager.OnClientConnectedCallback += NetworkManagerOnOnClientConnectedCallback;
            NetworkManager.OnClientDisconnectCallback += NetworkManagerOnOnClientDisconnectCallback;
        }

        private void NetworkManagerOnOnClientDisconnectCallback(ulong obj)
        {
            ClientsID.Remove(obj);
            string nameToShow = PlayerNames.ContainsKey(obj) ? PlayerNames[obj] : $"Player_{obj}";
            PlayerNames.Remove(obj);
            SendPlayerListUpdated();
            ChatBoxMessage clientDisconnectMsg = new ChatBoxMessage()
            {
                PlayerTarget = "All", PlayerFrom = "System", TextColor = 1, Text = $"Player {nameToShow} has left the chat."
            };
            SendMessage(clientDisconnectMsg);
        }

        private void NetworkManagerOnOnClientConnectedCallback(ulong obj)
        {
            if (!ClientsID.Contains(obj))
            {
                ClientsID.Add(obj);
            }
        }

        public void SubmitPlayerName(ulong id, string playerName)
        {
            if (!ClientsID.Contains(id)) ClientsID.Add(id);
            if (!PlayerNames.ContainsKey(id)) PlayerNames.Add(id, playerName);
            
            else PlayerNames[id] = playerName;
            
            ChatBoxMessage clientConnectMsg = new ChatBoxMessage()
            {
                PlayerTarget = "All",
                PlayerFrom = "System",
                TextColor = 2,
                Text = $"Player {playerName} has joined the chat.",
            };
            SendMessage(clientConnectMsg);
            SendPlayerListUpdated();
        }

        private void SendPlayerListUpdated()
        {
            List<PlayerNetworkData> playerList = new List<PlayerNetworkData>();
            foreach (ulong id in ClientsID)
            {
                string name = PlayerNames.ContainsKey(id) ? PlayerNames[id] : $"Player_{id}";
                PlayerNetworkData data = new PlayerNetworkData(id, name);
                playerList.Add(data);
            }

            foreach (var player in NetworkObjects)
            {
                player.UpdatePlayerNamesRpc(playerList.ToArray());
            }
        }

        public void SendMessage(ChatBoxMessage e)
        {
            // Send message to target player
            if (e.PlayerTarget != "All")
            {
                foreach (var player in NetworkObjects)
                {
                    string playerIDStr = player.OwnerClientId.ToString();
                    PlayerNames.TryGetValue(player.OwnerClientId, out string senderName);
                    if (playerIDStr == e.PlayerTarget || senderName == e.PlayerFrom)
                    {
                        player.DisplayMessageRpc(e);
                    }
                }
            }
            else
            {
                foreach (var player in NetworkObjects)
                {
                    player.DisplayMessageRpc(e);
                }
            }
        }

        public void KickPlayer(ulong clientID)
        {
            if (!IsServer) return;
            if (clientID == NetworkManager.ServerClientId) return;
            NetworkManager.DisconnectClient(clientID);
            ChatBoxMessage clientKickedMsg = new ChatBoxMessage()
            {
                PlayerTarget = "All",
                PlayerFrom = "System",
                TextColor = 1,
                Text = $"Player {PlayerNames[clientID]} has been kicked from the chat.",
            };
            SendMessage(clientKickedMsg);
        }
    }
}