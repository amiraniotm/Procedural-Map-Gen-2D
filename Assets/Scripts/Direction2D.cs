using System.Collections.Generic;
using UnityEngine;

public static class Direction2D
{
    public static List<Vector2Int> cardinalDirections = new()
    {
        Vector2Int.up,
        Vector2Int.right,
        Vector2Int.down,
        Vector2Int.left,
    };

    public static List<Vector2Int> diagonalDirections = new()
    {
        new Vector2Int(1,1), // RIGHT-UP
        new Vector2Int(1,-1), // RIGHT-DOWN
        new Vector2Int(-1,-1), // LEFT-DOWN
        new Vector2Int(-1,1), // LEFT-UP
    };

    public static List<Vector2Int> eightDirections = new()
    {
        Vector2Int.up,
        new Vector2Int(1,1), // RIGHT-UP
        Vector2Int.right,
        new Vector2Int(1,-1), // RIGHT-DOWN
        Vector2Int.down,
        new Vector2Int(-1,-1), // LEFT-DOWN
        Vector2Int.left,
        new Vector2Int(-1,1), // LEFT-UP
    };

    public static Vector2Int GetRandomCardinalDirection()
    {
        return cardinalDirections[Random.Range(0, cardinalDirections.Count)];
    }
}



