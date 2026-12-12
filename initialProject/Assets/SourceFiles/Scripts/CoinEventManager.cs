using System.Collections.Generic;
using UnityEngine;

public class CoinEventManager : MonoBehaviour
{
    [Header("Status da Fase")]
    [Tooltip("Quantidade de moedas (objetos) restantes no mapa.")]
    public int RemainingCoins;

    // Guarda as moedas separadamente para cada PlayerID.
    private Dictionary<int, int> _playerCoins = new Dictionary<int, int>();

    private void Start()
    {
        UpdateRemainingCoinsCount();
    }

    public void UpdateRemainingCoinsCount()
    {
        RemainingCoins = FindObjectsByType<Coin>(FindObjectsSortMode.None).Length;
    }

    public int GetCurrentTotal(int playerID)
    {
        if (_playerCoins.TryGetValue(playerID, out int coins))
        {
            return coins;
        }

        return 0;
    }

    /// <summary>
    /// Define diretamente o total de um jogador (usado ao restaurar um checkpoint).
    /// </summary>
    public void SetCoins(int playerID, int total)
    {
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
            Debug.LogWarning($"[CoinEventManager] Tentativa de adicionar moedas para PlayerID inválido: {playerID}");
            return;
        }

        if (!_playerCoins.ContainsKey(playerID))
        {
            _playerCoins.Add(playerID, 0);
        }

        _playerCoins[playerID] += amount;

        // Cada moeda é um objeto, independente do valor (a grande vale 3 mas conta como 1 objeto)
        RemainingCoins = Mathf.Max(0, RemainingCoins - 1);

        int totalDoJogador = _playerCoins[playerID];

        PlayerOM.CoinsAreChanged(playerID, totalDoJogador);

        Debug.Log(
            $"<color=yellow>[CoinEventManager]</color> " +
            $"Player {playerID} recebeu +{amount} ponto(s). Total: {totalDoJogador} | Moedas restantes: {RemainingCoins}"
        );
    }

    /// <summary>
    /// Retorna o ID do jogador com a maior quantidade de moedas (0 em caso de empate).
    /// </summary>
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
            List<int> playerIDs = new List<int>(_playerCoins.Keys);

            foreach (int id in playerIDs)
            {
                _playerCoins[id] = 0;
                PlayerOM.CoinsAreChanged(id, 0);
            }

            UpdateRemainingCoinsCount();
            return;
        }

        if (_playerCoins.ContainsKey(playerID))
        {
            _playerCoins[playerID] = 0;
            PlayerOM.CoinsAreChanged(playerID, 0);
        }
    }
}