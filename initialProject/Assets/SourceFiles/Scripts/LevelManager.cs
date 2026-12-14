
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private int playerID = 1;

    private readonly HashSet<string> _collectedIDs =
        new HashSet<string>();

    private int _totalPoints;
    private Vector3 _startPosition;
    private bool _checkpointReached;
    private Vector3 _checkpointPosition;
    private bool _completed;

    public Vector3 RespawnPosition =>
        _checkpointReached ? _checkpointPosition : _startPosition;

    public int TotalPoints => _totalPoints;

    private void Awake()
    {
        Instance = this;

        // Primeiro verifica se estamos carregando um save manual.
        GameSaveData pending = GameSaveData.PendingLoad;

        if (pending != null &&
            pending.sceneName == gameObject.scene.name &&
            pending.hasManualState &&
            pending.currentCollectedCoinIDs != null)
        {
            foreach (string id in pending.currentCollectedCoinIDs)
                _collectedIDs.Add(id);
        }
        else
        {
            // Caso contr�rio, utiliza os dados do checkpoint.
            CheckpointData checkpoint =
                LevelProgress.GetFor(gameObject.scene.name);

            if (checkpoint != null &&
                checkpoint.collectedCoinIDs != null)
            {
                foreach (string id in checkpoint.collectedCoinIDs)
                    _collectedIDs.Add(id);
            }
        }

        Coin[] coins =
            FindObjectsByType<Coin>(FindObjectsSortMode.None);

        foreach (Coin coin in coins)
        {
            _totalPoints += coin.Value;

            if (_collectedIDs.Contains(coin.ID))
            {
                coin.gameObject.SetActive(false);
                Destroy(coin.gameObject);
            }
        }
    }

    private void OnEnable()
    {
        PlayerOM.CoinRemoved += OnCoinRemoved;
    }

    private void OnDisable()
    {
        PlayerOM.CoinRemoved -= OnCoinRemoved;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        Player player = FindFirstObjectByType<Player>();

        _startPosition = player != null
            ? player.transform.position
            : Vector3.zero;

        CheckpointData checkpoint =
            LevelProgress.GetFor(gameObject.scene.name);

        if (checkpoint != null)
        {
            _checkpointReached = true;
            _checkpointPosition = checkpoint.position;
        }

        // Verifica se existe um salvamento manual aguardando restaura��o.
        GameSaveData pending = GameSaveData.PendingLoad;

        if (pending != null &&
            pending.sceneName == gameObject.scene.name &&
            pending.hasManualState)
        {
            if (player != null)
                Teleport(player.transform, pending.savedPlayerPosition);

            CoinEventManager coinEvent =
                FindFirstObjectByType<CoinEventManager>();

            if (coinEvent != null)
                coinEvent.SetCoins(playerID, pending.currentCoins);

            Debug.Log("[LevelManager] Salvamento manual restaurado.");

            GameSaveData.PendingLoad = null;
            return;
        }

        // Se n�o existe save manual, restaura o checkpoint normalmente.
        if (checkpoint != null)
        {
            if (player != null)
                Teleport(player.transform, checkpoint.position);

            CoinEventManager coinEvent =
                FindFirstObjectByType<CoinEventManager>();

            if (coinEvent != null)
                coinEvent.SetCoins(playerID, checkpoint.coinsAtCheckpoint);

            Debug.Log("[LevelManager] Checkpoint restaurado.");
        }

        GameSaveData.PendingLoad = null;
    }

    private void OnCoinRemoved(string id)
    {
        _collectedIDs.Add(id);
    }

    public void ActivateCheckpoint(Vector3 position)
    {
        if (_checkpointReached)
            return;

        _checkpointReached = true;
        _checkpointPosition = position;

        CoinEventManager coinEvent =
            FindFirstObjectByType<CoinEventManager>();

        LevelProgress.Checkpoint = new CheckpointData
        {
            sceneName = gameObject.scene.name,
            position = position,
            collectedCoinIDs = new List<string>(_collectedIDs),
            coinsAtCheckpoint = coinEvent != null
                ? coinEvent.GetCurrentTotal(playerID)
                : 0
        };

        GameMenager.Instance.SalvarCheckpointAtual();

        PlayerOM.ReachCheckpoint();

        Debug.Log("[LevelManager] Checkpoint ativado e salvo.");
    }

    // Cria os dados do salvamento manual usando o estado atual.
    public GameSaveData CreateManualSaveData(int phaseIndex)
    {
        Player player = FindFirstObjectByType<Player>();

        if (player == null)
        {
            Debug.LogError(
                "[LevelManager] Jogador n�o encontrado. Save cancelado."
            );

            return null;
        }

        CoinEventManager coinEvent =
            FindFirstObjectByType<CoinEventManager>();

        int currentCoins = coinEvent != null
            ? coinEvent.GetCurrentTotal(playerID)
            : 0;

        CheckpointData checkpoint =
            LevelProgress.GetFor(gameObject.scene.name);

        return GameSaveData.CreateManual(
            gameObject.scene.name,
            phaseIndex,
            checkpoint,
            player.transform.position,
            new List<string>(_collectedIDs),
            currentCoins
        );
    }


    public void CompleteLevel()
    {
        if (_completed)
        {
            Debug.Log("[LevelManager] Fase já foi concluída. Ignorando chamada duplicada.");
            return;
        }

        _completed = true;

        Debug.Log("[LevelManager] Fase concluída! Enviando evento de vitória.");

        CoinEventManager coinEvent =
            FindFirstObjectByType<CoinEventManager>();

        int collected = coinEvent != null
            ? coinEvent.GetCurrentTotal(playerID)
            : 0;

        PlayerOM.CompleteLevel(collected, _totalPoints);
    }


    public void RestoreCheckpoint()
    {
        GameSaveData.PendingLoad = null;
        GameMenager.Instance.RecarregarFaseAtual();
    }

    private void Teleport(Transform target, Vector3 position)
    {
        CharacterController controller =
            target.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        target.position = position;

        if (controller != null)
            controller.enabled = true;
    }
}
