
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    // Informações gerais
    public string sceneName;
    public int phaseIndex;

    // Snapshot do checkpoint
    public bool hasCheckpoint;
    public Vector3 checkpointPosition;
    public List<string> collectedCoinIDs = new List<string>();
    public int coinsAtCheckpoint;

    // Snapshot do salvamento manual
    public bool hasManualState;
    public Vector3 savedPlayerPosition;
    public List<string> currentCollectedCoinIDs = new List<string>();
    public int currentCoins;

    // Dados temporários usados durante o carregamento de uma fase.
    public static GameSaveData PendingLoad;

    // Cria um save automático de checkpoint.
    public static GameSaveData Create(
        string scene,
        int index,
        CheckpointData checkpoint)
    {
        GameSaveData data = new GameSaveData();

        data.sceneName = scene;
        data.phaseIndex = index;
        data.hasCheckpoint = checkpoint != null;
        data.hasManualState = false;

        if (checkpoint != null)
        {
            data.checkpointPosition = checkpoint.position;
            data.coinsAtCheckpoint = checkpoint.coinsAtCheckpoint;

            if (checkpoint.collectedCoinIDs != null)
            {
                data.collectedCoinIDs =
                    new List<string>(checkpoint.collectedCoinIDs);
            }
        }

        return data;
    }

    // Cria um save manual com o estado atual do jogador,
    // preservando também os dados do checkpoint.
    public static GameSaveData CreateManual(
        string scene,
        int index,
        CheckpointData checkpoint,
        Vector3 playerPosition,
        List<string> currentIDs,
        int coins)
    {
        GameSaveData data = Create(scene, index, checkpoint);

        data.hasManualState = true;
        data.savedPlayerPosition = playerPosition;
        data.currentCoins = coins;

        data.currentCollectedCoinIDs =
            currentIDs != null
            ? new List<string>(currentIDs)
            : new List<string>();

        return data;
    }

    // Reconstrói os dados do checkpoint.
    public CheckpointData ToCheckpointData()
    {
        if (!hasCheckpoint)
            return null;

        return new CheckpointData
        {
            sceneName = sceneName,
            position = checkpointPosition,
            coinsAtCheckpoint = coinsAtCheckpoint,
            collectedCoinIDs = collectedCoinIDs != null
                ? new List<string>(collectedCoinIDs)
                : new List<string>()
        };
    }
}
