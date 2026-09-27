using UnityEngine;
using TMPro;

public class WinSceneUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private string playerPrefix = "Player";

    private void Start()
    {
        if (winnerText == null)
            winnerText = GetComponent<TextMeshProUGUI>();

        if (GameMenager.Instance != null && winnerText != null)
        {
            int winnerID = GameMenager.Instance.idVencedor;

            if (winnerID == 0)
            {
                winnerText.text = "Empate!";
            }
            else
            {
                winnerText.text = $"{playerPrefix} {winnerID} venceu!";
            }
        }
    }
}