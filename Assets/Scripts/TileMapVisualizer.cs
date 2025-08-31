using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMapVisualizer : MonoBehaviour
{
    [SerializeField]
    private Tilemap floorTilemap, wallTileMap;
    [SerializeField]
    private TileBase floorTile, wallTile;

    public void PaintFloorTiles(IEnumerable<Vector2Int> floorPostitions)
    {
        ClearTilemap();
        PaintTiles(floorPostitions, floorTilemap, floorTile);
    }

    private void PaintTiles(IEnumerable<Vector2Int> tilePositions, Tilemap tilemap, TileBase tile)
    {
        foreach (var position in tilePositions)
        {
            PaintSingleTile(tilemap, tile, position);
        }
    }

    private void PaintSingleTile(Tilemap tilemap, TileBase tile, Vector2Int worldPos)
    {
        tilemap.SetTile((Vector3Int)worldPos, tile);
    }

    public void ClearTilemap()
    {
        floorTilemap.ClearAllTiles();
        wallTileMap.ClearAllTiles();
    }

    public void PaintSingleWall(Vector2Int wallPos)
    {
        PaintSingleTile(wallTileMap, wallTile, wallPos);
    }

    // internal void PaintSingleBasicWall(Vector2Int wallPos, string wallBinaryType)
    // {
    //     int typeAsInt = Convert.ToInt32(wallBinaryType, 2);
    //     TileBase tile = null;

    //     if (WallTypesHelper.wallTop.Contains(typeAsInt)) { tile = wallTop; }
    //     else if (WallTypesHelper.wallSideLeft.Contains(typeAsInt)) { tile = wallSideLeft; }
    //     else if (WallTypesHelper.wallSideRight.Contains(typeAsInt)) { tile = wallSideRight; }
    //     else if (WallTypesHelper.wallBottom.Contains(typeAsInt)) { tile = wallBottom; }
    //     else if (WallTypesHelper.wallFull.Contains(typeAsInt)) { tile = wallFull; }

    //     if (tile is not null) { PaintSingleTile(wallTileMap, tile, wallPos); }
    // }

    // internal void PaintSingleCornerWall(Vector2Int cornerWallPos, string wallBinaryType)
    // {
    //     int typeAsInt = Convert.ToInt32(wallBinaryType, 2);
    //     TileBase tile = null;

    //     if (WallTypesHelper.wallInnerCornerDownLeft.Contains(typeAsInt)) { tile = wallInnerCornerDownLeft; }
    //     else if (WallTypesHelper.wallInnerCornerDownRight.Contains(typeAsInt)) { tile = wallInnerCornerDownRight; }
    //     else if (WallTypesHelper.wallDiagonalCornerDownLeft.Contains(typeAsInt)) { tile = wallDiagonalCornerDownLeft; }
    //     else if (WallTypesHelper.wallDiagonalCornerDownRight.Contains(typeAsInt)) { tile = wallDiagonalCornerDownRight; }
    //     else if (WallTypesHelper.wallDiagonalCornerUpLeft.Contains(typeAsInt)) { tile = wallDiagonalCornerUpLeft; }
    //     else if (WallTypesHelper.wallDiagonalCornerUpRight.Contains(typeAsInt)) { tile = wallDiagonalCornerUpRight; }
    //     else if (WallTypesHelper.wallFullEightDirections.Contains(typeAsInt)) { tile = wallFullEightDirections; }
    //     else if (WallTypesHelper.wallBottmEightDirections.Contains(typeAsInt)) { tile = wallBottmEightDirections; }

    //     if (tile is not null) { PaintSingleTile(wallTileMap, tile, cornerWallPos); }
    // }
}
