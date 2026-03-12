using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class NetworkPanelHandler : MonoBehaviour
{
    [SerializeField] private GameObject _connectPanel;
    [SerializeField] private GameObject _disconnectPanel;
    [SerializeField] private TMP_InputField _nameInputField;

    public static string PlayerName;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }
    public void Host()
    {
        string inputName = _nameInputField.text;
        if (string.IsNullOrEmpty(inputName)) inputName = "Host_Player";
        PlayerName = inputName;
        if (!NetworkManager.Singleton.StartHost())
        {
            Debug.LogError("Failed to start host!");
        }
    }

    public void Join()
    {
        string inputName = _nameInputField.text;
        if (string.IsNullOrEmpty(inputName)) inputName = "Client_Player";
        PlayerName = inputName;
        NetworkManager.Singleton.StartClient();
    }

    public void Leave()
    {       
        NetworkManager.Singleton.Shutdown();
        _connectPanel.SetActive(true);
    }

    private void OnClientConnected(ulong clientId)
    {
        if (clientId == NetworkManager.Singleton.LocalClientId)
        {
            _connectPanel.SetActive(false);
            _disconnectPanel.SetActive(true);
        }
    }

    private void OnClientDisconnected(ulong clientId)
    {
        if (clientId == NetworkManager.Singleton.LocalClientId || clientId == 0)
        {
            _connectPanel.SetActive(true);
            _disconnectPanel.SetActive(false);
        }
    }
}