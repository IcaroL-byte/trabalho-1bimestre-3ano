using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button salvarButton;
    [SerializeField] private Button carregarButton;
    [SerializeField] private Button voltarMenuButton;

    [SerializeField]
    private InputAction pauseAction =
        new InputAction("Pause", InputActionType.Button, "<Keyboard>/p");

    private bool _paused;

    private void Awake()
    {
        pauseAction.AddBinding("<Gamepad>/start");
    }

    private void OnEnable()
    {
        pauseAction.performed += OnPause;
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        pauseAction.performed -= OnPause;
        pauseAction.Disable();
    }

    private void Start()
    {
        panel.SetActive(false);

        salvarButton.onClick.AddListener(OnSalvar);
        carregarButton.onClick.AddListener(OnCarregar);
        voltarMenuButton.onClick.AddListener(OnVoltarMenu);
    }

    private void OnPause(InputAction.CallbackContext ctx)
    {
        // Não abre se outro painel já pausou o jogo (ex.: tela de vitória)
        if (!_paused && Time.timeScale == 0f) return;

        SetPaused(!_paused);
    }

    private void SetPaused(bool value)
    {
        _paused = value;
        panel.SetActive(value);
        Time.timeScale = value ? 0f : 1f;

        Cursor.visible = value;
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;

        SetGameplayInput(!value);
    }

    // Liga/desliga o controle do robô e o controle da câmera
    private void SetGameplayInput(bool enabled)
    {
        PlayerInput playerInput = FindFirstObjectByType<PlayerInput>();
        if (playerInput != null)
        {
            if (enabled) playerInput.ActivateInput();
            else playerInput.DeactivateInput();
        }

        // O Cinemachine 3 lê o mouse por conta própria
        CinemachineInputAxisController[] cameraInputs =
            FindObjectsByType<CinemachineInputAxisController>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (CinemachineInputAxisController c in cameraInputs)
            c.enabled = enabled;
    }

    private void OnSalvar()
    {
        // TODO etapa 6: salvar no slot 1 e replicar no slot 0
        Debug.LogWarning("[PauseMenu] Salvar Jogo ainda não implementado (etapa 6).");
    }

    private void OnCarregar()
    {
        SetPaused(false);
        GameMenager.Instance.CarregarSlot(1);
    }

    private void OnVoltarMenu()
    {
        SetPaused(false);
        GameMenager.Instance.VoltarAoMenu();
    }
}