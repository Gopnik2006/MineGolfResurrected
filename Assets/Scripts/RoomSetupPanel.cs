using Alteruna.Multiplayer;
using Alteruna.Multiplayer.EventArgument;
using Alteruna.Multiplayer.Core;
using Alteruna;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoomSetupPanel : MonoBehaviour
{
    [Header("Panel")]
    public GameObject setupPanel;
    public GameObject inviteCodePanel; // panel pokazujący invite code

    [Header("Inputs")]
    public TMP_InputField gridSizeInput;
    public TMP_InputField mineCountInput;
    public TMP_InputField maxPlayersInput;
    public TMP_InputField roomNameInput;
    public TMP_InputField inviteCodeJoinInput; // input do wpisania invite code przy joinowaniu

    [Header("UI")]
    public TMP_Text inviteCodeText; // pokazuje invite code po stworzeniu pokoju

    [Header("Buttons")]
    public Button hostButton;
    public Button confirmButton;
    public Button cancelButton;
    public Button joinWithCodeButton; // przycisk join z invite code

    private MultiplayerManager _mp;

    void Start()
    {
        _mp = FindObjectOfType<MultiplayerManager>();
        setupPanel.SetActive(false);

        if (inviteCodePanel != null)
            inviteCodePanel.SetActive(false);

        confirmButton.onClick.AddListener(CreateRoom);
        cancelButton.onClick.AddListener(HideSetupPanel);

        if (joinWithCodeButton != null)
            joinWithCodeButton.onClick.AddListener(JoinWithInviteCode);

        if (GameSettings.Instance != null)
        {
            gridSizeInput.text   = GameSettings.Instance.GridSize.ToString();
            mineCountInput.text  = GameSettings.Instance.MineCount.ToString();
            maxPlayersInput.text = GameSettings.Instance.MaxPlayers.ToString();
        }

        Invoke(nameof(HijackHostButton), 0.1f);
    }

    void OnEnable()
    {
        if (_mp == null)
            _mp = FindObjectOfType<MultiplayerManager>();

        if (_mp != null)
            _mp.OnRoomJoined.AddListener(OnRoomJoined);
    }

    void OnDisable()
    {
        if (_mp != null)
            _mp.OnRoomJoined.RemoveListener(OnRoomJoined);
    }

    void HijackHostButton()
    {
        hostButton.onClick.RemoveAllListeners();
        hostButton.onClick.AddListener(ShowSetupPanel);
    }

    void ShowSetupPanel()
    {
        setupPanel.SetActive(true);
    }

    void HideSetupPanel()
    {
        setupPanel.SetActive(false);
    }

    public void OnRoomJoined(RoomJoinedEvent args)
    {
        Debug.Log("OnRoomJoined fired! Loading Game scene...");
        SceneManager.LoadScene("Game");
    }

    public void JoinWithInviteCode()
    {
        if (_mp == null || inviteCodeJoinInput == null) return;
        string roomName = inviteCodeJoinInput.text.Trim();
        if (string.IsNullOrEmpty(roomName)) return;
        
        // znajdź pokój po nazwie i dołącz
        foreach (var room in _mp.AvailableRooms)
        {
            if (room.DisplayName.ToLower() == roomName.ToLower())
            {
                room.Join(0);
                return;
            }
        }
        Debug.LogWarning($"Room '{roomName}' not found!");
    }

    void CreateRoom()
    {
        if (_mp == null) { Debug.LogError("_mp is null!"); return; }

        if (GameSettings.Instance != null)
        {
            if (int.TryParse(gridSizeInput.text, out int grid))
                GameSettings.Instance.GridSize = Mathf.Clamp(grid, 5, 15);
            if (int.TryParse(mineCountInput.text, out int mines))
                GameSettings.Instance.MineCount = Mathf.Clamp(mines, 1,
                    GameSettings.Instance.GridSize *
                    GameSettings.Instance.GridSize / 3);
            if (int.TryParse(maxPlayersInput.text, out int players))
                GameSettings.Instance.MaxPlayers = Mathf.Clamp(players, 2, 8);
        }

        string name = roomNameInput != null && !string.IsNullOrEmpty(roomNameInput.text)
            ? roomNameInput.text
            : $"Room_{Random.Range(1000, 9999)}";

        int max = GameSettings.Instance != null ? GameSettings.Instance.MaxPlayers : 4;
        Debug.Log($"Creating room: {name}, max: {max}");
        _mp.CreateRoom(name, false, (ushort)max, false, false, (ushort)0);

        _mp.OnRoomCreated.AddListener(OnRoomCreated);

        HideSetupPanel();
    }

    void OnRoomCreated(RoomCreatedEvent args)
    {
        _mp.OnRoomCreated.RemoveListener(OnRoomCreated);
        Debug.Log($"Room created! Name: {args.Room.DisplayName}");
        LoadGame();
    }
    void LoadGame()
    {
        SceneManager.LoadScene("Game");
    }
    
}
