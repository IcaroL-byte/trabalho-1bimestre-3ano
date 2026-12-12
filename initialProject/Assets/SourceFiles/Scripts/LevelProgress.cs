using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CheckpointData
{
    public string sceneName;
    public Vector3 position;
    public List<string> collectedCoinIDs = new List<string>();
    public int coinsAtCheckpoint;
}

public static class LevelProgress
{
    public static CheckpointData Checkpoint;

    public static CheckpointData GetFor(string sceneName)
    {
        return (Checkpoint != null && Checkpoint.sceneName == sceneName) ? Checkpoint : null;
    }

    public static void Clear() { Checkpoint = null; }
}