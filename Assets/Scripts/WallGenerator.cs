using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator
{
    public static void CreateWalls(HashSet<Vector2Int> floorPositions, TileMapVisualizer tileMapVisualizer)
    {
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2D.cardinalDirections);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2D.diagonalDirections);
        basicWallPositions.UnionWith(cornerWallPositions);

        CreateBasicWalls(tileMapVisualizer, basicWallPositions, floorPositions);
        //CreateCornerWalls(tileMapVisualizer, cornerWallPositions, floorPositions);
    }

    // private static void CreateCornerWalls(TileMapVisualizer tileMapVisualizer, HashSet<Vector2Int> cornerWallPositions, HashSet<Vector2Int> floorPositions)
    // {
    //     foreach (var cornerWallPos in cornerWallPositions)
    //     {
    //         string neighborsBinary = "";

    //         foreach (var direction in Direction2D.eightDirections)
    //         {
    //             var neighborPos = cornerWallPos + direction;

    //             if (floorPositions.Contains(neighborPos))
    //             {
    //                 neighborsBinary += "1";
    //             }
    //             else
    //             {
    //                 neighborsBinary += "0";
    //             }
    //             tileMapVisualizer.PaintSingleCornerWall(cornerWallPos, neighborsBinary);
    //         }
    //     }
    // }

    private static void CreateBasicWalls(TileMapVisualizer tileMapVisualizer, HashSet<Vector2Int> basicWallPositions, HashSet<Vector2Int> floorPositions)
    {
        foreach (var wallPos in basicWallPositions)
        {
            // string neighborsBinary = "";

            // foreach (var direction in Direction2D.cardinalDirections)
            // {
            //     var neighborPos = wallPos + direction;

            //     if (floorPositions.Contains(neighborPos))
            //     {
            //         neighborsBinary += "1";
            //     }
            //     else
            //     {
            //         neighborsBinary += "0";
            //     }

            // }
            tileMapVisualizer.PaintSingleWall(wallPos);
        }
    }

    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionList)
    {
        HashSet<Vector2Int> wallPositions = new();

        foreach (var floorPos in floorPositions)
        {
            foreach (var floorDir in directionList)
            {
                var neighborPosition = floorPos + floorDir;

                if (!floorPositions.Contains(neighborPosition))
                {
                    wallPositions.Add(neighborPosition);
                }
            }
        }

        return wallPositions;
    }
}
