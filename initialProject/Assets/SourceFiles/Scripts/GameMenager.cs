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

        // Sempre começa como Iniciando
        estadoAtual = GameState.Iniciando;
        Debug.Log($"<color=cyan>[GameManager]</color> Estado inicial forçado: <b>{estadoAtual}</b>");

        SceneManager.sceneLoaded += OnSceneLoaded_General;
        GarantirAudioListenerUnico();
    }

    private void OnDestroy()
    {
        // Limpar inscrição para evitar leaks
        SceneManager.sceneLoaded -= OnSceneLoaded_General;
    }

    private void Start()
    {
        // Garante que o jogo comece carregando a primeira cena lógica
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

    /// <summary>
    /// Altera o estado lógico do jogo e dispara comportamentos específicos.
    /// </summary>
    public void TrocarEstado(GameState novoEstado)
    {
        // Gameplay é permitido repetir: ao ir de uma fase para outra o estado continua Gameplay,
        // mas a CenaGUI e o PlayerInput precisam ser configurados de novo.
        if (estadoAtual == novoEstado && novoEstado != GameState.Gameplay) return;

        estadoAtual = novoEstado;
        Debug.Log($"<color=cyan>[GameManager]</color> Novo Estado: <b>{estadoAtual}</b>");

        switch (estadoAtual)
        {
            case GameState.Iniciando:
                break;
            case GameState.Gameplay:
                Time.timeScale = 1f;
                IniciarConfiguracaoGameplay();
                break;
            case GameState.MenuPrincipal:
                Time.timeScale = 1f; // Garante tempo normal no menu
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

        // Carrega a CenaGUI de forma aditiva (se ainda não estiver carregada)
        if (!IsSceneLoaded(cenaGUI))
        {
            Debug.Log($"<color=green>[GameManager]</color> Carregando CenaGUI de forma aditiva...");
            SceneManager.LoadSceneAsync(cenaGUI, LoadSceneMode.Additive);
        }

        // Configura PlayerInput
        _playerInputNaCena = Object.FindFirstObjectByType<PlayerInput>();
        if (_playerInputNaCena != null)
        {
            _playerInputNaCena.ActivateInput();
            Debug.Log("<color=green>[GameManager]</color> PlayerInput ativado.");
        }
    }

    public void CarregarCena(string nomeDaCena)
    {
        // Inscreve no evento antes de carregar
        SceneManager.sceneLoaded += AoTerminarDeCarregar;
        SceneManager.LoadScene(nomeDaCena);
    }

    /// <summary>
    /// Vai para a próxima fase da lista. Depois da última, volta ao menu.
    /// </summary>
    public void CarregarProximaFase()
    {
        int proxima = _faseAtual + 1;

        if (proxima < fases.Length)
        {
            CarregarCena(fases[proxima]);
        }
        else
        {
            LevelProgress.Clear();
            CarregarCena(cenaMenu); // fim do jogo
        }
    }

    public void IniciarNovoJogo()
    {
        LevelProgress.Clear();
        CarregarCena(fases[0]);
    }

    public void CarregarSlot(int slot)
    {
        // TODO etapa 6: ler o save do slot, recarregar a fase salva e restaurar o checkpoint
        Debug.LogWarning($"[GameManager] CarregarSlot({slot}) ainda não implementado (etapa 6).");
    }

    public void VoltarAoMenu()
    {
        Time.timeScale = 1f;
        CarregarCena(cenaMenu);
    }

    private void AoTerminarDeCarregar(Scene cena, LoadSceneMode modo)
    {
        // Importante: Desinscrever sempre para evitar vazamento de memória
        SceneManager.sceneLoaded -= AoTerminarDeCarregar;

        // Lógica de troca de estado baseada na cena carregada
        if (cena.name == cenaSplash)
            TrocarEstado(GameState.Iniciando);

        if (cena.name == cenaMenu)
            TrocarEstado(GameState.MenuPrincipal);

        if (cena.name == cenaWinGame)
            TrocarEstado(GameState.WinGame);
    }

    // Handler geral para todas as cenas carregadas
    private void OnSceneLoaded_General(Scene cena, LoadSceneMode modo)
    {
        AtualizarEstadoParaCena(cena.name);
        GarantirAudioListenerUnico();
    }

    // Centraliza o mapeamento entre nome de cena e GameState
    private void AtualizarEstadoParaCena(string nomeCena)
    {
        if (string.IsNullOrEmpty(nomeCena)) return;

        if (nomeCena == cenaSplash)
            TrocarEstado(GameState.Iniciando);
        else if (nomeCena == cenaMenu)
            TrocarEstado(GameState.MenuPrincipal);
        else if (System.Array.IndexOf(fases, nomeCena) >= 0)
        {
            _faseAtual = System.Array.IndexOf(fases, nomeCena);
            TrocarEstado(GameState.Gameplay);
        }
        else if (nomeCena == cenaWinGame)
            TrocarEstado(GameState.WinGame);
    }

    private IEnumerator ConfigurarPlayerInputRoutine()
    {
        yield return new WaitForEndOfFrame();

        _playerInputNaCena = Object.FindFirstObjectByType<PlayerInput>();

        if (_playerInputNaCena != null)
        {
            _playerInputNaCena.ActivateInput();
            Debug.Log("<color=green>[GameManager]</color> Controle do Jogador Ativado.");
        }
        else
        {
            Debug.LogWarning("[GameManager] PlayerInput não encontrado na cena atual.");
        }
    }

    private void GarantirAudioListenerUnico()
    {
        var listeners = FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
        if (listeners == null || listeners.Length <= 1) return;

        AudioListener manter = null;

        foreach (var l in listeners)
        {
            if (l == null) continue;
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
        {
            manter = listeners[0];
        }

        int desativados = 0;
        foreach (var l in listeners)
        {
            if (l == null) continue;
            if (l != manter && l.enabled)
            {
                l.enabled = false;
                desativados++;
            }
        }

        if (desativados > 0)
        {
            Debug.LogWarning($"[GameManager] Foram encontrados múltiplos AudioListeners. Desativei {desativados} deles para garantir exatamente 1 ativo. Mantido: {manter.gameObject.name}");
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