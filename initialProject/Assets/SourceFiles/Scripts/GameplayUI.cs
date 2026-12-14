using UnityEngine;
using TMPro;

public class GameplayUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI player1CoinsText;
    [SerializeField] private TextMeshProUGUI player2CoinsText;
    private string prefixoP1 = "P1: ";
   

    private void OnEnable()
    {
        // Atualiza sempre que o saldo de um jogador mudar (inclui restauração de checkpoint)
        PlayerOM.ChangeCoins += AtualizarTexto;
    }

    private void OnDisable()
    {
        PlayerOM.ChangeCoins -= AtualizarTexto;
    }

    private void Start()
    {
        CoinEventManager coinEvent = FindFirstObjectByType<CoinEventManager>();
        AtualizarTexto(1, coinEvent != null ? coinEvent.GetCurrentTotal(1) : 0);
        AtualizarTexto(2, coinEvent != null ? coinEvent.GetCurrentTotal(2) : 0);
    }

    private void AtualizarTexto(int playerID, int total)
    {
        if (playerID == 1 && player1CoinsText != null)
        {
            player1CoinsText.text = $"{prefixoP1}{total}";
        }
       
    }
}