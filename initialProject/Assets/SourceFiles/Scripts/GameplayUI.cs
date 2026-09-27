using UnityEngine;
using TMPro;

public class GameplayUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI player1CoinsText;
    [SerializeField] private TextMeshProUGUI player2CoinsText;    
    private string prefixoP1 = "P1: ";
    private string prefixoP2 = "P2: ";

    private void OnEnable()
    {
        // Se inscreve no evento de coleta de moeda
        PlayerOM.CoinCollected += OnCoinCollected;
    }

    private void OnDisable()
    {
        // Cancela a inscrição ao desativar/mudar de cena
        PlayerOM.CoinCollected -= OnCoinCollected;
    }

    private void Start()
    {
        // Reseta o placar visual ao iniciar
        AtualizarTexto(1, 0);
        AtualizarTexto(2, 0);
    }

    private void OnCoinCollected(int playerID, int amount)
    {
        // Busca o total acumulado direto do CoinEventManager na cena
        CoinEventManager coinEvent = FindObjectOfType<CoinEventManager>();
        if (coinEvent != null)
        {
            int total = coinEvent.GetCurrentTotal(playerID);
            AtualizarTexto(playerID, total);
        }
    }

    private void AtualizarTexto(int playerID, int total)
    {
        if (playerID == 1 && player1CoinsText != null)
        {
            player1CoinsText.text = $"{prefixoP1}{total}";
        }
        else if (playerID == 2 && player2CoinsText != null)
        {
            player2CoinsText.text = $"{prefixoP2}{total}";
        }
    }
}