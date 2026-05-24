using Alteruna.Multiplayer;
using Alteruna.Multiplayer.EventArgument;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneLoader : MonoBehaviour
{
    private MultiplayerManager _mp;

    void Start()
    {
        _mp = Object.FindFirstObjectByType<MultiplayerManager>();
        if (_mp != null)
            _mp.OnRoomJoined.AddListener(OnRoomJoined);
    }

    void OnRoomJoined(RoomJoinedEvent args)
    {
        SceneManager.LoadScene("Game");
    }

    void OnDestroy()
    {
        if (_mp != null)
            _mp.OnRoomJoined.RemoveListener(OnRoomJoined);
    }
}