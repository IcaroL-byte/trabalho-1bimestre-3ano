using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Botões do Menu")]
    [SerializeField] private Button continuarButton;
    [SerializeField] private Button novoJogoButton;
    [SerializeField] private Button carregarButton;
    [SerializeField] private Button sairButton;

    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Só mostra Continuar se o slot 0 tiver dados válidos.
        bool existeSave = SaveManager.Load(0) != null;

        continuarButton.gameObject.SetActive(existeSave);

        continuarButton.onClick.AddListener(
            () => GameMenager.Instance.CarregarSlot(0)
        );

        novoJogoButton.onClick.AddListener(
            () => GameMenager.Instance.IniciarNovoJogo()
        );

        carregarButton.onClick.AddListener(
            () => GameMenager.Instance.CarregarSlot(1)
        );

        sairButton.onClick.AddListener(
            () => GameMenager.Instance.SairDoJogo()
        );
    }

    private void OnDestroy()
    {
        continuarButton.onClick.RemoveAllListeners();
        novoJogoButton.onClick.RemoveAllListeners();
        carregarButton.onClick.RemoveAllListeners();
        sairButton.onClick.RemoveAllListeners();
    }
}