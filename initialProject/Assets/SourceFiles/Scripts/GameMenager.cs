using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class GameMenager : MonoBehaviour
{
    public enum GameState
    {
        Iniciando,
        MenuPrincipal,
        Gameplay,
        WinGame
    }

    public static GameMenager Instance { get; private set; }

    [Header("Configurações de Cenas")]
    [SerializeField] private string cenaSplash = "CenaSplash";
    [SerializeField] private string cenaMenu = "MenuPrincipal";
    [SerializeField] private string[] fases = { "GetStarted_Scene", "Fase2" };
    [SerializeField] private string cenaGUI = "CenaGUI";
    [SerializeField] private string cenaWinGame = "CenaWinGame";

    [Header("Status")]
    public GameState estadoAtual;

    [Header("Resultado da Partida")]
    [Tooltip("ID do jogador vencedor (0 = Empate, 1 = Player 1, 2 = Player 2).")]
    public int idVencedor = 0;

    private PlayerInput _playerInputNaCena;
    private int _faseAtual = 0;

    private void Awake()
    {
        ConfigurarSingleton();

        if (Instance != this)
            return;

        // Sempre começa como Iniciando.
        estadoAtual = GameState.Iniciando;

        Debug.Log(
            $"<color=cyan>[GameManager]</color> Estado inicial forçado: <b>{estadoAtual}</b>"
        );

        SceneManager.sceneLoaded += OnSceneLoaded_General;

        GarantirAudioListenerUnico();
    }

    private void OnEnable()
    {
        PlayerOM.LevelCompleted += AoCompletarFase;
    }

    private void OnDisable()
    {
        PlayerOM.LevelCompleted -= AoCompletarFase;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded_General;
            Instance = null;
        }
    }

    private void Start()
    {
        if (Instance != this)
            return;

        CarregarCena(cenaSplash);
    }

    private void ConfigurarSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void AoCompletarFase(int collected, int total)
    {
        Debug.Log(
            $"<color=yellow>[GameManager]</color> Fase concluída! Moedas: {collected}/{total}. Avançando..."
        );

        CarregarProximaFase();
    }

    /// <summary>
    /// Altera o estado lógico do jogo e dispara comportamentos específicos.
    /// </summary>
    public void TrocarEstado(GameState novoEstado)
    {
        // Gameplay pode ser repetido entre fases.
        if (estadoAtual == novoEstado &&
            novoEstado != GameState.Gameplay)
            return;

        estadoAtual = novoEstado;

        Debug.Log(
            $"<color=cyan>[GameManager]</color> Novo Estado: <b>{estadoAtual}</b>"
        );

        switch (estadoAtual)
        {
            case GameState.Iniciando:
                break;

            case GameState.Gameplay:
                Time.timeScale = 1f;
                IniciarConfiguracaoGameplay();
                break;

            case GameState.MenuPrincipal:
                Time.timeScale = 1f;
                break;

            case GameState.WinGame:
                Time.timeScale = 1f;
                break;
        }
    }

    private void IniciarConfiguracaoGameplay()
    {
        if (gameObject.activeInHierarchy)
        {
            StopAllCoroutines();

            StartCoroutine(ConfigurarPlayerInputRoutine());
            StartCoroutine(ConfigurarGameplayRoutine());
        }
    }

    private IEnumerator ConfigurarGameplayRoutine()
    {
        yield return new WaitForEndOfFrame();

        // Carrega a CenaGUI de forma aditiva, se necessário.
        if (!IsSceneLoaded(cenaGUI))
        {
            Debug.Log(
                "<color=green>[GameManager]</color> Carregando CenaGUI de forma aditiva..."
            );

            SceneManager.LoadSceneAsync(
                cenaGUI,
                LoadSceneMode.Additive
            );
        }

        _playerInputNaCena =
            Object.FindFirstObjectByType<PlayerInput>();

        if (_playerInputNaCena != null)
        {
            _playerInputNaCena.ActivateInput();

            Debug.Log(
                "<color=green>[GameManager]</color> PlayerInput ativado."
            );
        }
    }

    public void CarregarCena(string nomeDaCena)
    {
        if (string.IsNullOrEmpty(nomeDaCena))
        {
            Debug.LogError("[GameManager] Nome de cena inválido.");
            return;
        }

        // Evita inscrições acumuladas.
        SceneManager.sceneLoaded -= AoTerminarDeCarregar;
        SceneManager.sceneLoaded += AoTerminarDeCarregar;

        SceneManager.LoadScene(nomeDaCena);
    }

    /// <summary>
    /// Vai para a próxima fase da lista.
    /// Depois da última, volta ao menu.
    /// </summary>
    public void CarregarProximaFase()
    {
        int proxima = _faseAtual + 1;

        if (proxima < fases.Length)
        {
            _faseAtual = proxima;

            // Limpa dados da fase anterior.
            LevelProgress.Clear();
            GameSaveData.PendingLoad = null;

            GameSaveData novoSave = GameSaveData.Create(
                fases[_faseAtual],
                _faseAtual,
                null
            );

            // Autosave da próxima fase no slot 0.
            bool salvo = SaveManager.Save(0, novoSave);

            if (!salvo)
            {
                Debug.LogError(
                    "[GameManager] Não foi possível salvar a próxima fase."
                );
            }

            CarregarCena(fases[_faseAtual]);
        }
        else
        {
            // Última fase concluída.
            LevelProgress.Clear();
            GameSaveData.PendingLoad = null;

            CarregarCena(cenaMenu);
        }
    }

    /// <summary>
    /// Inicia uma partida nova, sempre na primeira fase.
    /// </summary>
    public void IniciarNovoJogo()
    {
        LevelProgress.Clear();
        GameSaveData.PendingLoad = null;

        _faseAtual = 0;

        Time.timeScale = 1f;

        CarregarCena(fases[0]);
    }

    /// <summary>
    /// Carrega os dados de um slot e restaura a fase salva.
    /// Slot 0 = autosave.
    /// Slot 1 = save manual.
    /// </summary>
    public void CarregarSlot(int slot)
    {
        if (slot != 0 && slot != 1)
        {
            Debug.LogError("[GameManager] Slot inválido.");
            return;
        }

        GameSaveData data = SaveManager.Load(slot);

        if (data == null)
        {
            Debug.LogWarning(
                $"[GameManager] Slot {slot} vazio ou inválido."
            );

            return;
        }

        int index = System.Array.IndexOf(
            fases,
            data.sceneName
        );

        if (index < 0)
        {
            Debug.LogError(
                $"[GameManager] A cena '{data.sceneName}' " +
                "não está configurada na lista de fases."
            );

            return;
        }

        // Restaura o checkpoint original, se existir.
        if (data.hasCheckpoint)
        {
            CheckpointData checkpoint = data.ToCheckpointData();

            if (checkpoint == null)
            {
                Debug.LogError(
                    "[GameManager] Dados do checkpoint inválidos."
                );

                return;
            }

            LevelProgress.Checkpoint = checkpoint;
        }
        else
        {
            LevelProgress.Clear();
        }

        // Entrega o salvamento completo ao LevelManager
        // da próxima cena.
        GameSaveData.PendingLoad = data;

        _faseAtual = index;

        Time.timeScale = 1f;

        // Carregar o slot manual também atualiza o autosave.
        if (slot == 1)
        {
            bool copiado = SaveManager.CopySlot(1, 0);

            if (!copiado)
            {
                Debug.LogError(
                    "[GameManager] Não foi possível atualizar o slot 0."
                );
            }
        }

        Debug.Log(
            $"[GameManager] Carregando slot {slot}: {data.sceneName}"
        );

        // Recarrega a fase mesmo que ela já esteja aberta.
        CarregarCena(data.sceneName);
    }

    /// <summary>
    /// Verifica se existe um autosave válido.
    /// </summary>
    public bool ExisteSaveContinuar()
    {
        return SaveManager.Load(0) != null;
    }

    /// <summary>
    /// Continua a partir do slot 0.
    /// </summary>
    public void ContinuarJogo()
    {
        CarregarSlot(0);
    }

    /// <summary>
    /// Salva o checkpoint atual automaticamente no slot 0.
    /// </summary>
    public void SalvarCheckpointAtual()
    {
        CheckpointData checkpoint = LevelProgress.Checkpoint;

        if (checkpoint == null)
        {
            Debug.LogWarning(
                "[GameManager] Não há checkpoint para salvar."
            );

            return;
        }

        GameSaveData data = GameSaveData.Create(
            checkpoint.sceneName,
            _faseAtual,
            checkpoint
        );

        bool salvo = SaveManager.Save(0, data);

        if (salvo)
        {
            Debug.Log(
                "[GameManager] Checkpoint salvo automaticamente no slot 0."
            );
        }
    }

    /// <summary>
    /// Salva manualmente o estado atual no slot 1
    /// e copia os dados para o slot 0.
    /// </summary>
    public void SalvarJogoManual()
    {
        LevelManager levelManager =
            FindFirstObjectByType<LevelManager>();

        if (levelManager == null)
        {
            Debug.LogWarning(
                "[GameManager] LevelManager não encontrado. Save cancelado."
            );

            return;
        }

        GameSaveData data =
            levelManager.CreateManualSaveData(_faseAtual);

        if (data == null)
            return;

        bool salvo = SaveManager.Save(1, data);

        if (salvo)
        {
            bool copiado = SaveManager.CopySlot(1, 0);

            if (copiado)
            {
                Debug.Log(
                    "[GameManager] Save manual concluído nos slots 0 e 1."
                );
            }
            else
            {
                Debug.LogError(
                    "[GameManager] Slot 1 salvo, mas a cópia para o slot 0 falhou."
                );
            }
        }
    }

    /// <summary>
    /// Recarrega a fase atual.
    /// Utilizado quando o jogador morre.
    /// </summary>
    public void RecarregarFaseAtual()
    {
        if (_faseAtual < 0 || _faseAtual >= fases.Length)
        {
            Debug.LogError(
                "[GameManager] Índice de fase inválido."
            );

            return;
        }

        // Impede que um salvamento manual pendente
        // seja aplicado durante o respawn.
        GameSaveData.PendingLoad = null;

        Time.timeScale = 1f;

        CarregarCena(fases[_faseAtual]);
    }

    public void VoltarAoMenu()
    {
        Time.timeScale = 1f;

        GameSaveData.PendingLoad = null;

        CarregarCena(cenaMenu);
    }

    private void AoTerminarDeCarregar(
        Scene cena,
        LoadSceneMode modo)
    {
        // Desinscreve para evitar inscrições acumuladas.
        SceneManager.sceneLoaded -= AoTerminarDeCarregar;

        if (cena.name == cenaSplash)
            TrocarEstado(GameState.Iniciando);

        if (cena.name == cenaMenu)
            TrocarEstado(GameState.MenuPrincipal);

        if (cena.name == cenaWinGame)
            TrocarEstado(GameState.WinGame);
    }

    // Handler geral para todas as cenas carregadas.
    private void OnSceneLoaded_General(
        Scene cena,
        LoadSceneMode modo)
    {
        AtualizarEstadoParaCena(cena.name);

        GarantirAudioListenerUnico();
    }

    // Centraliza o mapeamento entre nome de cena e GameState.
    private void AtualizarEstadoParaCena(string nomeCena)
    {
        if (string.IsNullOrEmpty(nomeCena))
            return;

        if (nomeCena == cenaSplash)
        {
            TrocarEstado(GameState.Iniciando);
        }
        else if (nomeCena == cenaMenu)
        {
            TrocarEstado(GameState.MenuPrincipal);
        }
        else if (System.Array.IndexOf(fases, nomeCena) >= 0)
        {
            _faseAtual = System.Array.IndexOf(fases, nomeCena);

            TrocarEstado(GameState.Gameplay);
        }
        else if (nomeCena == cenaWinGame)
        {
            TrocarEstado(GameState.WinGame);
        }
    }

    private IEnumerator ConfigurarPlayerInputRoutine()
    {
        yield return new WaitForEndOfFrame();

        _playerInputNaCena =
            Object.FindFirstObjectByType<PlayerInput>();

        if (_playerInputNaCena != null)
        {
            _playerInputNaCena.ActivateInput();

            Debug.Log(
                "<color=green>[GameManager]</color> Controle do Jogador Ativado."
            );
        }
        else
        {
            Debug.LogWarning(
                "[GameManager] PlayerInput não encontrado na cena atual."
            );
        }
    }

    private void GarantirAudioListenerUnico()
    {
        var listeners =
            FindObjectsByType<AudioListener>(
                FindObjectsSortMode.None
            );

        if (listeners == null || listeners.Length <= 1)
            return;

        AudioListener manter = null;

        foreach (var l in listeners)
        {
            if (l == null)
                continue;

            var cam = l.GetComponent<Camera>();

            if (cam != null && cam.isActiveAndEnabled)
            {
                manter = l;
                break;
            }
        }

        if (manter == null)
        {
            foreach (var l in listeners)
            {
                if (l != null && l.enabled)
                {
                    manter = l;
                    break;
                }
            }
        }

        if (manter == null)
            manter = listeners[0];

        int desativados = 0;

        foreach (var l in listeners)
        {
            if (l == null)
                continue;

            if (l != manter && l.enabled)
            {
                l.enabled = false;
                desativados++;
            }
        }

        if (desativados > 0)
        {
            Debug.LogWarning(
                $"[GameManager] Foram encontrados múltiplos AudioListeners. " +
                $"Desativei {desativados} deles para garantir exatamente 1 ativo. " +
                $"Mantido: {manter.gameObject.name}"
            );
        }
    }

    private bool IsSceneLoaded(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).name == sceneName)
                return true;
        }

        return false;
    }

    public void SairDoJogo()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}