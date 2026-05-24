using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    public TMP_Text   strokeText;
    public TMP_Text   flagText;
    public TMP_Text   messageText;
    public TMP_Text   winStrokesText;
    public TMP_Text   timerText;
    public GameObject winPanel;

    [Header("Game Objects")]
    public GolfBall ball;
    public MineGrid grid;

    [Header("Cameras")]
    public Camera orbitCamera;
    public Camera topCamera;

    private int     _strokes      = 0;
    private int     _flags        = 0;
    private bool    _gameOver     = false;
    private float   _timer        = 0f;
    private bool    _timerRunning = false;
    private Vector3 _startPosition;

    void Awake()
    {
        Instance = this;   
    }

    void Start()
    {
        UpdateHUD();
        _timerRunning = true;

        AudioListener[] listeners = FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
        for (int i = 1; i < listeners.Length; i++)
            Destroy(listeners[i]);

        if (orbitCamera) orbitCamera.gameObject.SetActive(true);
        if (topCamera)   topCamera.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("MenuMulti");
        }
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            bool orbitActive = orbitCamera.gameObject.activeSelf;
            orbitCamera.gameObject.SetActive(!orbitActive);
            topCamera.gameObject.SetActive(orbitActive);
        }

        if (_timerRunning && !_gameOver)
        {
            _timer += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;
        int minutes = (int)(_timer / 60f);
        int seconds = (int)(_timer % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void AddStroke()   { _strokes++; UpdateHUD(); }
    public int  GetStrokes()  => _strokes;

    public void UpdateFlagCount(int delta) { _flags += delta; UpdateHUD(); }

    public void OnMineHit(int cx, int cy)
    {
        _strokes += 2;
        UpdateHUD();
        ShowMessage("MINE!  +2 stroke penalty", Color.red);
        Invoke(nameof(ResetBall), 0.8f);
    }

    public void OnHoleReached()
    {
        if (_gameOver) return;
        _gameOver     = true;
        _timerRunning = false;
        winPanel.SetActive(true);
        int minutes = (int)(_timer / 60f);
        int seconds = (int)(_timer % 60f);
        winStrokesText.text = $"Strokes: {_strokes}\nTime: {minutes:00}:{seconds:00}";
    }

    public void UpdateStartPosition(Vector3 startPos) { _startPosition = startPos; }

    void ResetBall()
    {
        ball.ResetToStart(_startPosition != Vector3.zero
            ? _startPosition
            : grid.GetWorldPos(0, 0));
    }

    public void ShowMessage(string msg, Color? col = null)
    {
        if (!messageText) return;
        messageText.text  = msg;
        messageText.color = col ?? Color.white;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), 2.5f);
    }

    void ClearMessage() { if (messageText) messageText.text = ""; }

    void UpdateHUD()
    {
        if (strokeText) strokeText.text = $"Strokes: {_strokes}";
        if (flagText)   flagText.text   = $"Flags: {_flags}";
    }

    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}