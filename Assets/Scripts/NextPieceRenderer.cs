using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NextPieceRenderer : MonoBehaviour
{
    public Tilemap tilemap;
    public Vector3Int offset = new Vector3Int(0, 0, 0);

    public void Draw(TetrominoData data)
    {
        tilemap.ClearAllTiles();

        foreach (Vector2Int cell in data.cells)
        {
            Vector3Int pos = (Vector3Int)cell + offset;
            tilemap.SetTile(pos, data.tile);
        }
    }

    public void Clear()
    {
        tilemap.ClearAllTiles();
    }
}
