using System.Collections.Generic;
using UnityEngine;

public class CoinEventManager : MonoBehaviour
{
    [Header("Status da Fase")]
    [Tooltip("Quantidade de objetos de moeda restantes no mapa.")]
    public int RemainingCoins;

    private Dictionary<int, int> _playerCoins =
        new Dictionary<int, int>();

    private void Start()
    {
        UpdateRemainingCoinsCount();

        // Garante que o HUD comece mostrando o saldo correto.
        foreach (var pair in _playerCoins)
            PlayerOM.CoinsAreChanged(pair.Key, pair.Value);
    }

    public void UpdateRemainingCoinsCount()
    {
        RemainingCoins =
            FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
    }

    public int GetCurrentTotal(int playerID)
    {
        return _playerCoins.TryGetValue(playerID, out int coins)
            ? coins
            : 0;
    }

    public void SetCoins(int playerID, int total)
    {
        if (playerID <= 0)
            return;

        _playerCoins[playerID] = total;
        PlayerOM.CoinsAreChanged(playerID, total);
    }

    private void OnEnable()
    {
        PlayerOM.CoinCollected += AddCoins;
    }

    private void OnDisable()
    {
        PlayerOM.CoinCollected -= AddCoins;
    }

    private void AddCoins(int playerID, int amount)
    {
        if (playerID <= 0)
        {
            Debug.LogWarning(
                $"[CoinEventManager] PlayerID inválido: {playerID}"
            );
            return;
        }

        if (!_playerCoins.ContainsKey(playerID))
            _playerCoins.Add(playerID, 0);

        _playerCoins[playerID] += amount;

        RemainingCoins = Mathf.Max(0, RemainingCoins - 1);

        int total = _playerCoins[playerID];

        PlayerOM.CoinsAreChanged(playerID, total);

        Debug.Log(
            $"[CoinEventManager] Player {playerID}: +{amount} | " +
            $"Total: {total} | Restantes: {RemainingCoins}"
        );
    }

    public int GetWinnerID()
    {
        int winnerID = 0;
        int maxCoins = -1;
        bool tie = false;

        foreach (var pair in _playerCoins)
        {
            if (pair.Value > maxCoins)
            {
                maxCoins = pair.Value;
                winnerID = pair.Key;
                tie = false;
            }
            else if (pair.Value == maxCoins && maxCoins > 0)
            {
                tie = true;
            }
        }

        return tie ? 0 : winnerID;
    }

    public void ResetCoins(int playerID = 0)
    {
        if (playerID == 0)
        {
            List<int> ids = new List<int>(_playerCoins.Keys);

            foreach (int id in ids)
            {
                _playerCoins[id] = 0;
                PlayerOM.CoinsAreChanged(id, 0);
            }

            UpdateRemainingCoinsCount();
            return;
        }

        SetCoins(playerID, 0);
    }
}