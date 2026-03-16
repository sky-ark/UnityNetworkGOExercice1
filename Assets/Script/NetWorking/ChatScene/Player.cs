using Unity.Netcode;
using UnityEngine;

namespace Script.NetWorking.ChatScene
{
    public class Player : NetworkBehaviour
    {
        public static Player LocalPlayerInstance;
        private ChatBoxManager _chatBoxManager;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            _chatBoxManager = ChatBoxManager.Instance;
            NetworkChatManager.Instance?.NetworkObjects.Add(this);
            if (IsOwner && _chatBoxManager != null)
            {
                LocalPlayerInstance = this;
                _chatBoxManager.gameObject.SetActive(true);
                _chatBoxManager.OnMessageSend += ChatBoxManagerOnOnMessageSend;
                string myName = NetworkPanelHandler.PlayerName;
                UpdateOwnName(myName);
                SubmitNameRpc(myName);
                if (ChatBoxManager.Instance.KickButton != null)
                {
                    ChatBoxManager.Instance.KickButton.gameObject.SetActive(IsServer);
                }
            }

        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();

            if (_chatBoxManager != null)
            {
                _chatBoxManager.OnMessageSend -= ChatBoxManagerOnOnMessageSend;
            }

            NetworkChatManager.Instance?.NetworkObjects.Remove(this);
        }

        private void ChatBoxManagerOnOnMessageSend(object sender, ChatBoxMessage e)
        {
            RequestSendMessageServerRpc(e);
        }

        [Rpc(SendTo.Server)]
        public void RequestSendMessageServerRpc(ChatBoxMessage e)
        {
            NetworkChatManager.Instance.SendMessage(e);
        }

        [Rpc(SendTo.Server)]
        public void SubmitNameRpc(string name)
        {
            NetworkChatManager.Instance.SubmitPlayerName(OwnerClientId, name);
        }

        [Rpc(SendTo.ClientsAndHost)]
        public void DisplayMessageRpc(ChatBoxMessage e)
        {
           if (IsOwner) ChatBoxManager.Instance.DisplayMessage(e);
        }

        [Rpc(SendTo.ClientsAndHost)]
        public void UpdatePlayerNamesRpc(PlayerNetworkData[] playerData)
        {
            if (IsOwner) ChatBoxManager.Instance.SetupDropdownTargets(playerData);
        }

        private void UpdateOwnName(string name)
        {
            ChatBoxManager.Instance.SetCurrentUser(name);
        }

        [Rpc(SendTo.Server)]
        public void RequestKickServerRpc(ulong idToKick)
        {
            NetworkChatManager.Instance.KickPlayer(idToKick);
        }
    }
}
