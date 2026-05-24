using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public enum CellState { Hidden, Revealed, Mine, Flagged, Start, Hole }

public class Cell : MonoBehaviour
{
    [HideInInspector] public int  cx, cy;
    [HideInInspector] public bool isMine;
    [HideInInspector] public bool isRevealed;
    [HideInInspector] public bool isFlagged;
    [HideInInspector] public int  adjacentMines;

    private MineGrid     _grid;
    private MeshRenderer _renderer;
    private TMP_Text     _label;

    public Material matHidden;
    public Material matRevealed;
    public Material matMine;
    public Material matFlagged;
    public Material matHole;
    public Material matStart;

    public void Init(int x, int y, MineGrid grid)
    {
        gameObject.tag = "Tile";
        cx = x; cy = y; _grid = grid;
        _renderer = GetComponent<MeshRenderer>();
        _label    = GetComponentInChildren<TMP_Text>();
        if (_label) _label.text = "";
    }

    public void SetState(CellState state)
    {
        switch (state)
        {
            case CellState.Start:   _renderer.material = matStart;   break;
            case CellState.Hole:    _renderer.material = matHole;    break;
            case CellState.Flagged: _renderer.material = matFlagged; break;
        }
    }

    public void Reveal()
    {
        isRevealed = true;
        if (isMine)
        {
            _renderer.material = matMine;
            GameManager.Instance.OnMineHit(cx, cy);
            return;
        }
        _renderer.material = matRevealed;
        if (adjacentMines > 0 && _label != null)
        {
            _label.text  = adjacentMines.ToString();
            _label.color = GetNumberColor(adjacentMines);
        }
    }

    public void ToggleFlag()
    {
        if (isRevealed) return;
        isFlagged = !isFlagged;
        _renderer.material = isFlagged ? matFlagged : matHidden;
        GameManager.Instance.UpdateFlagCount(isFlagged ? 1 : -1);
    }

    private Color GetNumberColor(int n)
    {
        Color[] colors = {
            Color.blue, Color.green, Color.red,
            new Color(0.5f, 0, 0.5f), Color.yellow,
            Color.cyan, Color.magenta, Color.white
        };
        return n >= 1 && n <= 8 ? colors[n - 1] : Color.white;
    }
}