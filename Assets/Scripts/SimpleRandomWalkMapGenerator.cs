using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SimpleRandomWalkMapGenerator : AbstractMapGenerator
{
    [SerializeField]
    protected SimpleRandomWalkSO randomWalkParams;

    protected override void RunProceduralGen()
    {
        HashSet<Vector2Int> floorPositions = RunRandomWalk(randomWalkParams, startPos);
        tileMapVisualizer.PaintFloorTiles(floorPositions);
        WallGenerator.CreateWalls(floorPositions, tileMapVisualizer);
    }

    protected HashSet<Vector2Int> RunRandomWalk(SimpleRandomWalkSO parameters, Vector2Int initialPos)
    {
        var currentPos = initialPos;
        HashSet<Vector2Int> floorPositions = new();

        for (int i = 0; i < parameters.iterations; i++)
        {
            var path = ProceduralGenAlgorithms.SimpleRandomWalk(currentPos, parameters.walkLength);
            floorPositions.UnionWith(path);
            
            if(parameters.startRandomlyEachIteration) { currentPos = floorPositions.ElementAt(Random.Range(0, floorPositions.Count)); }
        }

        return floorPositions;
    }
}


