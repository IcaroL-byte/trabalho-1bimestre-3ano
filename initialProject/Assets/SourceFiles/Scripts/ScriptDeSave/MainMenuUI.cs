using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button continuarButton;
    [SerializeField] private Button novoJogoButton;
    [SerializeField] private Button carregarButton;
    [SerializeField] private Button sairButton;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // "Continuar Jogo" só aparece se o slot 0 (autosave) existir
        continuarButton.gameObject.SetActive(SaveManager.SlotExists(0));

        continuarButton.onClick.AddListener(() => GameMenager.Instance.CarregarSlot(0));
        novoJogoButton.onClick.AddListener(() => GameMenager.Instance.IniciarNovoJogo());
        carregarButton.onClick.AddListener(() => GameMenager.Instance.CarregarSlot(1));
        sairButton.onClick.AddListener(() => GameMenager.Instance.SairDoJogo());
    }
}