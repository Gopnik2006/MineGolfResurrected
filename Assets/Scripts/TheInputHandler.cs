using UnityEngine;
using UnityEngine.InputSystem;

public class TileInputHandler : MonoBehaviour
{
    private Camera   _cam;
    private MineGrid _grid;
    private bool     _flagMode = false;

    void Start()
    {
        _cam  = GetComponent<Camera>();
        _grid = FindObjectsByType<MineGrid>(FindObjectsSortMode.None)[0];
    }

    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            _flagMode = !_flagMode;
            GameManager.Instance.ShowMessage(
                _flagMode ? "FLAG MODE ON" : "FLAG MODE OFF",
                _flagMode ? Color.yellow : Color.white);
        }

        bool leftClick = Mouse.current.leftButton.wasPressedThisFrame;
        if (!leftClick) return;
        if (Keyboard.current.spaceKey.isPressed) return;

        Ray ray = _cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Cell cell = hit.collider.GetComponent<Cell>();
            if (cell == null) return;
            if (_flagMode) cell.ToggleFlag();
            else           _grid.RevealCell(cell.cx, cell.cy);
        }
    }
}