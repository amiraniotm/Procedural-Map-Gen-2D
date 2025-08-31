using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ProceduralGenAlgorithms
{
    public static HashSet<Vector2Int> SimpleRandomWalk(Vector2Int startPos, int walkLength)
    {
        HashSet<Vector2Int> path = new();

        path.Add(startPos);
        var prevPos = startPos;

        for (int i = 0; i < walkLength; i++)
        {
            var newPos = prevPos + Direction2D.GetRandomCardinalDirection();
            path.Add(newPos);
            prevPos = newPos;
        }

        return path;
    }

    public static List<Vector2Int> RandomWalkCorridor(Vector2Int startPos, int corridorLength)
    {
        List<Vector2Int> corridor = new();
        var direction = Direction2D.GetRandomCardinalDirection();
        var currentPos = startPos;
        corridor.Add(currentPos);

        for (int i = 0; i < corridorLength; i++)
        {
            currentPos += direction;
            corridor.Add(currentPos);
        }

        return corridor;
    }

    public static List<BoundsInt> BinarySpacePartitioning(BoundsInt spaceToSplit, int minWidth, int minHeight)
    {
        Queue<BoundsInt> roomsQ = new();
        List<BoundsInt> roomsList = new();
        roomsQ.Enqueue(spaceToSplit);

        while (roomsQ.Count > 0)
        {
            var room = roomsQ.Dequeue();

            if (room.size.y >= minHeight && room.size.x >= minWidth)
            {
                if (Random.value < 0.5f)
                {
                    if (room.size.y >= 2 * minHeight)
                    {
                        SplitHorizontally( roomsQ, room);
                    }
                    else if (room.size.x >= 2 * minWidth)
                    {
                        SplitVertically(roomsQ, room);
                    }
                    else if (room.size.y >= minHeight && room.size.x >= minWidth)
                    {
                        roomsList.Add(room);
                    }
                }
                else
                {
                    if (room.size.x >= 2 * minWidth)
                    {
                        SplitVertically(roomsQ, room);
                    }
                    else if (room.size.y >= 2 * minHeight)
                    {
                        SplitHorizontally(roomsQ, room);
                    }
                    else if (room.size.y >= minHeight && room.size.x >= minWidth)
                    {
                        roomsList.Add(room);
                    }
                }
            }
        }

        return roomsList;
    }

    private static void SplitVertically( Queue<BoundsInt> roomsQ, BoundsInt room)
    {
        var xSplit = Random.Range(1, room.size.x);
        BoundsInt room1 = new(room.min, new Vector3Int(xSplit, room.size.y, room.size.z));
        BoundsInt room2 = new(new Vector3Int(room.min.x + xSplit, room.min.y, room.min.z), new Vector3Int(room.size.x - xSplit, room.size.y, room.size.z));

        roomsQ.Enqueue(room1);
        roomsQ.Enqueue(room2);
    }

    private static void SplitHorizontally(Queue<BoundsInt> roomsQ, BoundsInt room)
    {
        var ySplit = Random.Range(1, room.size.y);
        BoundsInt room1 = new(room.min, new Vector3Int(room.size.x, ySplit, room.size.z));
        BoundsInt room2 = new(new Vector3Int(room.min.x, room.min.y + ySplit, room.min.z), new Vector3Int(room.size.x, room.size.y - ySplit, room.size.z));

        roomsQ.Enqueue(room1);
        roomsQ.Enqueue(room2);
    }
}


