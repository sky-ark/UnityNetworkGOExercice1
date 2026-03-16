using System;
using System.Collections.Generic;
using System.Linq;
using Script.NetWorking.ChatScene;
using TMPro;
using Unity.Android.Gradle.Manifest;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ChatBoxManager : MonoBehaviour
{
    public static ChatBoxManager Instance;
    public event EventHandler<ChatBoxMessage> OnMessageSend;

    [SerializeField] private TMP_Text _txtLabel;
    [SerializeField] private TMP_Dropdown _dropdownTarget;
    [SerializeField] private TMP_Dropdown _dropdownColors;
    [SerializeField] private TMP_InputField _inputField;
    [SerializeField] private Button _bpSend;
    [SerializeField] private Transform _textHolder;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private TMP_Text _prfText;

    [SerializeField] private Sprite _spriteDropdownColor;

    [SerializeField] private Color[] _colors =
    {
        Color.black, Color.red, Color.blue, Color.green
    };

    [SerializeField] private Button _kickButton;
    
    public Button KickButton => _kickButton;
    
    private string _currentPlayerName;
    private int _currentSelectionColor = 0;
    private string _currentTarget = "All";
    private string[] _playerNames;
    private List<ulong> _playerIDs = new List<ulong>();
    private ulong _currentTargetID = 0;

    private void Awake()
    {
        Instance = this;
        _bpSend.onClick.AddListener(UISendMessage);
        _inputField.onSubmit.AddListener(SubmitTestFromInputField);
        _dropdownTarget.onValueChanged.AddListener(SetCurrentTarget);
        _dropdownColors.onValueChanged.AddListener(SetCurrentColor);
        SetUpDropdownColors();
        gameObject.SetActive(false);
    }

    public void DisplayMessage(ChatBoxMessage message)
    {
        string messageText = String.Empty;
        if (message.PlayerTarget != "All")
        {
            messageText = "[privé]";
            //if (_currentPlayerName != message.PlayerTarget) return;
        }

        TMP_Text text = Instantiate(_prfText, _textHolder);
        text.text = messageText + message.PlayerFrom + ":" + message.Text;
        text.color = GetColorById(message.TextColor);

        Invoke("SetTextToBot", 0.1f);
    }

    public void SetupDropdownTargets(PlayerNetworkData[] targets)
    {
        ulong previousTargetID = _currentTargetID;
        _dropdownTarget.ClearOptions();
        _playerIDs.Clear();

        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();

        options.Add(new TMP_Dropdown.OptionData("All"));
        _playerIDs.Add(0);
        
        ulong myLocalID = NetworkManager.Singleton.LocalClientId;

        foreach (var data in targets)
        {
            if (data.PlayerID != myLocalID)
            {
                options.Add(new TMP_Dropdown.OptionData(data.PlayerName));
                _playerIDs.Add(data.PlayerID);
            }
        }

        _dropdownTarget.AddOptions(options);

        int newIndex = 0;

        if (previousTargetID != 0)
        {
            newIndex = _playerIDs.IndexOf(previousTargetID);
            if (newIndex == -1) newIndex = 0;
        }

        _dropdownTarget.SetValueWithoutNotify(newIndex);
        SetCurrentTarget(newIndex);
    }

    public void SetCurrentUser(string userName)
    {
        _txtLabel.text = "User : " + userName;
        _currentPlayerName = userName;
    }

    public void OnKickButtonClick()
    {
        if (_currentTargetID != 0)
        {
            if (Player.LocalPlayerInstance != null)
            {
                Player.LocalPlayerInstance.RequestKickServerRpc(_currentTargetID);
            }
        }
    }

    [ContextMenu("Test Message Display")]
    private void DebugTestMessage()
    {
        ChatBoxMessage message = new ChatBoxMessage("All", 3, "Hello", "Popote");
        DisplayMessage(message);
    }

    private void SetUpDropdownColors()
    {
        _dropdownColors.ClearOptions();
        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
        foreach (var color in _colors)
        {
            options.Add(new TMP_Dropdown.OptionData("", _spriteDropdownColor, color));
        }

        _dropdownColors.AddOptions(options);
    }

    private void SetCurrentTarget(int index)
    {
        if (_playerIDs == null || index < 0 || index >= _playerIDs.Count)
        {
            _currentTargetID = 0;
            return;
        }
        _currentTargetID = _playerIDs[index];
    }

    private void SetCurrentColor(int colorId)
    {
        _currentSelectionColor = colorId;
    }

    private void SubmitTestFromInputField(string input)
    {
        UISendMessage();
    }

    private void UISendMessage()
    {
        if (String.IsNullOrEmpty(_inputField.text)) return;
        // string target = (_currentTargetID == 0) ? "All" : _currentTargetID.ToString();
        // changed target to dropdown value to avoid sending as "All" when sending to host 
        string target = (_dropdownTarget.value == 0) ? "All" : _currentTargetID.ToString();
        ChatBoxMessage message =
            new ChatBoxMessage(target, _currentSelectionColor, _inputField.text, _currentPlayerName);
        _inputField.text = "";
        OnMessageSend?.Invoke(this, message);
    }

    private void SetTextToBot()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate((_textHolder as RectTransform));
        _scrollRect.normalizedPosition = new Vector2(0, 0);
    }

    private Color GetColorById(int id)
    {
        if (_colors.Length > id) return _colors[id];
        return Color.black;
    }
}