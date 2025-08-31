using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RoomFirstMapGenerator : SimpleRandomWalkMapGenerator
{
    [SerializeField]
    private int minRoomWidth = 4, minRoomHeight = 4;
    [SerializeField]
    private int mapWidth = 20, mapHeight = 20;
    [SerializeField]
    [Range(0, 10)]
    private int offset = 1;
    [SerializeField]
    private bool randomWalkRooms = false;

    protected override void RunProceduralGen()
    {
        CreateRooms();
    }

    private void CreateRooms()
    {
        var roomsList = ProceduralGenAlgorithms.BinarySpacePartitioning(new BoundsInt((Vector3Int)startPos, new Vector3Int(mapWidth, mapHeight, 0)),
            minRoomWidth, minRoomHeight);

        HashSet<Vector2Int> floor = new();

        if (randomWalkRooms)
        {
            floor = CreateRoomsRandomly(roomsList);
        }
        else
        {
            floor = CreateSimpleRooms(roomsList);
        }

        List<Vector2Int> roomCenters = new();
        foreach (var room in roomsList)
        {
            roomCenters.Add((Vector2Int)Vector3Int.RoundToInt(room.center));
        }

        HashSet<Vector2Int> corridors = ConnectRooms(roomCenters);
        floor.UnionWith(corridors);

        tileMapVisualizer.PaintFloorTiles(floor);
        WallGenerator.CreateWalls(floor, tileMapVisualizer);
    }

    private HashSet<Vector2Int> CreateRoomsRandomly(List<BoundsInt> roomsList)
    {
        HashSet<Vector2Int> floor = new();

        for (int i = 0; i < roomsList.Count; i++)
        {
            var roomBounds = roomsList[i];
            var roomCenter = new Vector2Int(Mathf.RoundToInt(roomBounds.center.x), Mathf.RoundToInt(roomBounds.center.y));
            var roomFloor = RunRandomWalk(randomWalkParams, roomCenter);

            foreach (var potentialRoomPos in roomFloor)
            {
                if (potentialRoomPos.x >= (roomBounds.xMin + offset) && potentialRoomPos.x <= (roomBounds.xMax - offset) &&
                potentialRoomPos.y >= (roomBounds.yMin + offset) && potentialRoomPos.y <= (roomBounds.yMax - offset))
                {
                    floor.Add(potentialRoomPos);
                }
            }
        }

        return floor;
    }

    private HashSet<Vector2Int> ConnectRooms(List<Vector2Int> roomCenters)
    {
        HashSet<Vector2Int> corridors = new();
        var currentRoomCenter = roomCenters[Random.Range(0, roomCenters.Count)];
        roomCenters.Remove(currentRoomCenter);

        while (roomCenters.Count > 0)
        {
            Vector2Int closest = FindClosestPointTo(currentRoomCenter, roomCenters);
            roomCenters.Remove(closest);
            HashSet<Vector2Int> newCorridor = CreateCorridor(currentRoomCenter, closest);
            currentRoomCenter = closest;
            corridors.UnionWith(newCorridor);
        }

        return corridors;
    }

    private HashSet<Vector2Int> CreateCorridor(Vector2Int currentRoomCenter, Vector2Int destination)
    {
        HashSet<Vector2Int> corridor = new();
        var corridorPos = currentRoomCenter;
        corridor.Add(corridorPos);

        while (corridorPos.y != destination.y)
        {
            if (destination.y > corridorPos.y)
            {
                corridorPos += Vector2Int.up;
            }
            else if (destination.y < corridorPos.y)
            {
                corridorPos += Vector2Int.down;
            }
            corridor.Add(corridorPos);
        }

        while (corridorPos.x != destination.x)
        {
            if (destination.x > corridorPos.x)
            {
                corridorPos += Vector2Int.right;
            }
            else if (destination.x < corridorPos.x)
            {
                corridorPos += Vector2Int.left;
            }
            corridor.Add(corridorPos);
        }

        return corridor;
    }

    private Vector2Int FindClosestPointTo(Vector2Int currentRoomCenter, List<Vector2Int> roomCenters)
    {
        Vector2Int closest = Vector2Int.zero;
        float distance = float.MaxValue;

        foreach (var roomCenterPos in roomCenters)
        {
            float currentDistance = Vector2.Distance(roomCenterPos, currentRoomCenter);

            if (currentDistance < distance)
            {
                distance = currentDistance;
                closest = roomCenterPos;
            }
        }

        return closest;
    }

    private HashSet<Vector2Int> CreateSimpleRooms(List<BoundsInt> roomList)
    {
        HashSet<Vector2Int> floorPositions = new();

        foreach (var room in roomList)
        {
            for (int col = offset; col < room.size.x - offset; col++)
            {
                for (int row = offset; row < room.size.y - offset; row++)
                {
                    Vector2Int newPos = (Vector2Int)room.min + new Vector2Int(col, row);
                    floorPositions.Add(newPos);
                }
            }
        }

        return floorPositions;
    }
}
