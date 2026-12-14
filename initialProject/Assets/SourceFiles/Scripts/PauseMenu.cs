using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button salvarButton;
    [SerializeField] private Button carregarButton;
    [SerializeField] private Button voltarMenuButton;

    [Header("Controles")]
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

        if (_paused)
        {
            Time.timeScale = 1f;
            _paused = false;
        }
    }

    private void Start()
    {
        panel.SetActive(false);

        salvarButton.onClick.AddListener(OnSalvar);
        carregarButton.onClick.AddListener(OnCarregar);
        voltarMenuButton.onClick.AddListener(OnVoltarMenu);
    }

    private void OnDestroy()
    {
        salvarButton.onClick.RemoveListener(OnSalvar);
        carregarButton.onClick.RemoveListener(OnCarregar);
        voltarMenuButton.onClick.RemoveListener(OnVoltarMenu);
    }

    private void OnPause(InputAction.CallbackContext ctx)
    {
        if (!_paused && Time.timeScale == 0f)
            return;

        SetPaused(!_paused);
    }

    private void SetPaused(bool value)
    {
        _paused = value;

        panel.SetActive(value);
        Time.timeScale = value ? 0f : 1f;

        Cursor.visible = value;
        Cursor.lockState =
            value ? CursorLockMode.None : CursorLockMode.Locked;

        SetGameplayInput(!value);
    }

    private void SetGameplayInput(bool enabled)
    {
        PlayerInput playerInput =
            FindFirstObjectByType<PlayerInput>();

        if (playerInput != null)
        {
            if (enabled)
                playerInput.ActivateInput();
            else
                playerInput.DeactivateInput();
        }

        CinemachineInputAxisController[] cameraInputs =
            FindObjectsByType<CinemachineInputAxisController>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (CinemachineInputAxisController cameraInput in cameraInputs)
            cameraInput.enabled = enabled;
    }

    private void OnSalvar()
    {
        GameMenager.Instance.SalvarJogoManual();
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