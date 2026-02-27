using UnityEngine;

public class Piece : MonoBehaviour
{
    public Board board { get; private set; }
    public TetrominoData data { get; private set; }
    public Vector3Int[] cells { get; private set; }
    public Vector3Int position { get; private set; }
    public int rotationIndex { get; private set; }

    public float stepDelay = 1f;
    public float moveDelay = 0.1f;
    public float lockDelay = 0.5f;

    private float stepTime;
    private float moveTime;
    private float lockTime;

    public AudioClip moveClip;
    public AudioClip rotateClip;
    public AudioClip dropClip;
    public AudioClip holdClip;

    private AudioSource audioSource;

    private bool isLineClearItem;
    
    private bool isSlowItem;

    public void Initialize(Board board, Vector3Int position, TetrominoData data)
    {
        this.data = data;
        this.board = board;
        this.position = position;

        rotationIndex = 0;

        stepDelay = Mathf.Max(1.0f - (board.level - 1) * 0.1f, board.minStepDelay);
        
        stepTime = Time.time + stepDelay;
        moveTime = Time.time + moveDelay;
        lockTime = 0f;

        if (cells == null || cells.Length != data.cells.Length) 
        {
            cells = new Vector3Int[data.cells.Length];
        }

        for (int i = 0; i < cells.Length; i++) 
        {
            cells[i] = (Vector3Int)data.cells[i];
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        isLineClearItem = (data.tetromino == Tetromino.ItemLineClear);
        isSlowItem      = (data.tetromino == Tetromino.ItemSlow);
    }

    public void SetData(TetrominoData newData)
    {
        this.data = newData;
        this.cells = new Vector3Int[newData.cells.Length];

        for (int i = 0; i < newData.cells.Length; i++)
        {
            this.cells[i] = (Vector3Int)newData.cells[i];
        }
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        board.Clear(this);

        lockTime += Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.Q)) 
        {
            Rotate(-1);
        } 
        else if (Input.GetKeyDown(KeyCode.E)) 
        {
            Rotate(1);
        }
        
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            HardDrop();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            board.Hold();
            PlaySound(holdClip);
        }
        
        if (Time.time > moveTime) 
        {
            HandleMoveInputs();
        }
        
        if (Time.time > stepTime) 
        {
            Step();
        }

        board.Set(this);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void SetSpeed(float delaySeconds)
    {
        stepDelay = delaySeconds;
        stepTime = Time.time + stepDelay;
    }

    private void HandleMoveInputs()
    {
        if (Input.GetKey(KeyCode.S))
        {
            if (Move(Vector2Int.down)) 
            {
                stepTime = Time.time + stepDelay;
                
                if (Move(Vector2Int.down))
                {
                    PlaySound(moveClip);
                }
            }
        }
        
        if (Input.GetKey(KeyCode.A)) 
        {
            if (Move(Vector2Int.left))
            {
                PlaySound(moveClip);
            }
        } 
        else if (Input.GetKey(KeyCode.D)) 
        {
            if (Move(Vector2Int.right))
            {
                PlaySound(moveClip);
            }
        }
    }

    private void Step()
    {
        stepTime = Time.time + stepDelay;
        
        Move(Vector2Int.down);
        
        if (lockTime >= lockDelay) 
        {
            Lock();
        }
    }

    private void HardDrop()
    {
        while (Move(Vector2Int.down)) 
        {
            continue;
        }

        Lock();
        PlaySound(dropClip);
    }

    private void Lock()
    {
        board.Set(this);

        if (isLineClearItem)
            board.ClearLineInstant(position.y);
        
        if (isSlowItem)
            board.ActivateSlowEffect();
        
        board.ClearLines();
        board.SpawnPiece();
    }

    private bool Move(Vector2Int translation)
    {
        Vector3Int newPosition = position;
        newPosition.x += translation.x;
        newPosition.y += translation.y;

        bool valid = board.IsValidPosition(this, newPosition);

        if (valid)
        {
            position = newPosition;
            moveTime = Time.time + moveDelay;
            lockTime = 0f; // reset
        }

        return valid;
    }

    private void Rotate(int direction)
    {
        int originalRotation = rotationIndex;

        rotationIndex = Wrap(rotationIndex + direction, 0, 4);
        ApplyRotationMatrix(direction);

        if (TestWallKicks(rotationIndex, direction))
        {
            PlaySound(rotateClip);
        }
        else
        {
            rotationIndex = originalRotation;
            ApplyRotationMatrix(-direction);
        }
    }

    private void ApplyRotationMatrix(int direction)
    {
        float[] matrix = Data.RotationMatrix;

        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 cell = cells[i];

            int x, y;

            switch (data.tetromino)
            {
                case Tetromino.I:
                case Tetromino.O:
                    cell.x -= 0.5f;
                    cell.y -= 0.5f;
                    x = Mathf.CeilToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.CeilToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;

                default:
                    x = Mathf.RoundToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.RoundToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;
            }

            cells[i] = new Vector3Int(x, y, 0);
        }
    }

    private bool TestWallKicks(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = GetWallKickIndex(rotationIndex, rotationDirection);

        for (int i = 0; i < data.wallKicks.GetLength(1); i++)
        {
            Vector2Int translation = data.wallKicks[wallKickIndex, i];

            if (Move(translation)) 
            {
                return true;
            }
        }

        return false;
    }

    private int GetWallKickIndex(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = rotationIndex * 2;

        if (rotationDirection < 0) 
        {
            wallKickIndex--;
        }

        return Wrap(wallKickIndex, 0, data.wallKicks.GetLength(0));
    }

    private int Wrap(int input, int min, int max)
    {
        if (input < min) 
        {
            return max - (min - input) % (max - min);
        } 
        else 
        {
            return min + (input - min) % (max - min);
        }
    }

}
