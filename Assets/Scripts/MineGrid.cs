using UnityEngine;
using System.Collections.Generic;

public class MineGrid : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridWidth  = 9;
    public int gridHeight = 9;
    public int mineCount  = 12;
    public float tileSize = 1.2f;

    [Header("Prefabs")]
    public GameObject tilePrefab;
    public GameObject minePrefab;
    public GameObject flagPrefab;
    public GameObject holePrefab;

    [Header("Walls")]
    public float wallHeight    = 1.5f;
    public float wallThickness = 1.3f;
    public Color wallColor     = new Color(0.15f, 0.25f, 0.15f);

    [Header("Forest")]
    public int treeCount   = 40;
    public float treeRange = 20f;

    private Cell[,] _cells;
    private bool _firstReveal = true;
    private Vector2Int _startCell;
    private Vector2Int _holeCell;

    void Start()
    {
        if (GameSettings.Instance != null)
        {
            gridWidth  = GameSettings.Instance.GridSize;
            gridHeight = GameSettings.Instance.GridSize;
            mineCount  = GameSettings.Instance.MineCount;
        }

        _startCell = new Vector2Int(0, 0);
        _holeCell  = new Vector2Int(gridWidth - 1, gridHeight - 1);
        BuildGrid();
        BuildWalls();
        BuildForest();
        PlaceBallAndHole();
    }

    void BuildGrid()
    {
        _cells = new Cell[gridWidth, gridHeight];
        float ox = -(gridWidth  - 1) * tileSize / 2f;
        float oz = -(gridHeight - 1) * tileSize / 2f;

        for (int y = 0; y < gridHeight; y++)
        for (int x = 0; x < gridWidth;  x++)
        {
            Vector3 pos = new Vector3(ox + x * tileSize, 0f, oz + y * tileSize);
            GameObject go = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
            go.name = $"Tile_{x}_{y}";
            go.tag = "Tile";
            _cells[x, y] = go.GetComponent<Cell>();
            _cells[x, y].Init(x, y, this);
        }

        _cells[_startCell.x, _startCell.y].SetState(CellState.Start);
        _cells[_holeCell.x,  _holeCell.y ].SetState(CellState.Hole);
        Physics.SyncTransforms(); 
    }

    void PlaceBallAndHole()
    {
        GolfBall ball = FindObjectsByType<GolfBall>(FindObjectsSortMode.None)[0];
        HoleTrigger hole = FindObjectsByType<HoleTrigger>(FindObjectsSortMode.None)[0];

        Vector3 startPos = GetWorldPos(_startCell.x, _startCell.y);
        Vector3 holePos  = GetWorldPos(_holeCell.x, _holeCell.y);

        if (ball != null)
        {
            ball.transform.position = startPos + Vector3.up * 2.5f;
            ball.ResetToStart(startPos);
        }

        if (hole != null)
            hole.transform.position = holePos;

        if (GameManager.Instance != null)
            GameManager.Instance.UpdateStartPosition(startPos);
    }

    public void PlaceMines(int avoidX, int avoidY)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int y = 0; y < gridHeight; y++)
        for (int x = 0; x < gridWidth;  x++)
        {
            if (x == _startCell.x && y == _startCell.y) continue;
            if (x == _holeCell.x  && y == _holeCell.y)  continue;
            if (Mathf.Abs(x - avoidX) <= 1 && Mathf.Abs(y - avoidY) <= 1) continue;
            candidates.Add(new Vector2Int(x, y));
        }
        for (int i = 0; i < mineCount && candidates.Count > 0; i++)
        {
            int idx = Random.Range(0, candidates.Count);
            _cells[candidates[idx].x, candidates[idx].y].isMine = true;
            candidates.RemoveAt(idx);
        }
        ComputeAdjacency();
    }

    void ComputeAdjacency()
    {
        for (int y = 0; y < gridHeight; y++)
        for (int x = 0; x < gridWidth;  x++)
        {
            if (_cells[x, y].isMine) continue;
            int count = 0;
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int nx = x + dx, ny = y + dy;
                if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                    if (_cells[nx, ny].isMine) count++;
            }
            _cells[x, y].adjacentMines = count;
        }
    }

    public void RevealCell(int x, int y)
    {
        if (_firstReveal) { PlaceMines(x, y); _firstReveal = false; }
        Cell c = _cells[x, y];
        if (c.isRevealed || c.isFlagged) return;
        c.Reveal();
        if (!c.isMine && c.adjacentMines == 0)
            FloodFill(x, y);
    }

    void FloodFill(int x, int y)
    {
        for (int dy = -1; dy <= 1; dy++)
        for (int dx = -1; dx <= 1; dx++)
        {
            int nx = x + dx, ny = y + dy;
            if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                RevealCell(nx, ny);
        }
    }

    public Cell GetCell(int x, int y)
    {
        if (x < 0 || x >= gridWidth || y < 0 || y >= gridHeight) return null;
        return _cells[x, y];
    }

    public Vector3 GetWorldPos(int x, int y)
    {
        float ox = -(gridWidth  - 1) * tileSize / 2f;
        float oz = -(gridHeight - 1) * tileSize / 2f;
        return new Vector3(ox + x * tileSize, 0.3f, oz + y * tileSize);
    }

    void BuildWalls()
    {
        Material wallMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        wallMat.color = wallColor;

        float ox = -(gridWidth  - 1) * tileSize / 2f;
        float oz = -(gridHeight - 1) * tileSize / 2f;
        float gridW = gridWidth  * tileSize;
        float gridH = gridHeight * tileSize;

        CreateWall(new Vector3(0, wallHeight / 2f, oz + gridH - tileSize / 2f + wallThickness / 2f),
            new Vector3(gridW + wallThickness * 2f, wallHeight, wallThickness), wallMat);
        CreateWall(new Vector3(0, wallHeight / 2f, oz - tileSize / 2f - wallThickness / 2f),
            new Vector3(gridW + wallThickness * 2f, wallHeight, wallThickness), wallMat);
        CreateWall(new Vector3(ox + gridW - tileSize / 2f + wallThickness / 2f, wallHeight / 2f, 0),
            new Vector3(wallThickness, wallHeight, gridH), wallMat);
        CreateWall(new Vector3(ox - tileSize / 2f - wallThickness / 2f, wallHeight / 2f, 0),
            new Vector3(wallThickness, wallHeight, gridH), wallMat);
        CreateWall(new Vector3(0, -0.3f, 0),
            new Vector3(gridW + wallThickness * 2f, 0.3f, gridH + wallThickness * 2f), wallMat);
    }

    void CreateWall(Vector3 position, Vector3 scale, Material mat)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.SetParent(transform);
        wall.transform.position   = position;
        wall.transform.localScale = scale;
        wall.GetComponent<MeshRenderer>().material = mat;
        wall.tag      = "Wall";
        wall.isStatic = true;
    }

    void BuildForest()
    {
        float gridW = gridWidth  * tileSize / 2f;
        float gridH = gridHeight * tileSize / 2f;

        Material trunkMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        trunkMat.color = new Color(0.4f, 0.25f, 0.1f);

        Material leavesMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        leavesMat.color = new Color(0.1f, 0.5f, 0.1f);

        for (int i = 0; i < treeCount; i++)
        {
            Vector3 pos = Vector3.zero;
            int attempts = 0;
            do
            {
                float x = Random.Range(-treeRange, treeRange);
                float z = Random.Range(-treeRange, treeRange);
                pos = new Vector3(x, 0, z);
                attempts++;
            }
            while (Mathf.Abs(pos.x) < gridW + 2f &&
                   Mathf.Abs(pos.z) < gridH + 2f &&
                   attempts < 20);

            CreateTree(pos, trunkMat, leavesMat);
        }
    }

    void CreateTree(Vector3 basePos, Material trunkMat, Material leavesMat)
    {
        float trunkHeight = Random.Range(2f, 4f);
        float leavesSize  = Random.Range(1.5f, 3f);

        GameObject tree = new GameObject("Tree");
        tree.transform.SetParent(transform);

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.SetParent(tree.transform);
        trunk.transform.position   = basePos + Vector3.up * (trunkHeight / 2f);
        trunk.transform.localScale = new Vector3(0.3f, trunkHeight / 2f, 0.3f);
        trunk.GetComponent<MeshRenderer>().material = trunkMat;
        trunk.isStatic = true;

        for (int j = 0; j < 3; j++)
        {
            GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.transform.SetParent(tree.transform);
            float size = leavesSize * (1f - j * 0.2f);
            leaves.transform.position   = basePos + Vector3.up * (trunkHeight + j * 0.8f);
            leaves.transform.localScale = new Vector3(size, size * 0.8f, size);
            leaves.GetComponent<MeshRenderer>().material = leavesMat;
            leaves.isStatic = true;
        }
    }
}