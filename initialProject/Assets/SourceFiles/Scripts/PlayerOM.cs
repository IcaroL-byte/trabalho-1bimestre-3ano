using System;

public static class PlayerOM
{
    // Eventos do Observer
    public static event Action<int, int> ChangeCoins;
    public static event Action<int, int> CoinCollected;
    public static event Action<int> GameOver;

    // Novos (etapa 3)
    public static event Action<string> CoinRemoved;
    public static event Action CheckpointReached;
    public static event Action<int, int> LevelCompleted; // (pontos coletados, pontos totais)

    /// <summary>
    /// Chamado pela moeda quando ela é destruída por tiros.
    /// </summary>
    public static void CollectCoin(int playerID, int amount)
    {
        CoinCollected?.Invoke(playerID, amount);
    }

    /// <summary>
    /// Chamado pelo gerenciador para notificar que o saldo de moedas mudou.
    /// </summary>
    public static void CoinsAreChanged(int playerID, int total)
    {
        ChangeCoins?.Invoke(playerID, total);
    }

    /// <summary>
    /// Chamado para encerrar o jogo informando o ID do vencedor.
    /// </summary>
    public static void EndGame(int winnerID)
    {
        GameOver?.Invoke(winnerID);
    }

    public static void RemoveCoin(string coinID)
    {
        CoinRemoved?.Invoke(coinID);
    }

    public static void ReachCheckpoint()
    {
        CheckpointReached?.Invoke();
    }

    public static void CompleteLevel(int collected, int total)
    {
        LevelCompleted?.Invoke(collected, total);
    }
}