using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractMapGenerator : MonoBehaviour
{
    [SerializeField]
    protected TileMapVisualizer tileMapVisualizer = null;
    [SerializeField]
    protected Vector2Int startPos = Vector2Int.zero;

    public void GenerateMap()
    {
        tileMapVisualizer.ClearTilemap();
        RunProceduralGen();   
    }

    protected abstract void RunProceduralGen();

}
