
using TMPro;
using UnityEngine;
using System.Collections;

public class VictoryUI : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Tempo de exibição")]
    [SerializeField] private float tempoNaTela = 3f;

    private bool _visible;

    private void OnEnable()
    {
        PlayerOM.LevelCompleted += Show;
    }

    private void OnDisable()
    {
        PlayerOM.LevelCompleted -= Show;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        panel.SetActive(false);
    }

    private void Show(int collected, int total)
    {
        if (_visible)
            return;

        _visible = true;

        messageText.text =
            $"FASE CONCLUÍDA!\n\nMoedas coletadas: {collected} / {total}";

        panel.SetActive(true);

        Time.timeScale = 0f;

        StartCoroutine(AguardarETrocarDeFase());
    }

    private IEnumerator AguardarETrocarDeFase()
    {
        yield return new WaitForSecondsRealtime(tempoNaTela);

        Time.timeScale = 1f;

        GameMenager.Instance.CarregarProximaFase();
    }
}
