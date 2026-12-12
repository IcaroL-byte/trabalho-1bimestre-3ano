using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class VictoryUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField]
    private InputAction continueAction =
        new InputAction("Continue", InputActionType.Button, "<Keyboard>/enter");

    private bool _visible;

    private void OnEnable()
    {
        PlayerOM.LevelCompleted += Show;
        continueAction.performed += OnContinue;
        continueAction.Enable();
    }

    private void OnDisable()
    {
        PlayerOM.LevelCompleted -= Show;
        continueAction.performed -= OnContinue;
        continueAction.Disable();
        if (_visible) Time.timeScale = 1f;
    }

    private void Start() { panel.SetActive(false); }

    private void Show(int collected, int total)
    {
        _visible = true;
        messageText.text = $"Fase concluída!\nMoedas: {collected} / {total}\nPressione ENTER para continuar";
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OnContinue(InputAction.CallbackContext ctx)
    {
        if (!_visible) return;
        _visible = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
        GameMenager.Instance.CarregarProximaFase();
    }
}