using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private int playerID = 1;

    private readonly HashSet<string> _collectedIDs = new HashSet<string>();
    private int _totalPoints;
    private Vector3 _startPosition;
    private bool _checkpointReached;
    private Vector3 _checkpointPosition;
    private bool _completed;

    public Vector3 RespawnPosition => _checkpointReached ? _checkpointPosition : _startPosition;

    private void Awake()
    {
        Instance = this;

        CheckpointData data = LevelProgress.GetFor(gameObject.scene.name);
        if (data != null)
        {
            foreach (string id in data.collectedCoinIDs)
                _collectedIDs.Add(id);
        }

        // O total conta TODAS as moedas da fase, inclusive as já coletadas antes do checkpoint
        Coin[] coins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        foreach (Coin c in coins)
        {
            _totalPoints += c.Value;

            if (_collectedIDs.Contains(c.ID))
            {
                c.gameObject.SetActive(false); // some da contagem imediatamente
                Destroy(c.gameObject);
            }
        }
    }

    private void OnEnable() { PlayerOM.CoinRemoved += OnCoinRemoved; }
    private void OnDisable() { PlayerOM.CoinRemoved -= OnCoinRemoved; }
    private void OnDestroy() { if (Instance == this) Instance = null; }

    private void Start()
    {
        Player player = FindFirstObjectByType<Player>();
        _startPosition = player != null ? player.transform.position : Vector3.zero;

        CheckpointData data = LevelProgress.GetFor(gameObject.scene.name);
        if (data == null) return;

        _checkpointReached = true;
        _checkpointPosition = data.position;

        if (player != null) Teleport(player.transform, data.position);

        CoinEventManager coinEvent = FindFirstObjectByType<CoinEventManager>();
        if (coinEvent != null) coinEvent.SetCoins(playerID, data.coinsAtCheckpoint);
    }

    private void OnCoinRemoved(string id) { _collectedIDs.Add(id); }

    public void ActivateCheckpoint(Vector3 position)
    {
        if (_checkpointReached) return;

        _checkpointReached = true;
        _checkpointPosition = position;

        CoinEventManager coinEvent = FindFirstObjectByType<CoinEventManager>();

        LevelProgress.Checkpoint = new CheckpointData
        {
            sceneName = gameObject.scene.name,
            position = position,
            collectedCoinIDs = new List<string>(_collectedIDs),
            coinsAtCheckpoint = coinEvent != null ? coinEvent.GetCurrentTotal(playerID) : 0
        };

        PlayerOM.ReachCheckpoint();
    }

    public void CompleteLevel()
    {
        if (_completed) return;
        _completed = true;

        CoinEventManager coinEvent = FindFirstObjectByType<CoinEventManager>();
        int collected = coinEvent != null ? coinEvent.GetCurrentTotal(playerID) : 0;

        LevelProgress.Clear(); // a próxima fase começa sem checkpoint
        PlayerOM.CompleteLevel(collected, _totalPoints);
    }

    private void Teleport(Transform target, Vector3 position)
    {
        CharacterController cc = target.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        target.position = position;
        if (cc != null) cc.enabled = true;
    }
}