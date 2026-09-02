using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class Board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }
    public Piece activePiece { get; private set; }

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);

    public NextPieceRenderer nextRenderer;
    private TetrominoData nextData;

    public NextPieceRenderer holdRenderer;
    private TetrominoData? heldData = null;
    private bool holdUsed = false;

    public int level = 1;
    public int linesCleared = 0;

    public float minStepDelay = 0.09f;

    public Text levelText;

    public Text linesText;
    public Text speedText;

    public int score = 0;
    public Text scoreText;

    public AudioClip lineClearClip;
    public AudioClip levelUpClip;

    private AudioSource audioSource;
    
    private int[,] board;
    
    private bool isSlowActive = false;

    
    public void ActivateSlowEffect()
    {
        if (!isSlowActive)
            StartCoroutine(ApplySlowEffectToNextPiece());
    }

    public RectInt Bounds 
    {
        get
        {
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
            return new RectInt(position, boardSize);
        }
    }

    private void Awake()
    {
        tilemap = GetComponentInChildren<Tilemap>();
        activePiece = GetComponentInChildren<Piece>();

        for (int i = 0; i < tetrominoes.Length; i++) 
        {
            tetrominoes[i].Initialize();
        }

        board = new int[boardSize.x, boardSize.y];
        ClearBoardData();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Start()
    {
        nextData = GetRandomData();
        score = 0;
        if (scoreText != null) scoreText.text = $"{score}";
        UpdateLevelUI();
        UpdateUI();
        SpawnPiece();
    }
    
    private void ClearBoardData()
    {
        for (int x = 0; x < boardSize.x; x++)
        {
            for (int y = 0; y < boardSize.y; y++)
            {
                board[x, y] = -1;
            }
        }
    }

    public void AddLinesCleared(int count)
    {
        linesCleared += count;
        
        // 5줄마다 레벨업
        if (linesCleared / 5 + 1 > level)
        {
            level = linesCleared / 5 + 1;
            float newStepDelay = Mathf.Max(1.0f - (level - 1) * 0.1f, minStepDelay);
            activePiece.stepDelay = newStepDelay;
            
            PlaySound(levelUpClip);
        }
        
        UpdateLevelUI();
        UpdateUI();
    }

    private void UpdateLevelUI()
    {
        if (levelText != null)
        {
            levelText.text = $"{level}";
        }
    }

    private void UpdateUI()
    {
        if (linesText != null)
        {
            linesText.text = $"{linesCleared}";
        }

        if (speedText != null)
        {
            speedText.text = $"{activePiece.stepDelay:F2}";
        }

        if (scoreText != null)
        {
            scoreText.text = $"{score}";
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void Hold()
    {
        if (holdUsed) return;

        Clear(activePiece);

        if (heldData == null)
        {
            heldData = activePiece.data;
            SpawnPiece();
        }
        else
        {
            TetrominoData temp = activePiece.data;
            activePiece.Initialize(this, spawnPosition, heldData.Value);

            if (!IsValidPosition(activePiece, spawnPosition))
            {
                GameOver();
                return;
            }

            Set(activePiece);
            heldData = temp;
        }

        holdUsed = true;

        if (holdRenderer != null && heldData.HasValue)
        {
            holdRenderer.Draw(heldData.Value);
        }
    }

    public void SpawnPiece()
    {
        TetrominoData data = nextData;
        nextData = GetRandomData();

        activePiece.Initialize(this, spawnPosition, data);

        if (IsValidPosition(activePiece, spawnPosition)) 
        {
            Set(activePiece);
        } 
        else 
        {
            GameOver();
            return;
        }

        if (nextRenderer != null)
        {
            nextRenderer.Draw(nextData);
        }

        holdUsed = false;
    }
    
    private IEnumerator ApplySlowEffectToNextPiece()
    {
        isSlowActive = true;
        
        yield return null;

        float originalDelay = activePiece.stepDelay;
        activePiece.stepDelay *= 1.5f;
        
        speedText.text = $"{activePiece.stepDelay:F2}";

        yield return new WaitForSeconds(5f);

        if (activePiece != null)
            activePiece.stepDelay = originalDelay;

        isSlowActive = false;
    }
    
    private void UpdateBoardDataFromTilemap()
    {
        RectInt bounds = Bounds;
        for (int y = bounds.yMin; y < bounds.yMax; y++)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                TileBase tile = tilemap.GetTile(pos);
            
                int arrayX = x - bounds.xMin;
                int arrayY = y - bounds.yMin;

                if (tile == null)
                {
                    board[arrayX, arrayY] = -1;
                }
                else
                {
                    int index = System.Array.FindIndex(tetrominoes, t => t.tile == tile);
                    board[arrayX, arrayY] = index;
                }
            }
        }
    }

    private void AddScore(int lines)
    {
        int points = 0;

        switch (lines)
        {
            case 1: points = 100; break;
            case 2: points = 250; break;
            case 3: points = 350; break;
            case 4: points = 450; break;
        }

        score += points;

        if (scoreText != null)
        {
            scoreText.text = $"{score}";
        }
    }

    private TetrominoData GetRandomData()
    {
        if (Random.value < 0.15f)
        {
            Tetromino itemType =
                (Random.value < 0.5f) ? Tetromino.ItemSlow : Tetromino.ItemLineClear;
            return System.Array.Find(tetrominoes, t => t.tetromino == itemType);
        }

        return tetrominoes[Random.Range(0,7)];
    }
    
    public void ClearLineInstant(int y)
    {
        if (HasAnyBlockInLine(y))
        {
            PlaySound(lineClearClip);
            LineClear(y);
            AddLinesCleared(1);
            score += 100;
            UpdateUI();
        }
    }

    private bool HasAnyBlockInLine(int y)
    {
        RectInt bounds = Bounds;
        bool hasBlock = false;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            Vector3Int pos = new Vector3Int(x, y, 0);
            if (tilemap.HasTile(pos))
            {
                hasBlock = true;
                Debug.Log($"Tile FOUND at ({x},{y})");
            }
            else
            {
                Debug.Log($"Tile EMPTY at ({x},{y})");
            }
        }

        Debug.Log($"Row {y} has block: {hasBlock}");
        return hasBlock;
    }

    public void GameOver()
    {
        tilemap.ClearAllTiles();
        
        // 점수 보존
        GameManager.Instance.lastScore = score;
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
        
        // GameOver 화면으로 이동
        SceneManager.LoadScene(2);
    }

    public void Set(Piece piece)
    {
        RectInt bounds = Bounds;

        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, piece.data.tile);
            
            int arrayX = tilePosition.x - bounds.xMin;
            int arrayY = tilePosition.y - bounds.yMin;

            if (arrayX >= 0 && arrayX < boardSize.x && arrayY >= 0 && arrayY < boardSize.y)
            {
                board[arrayX, arrayY] = System.Array.IndexOf(tetrominoes, piece.data);
            }
        }
    }

    public void Clear(Piece piece)
    {
        RectInt bounds = Bounds;

        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, null);

            int arrayX = tilePosition.x - bounds.xMin;
            int arrayY = tilePosition.y - bounds.yMin;

            if (arrayX >= 0 && arrayX < boardSize.x && arrayY >= 0 && arrayY < boardSize.y)
            {
                board[arrayX, arrayY] = -1;
            }
        }
    }

    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        RectInt bounds = Bounds;

        // The position is only valid if every cell is valid
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + position;

            // An out of bounds tile is invalid
            if (!bounds.Contains((Vector2Int)tilePosition)) 
            {
                return false;
            }

            // A tile already occupies the position, thus invalid
            if (tilemap.HasTile(tilePosition)) 
            {
                return false;
            }
        }

        return true;
    }

    public void ClearLines()
    {
        RectInt bounds = Bounds;
        int row = bounds.yMin;
        int linesClearedThisTurn = 0;

        // Clear from bottom to top
        while (row < bounds.yMax)
        {
            // Only advance to the next row if the current is not cleared
            // because the tiles above will fall down when a row is cleared
            if (IsLineFull(row)) 
            {
                LineClear(row);
                linesClearedThisTurn++;
            } 
            else 
            {
                row++;
            }
        }

        if (linesClearedThisTurn > 0)
        {
            PlaySound(lineClearClip);
            AddLinesCleared(linesClearedThisTurn);
            AddScore(linesClearedThisTurn);
        }

        UpdateUI();
    }

    public bool IsLineFull(int row)
    {
        RectInt bounds = Bounds;

        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);

            // The line is not full if a tile is missing
            if (!tilemap.HasTile(position)) {
                return false;
            }
        }

        return true;
    }

    public void LineClear(int row)
    {
        RectInt bounds = Bounds;

        // Clear all tiles in the row
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            tilemap.SetTile(position, null);
        }

        // Shift every row above down one
        while (row < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = tilemap.GetTile(position);

                position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, above);
            }

            row++;
        }
    }

}