using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class NetworkPanelHandler : MonoBehaviour
{
    [SerializeField] private GameObject _connectPanel;
    [SerializeField] private GameObject _disconnectPanel;
    [SerializeField] private TMP_InputField _nameInputField;
    
    // [SerializeField] private TMP_InputField _ipInputField;
    // [SerializeField] private TMP_InputField _portInputField;
    [SerializeField] private TMP_InputField _joinCodeInputField;
    [SerializeField] private TMP_Text _joinCodeText;
    [SerializeField] private GameObject _joinCodePanel;

    public static string PlayerName;
    
    private UnityTransport _transport;

    private void Start()
    {
        _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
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
    // public void Host()
    // {
    //     UpdateNetworkSettings();
    //     string inputName = _nameInputField.text;
    //     if (string.IsNullOrEmpty(inputName)) inputName = "Host_Player";
    //     PlayerName = inputName;
    //     if (!NetworkManager.Singleton.StartHost())
    //     {
    //         Debug.LogError("Failed to start host!");
    //     }
    // }

    // public void Join()
    // {
    //     UpdateNetworkSettings();
    //     string inputName = _nameInputField.text;
    //     if (string.IsNullOrEmpty(inputName)) inputName = "Client_Player";
    //     PlayerName = inputName;
    //     NetworkManager.Singleton.StartClient();
    // }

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
            _joinCodePanel.SetActive(true);
        }
    }

    private void OnClientDisconnected(ulong clientId)
    {
        if (clientId == NetworkManager.Singleton.LocalClientId || clientId == 0)
        {
            _connectPanel.SetActive(true);
            _disconnectPanel.SetActive(false);
            _joinCodePanel.SetActive(false);
        }
    }

    // private void UpdateNetworkSettings()
    // {
    //     string ip = string.IsNullOrEmpty(_ipInputField.text) ? "127.0.0.1" : _ipInputField.text;
    //     if (!ushort.TryParse(_portInputField.text, out ushort port))
    //     {
    //         port = 8003;
    //     }
    //     _transport.SetConnectionData(ip, port);
    // }
    
    public async void HostWithRelay()
    {
        string inputName = _nameInputField.text;
        if (string.IsNullOrEmpty(inputName)) inputName = "Host_Player";
        PlayerName = inputName;
        string joinCode = await StartHostWithRelay(4, "dtls");
        if (!string.IsNullOrEmpty(joinCode))
        {
            Debug.Log($"Hosting with Relay. Join code: {joinCode}");
            _joinCodeText.text = $"Join Code: {joinCode}";
        }
        else
        {
            Debug.LogError("Failed to start host with Relay.");
        }
    }

    public async void JoinWithRelay()
    {
        string inputName = _nameInputField.text;
        if (string.IsNullOrEmpty(inputName)) inputName = "Client_Player";
        PlayerName = inputName;
        string joinCode = _joinCodeInputField.text;
        if (!string.IsNullOrEmpty(joinCode))
        {
            await StartClientWithRelay(joinCode, "dtls");
        }
    }
    
    public async Task<string> StartHostWithRelay(int maxConnections, string connectionType)
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        var allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, connectionType));
        var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        return NetworkManager.Singleton.StartHost() ? joinCode : null;
    }
    
    public async Task<bool> StartClientWithRelay(string joinCode, string connectionType)
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode: joinCode);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, connectionType));
        return !string.IsNullOrEmpty(joinCode) && NetworkManager.Singleton.StartClient();
    }
}