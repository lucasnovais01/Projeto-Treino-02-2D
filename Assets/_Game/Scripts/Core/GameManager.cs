using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Os momentos possíveis do jogo.
public enum GameState
{
    Menu,      // tela inicial
    Playing,   // correndo
    Paused,    // pausado (Esc)
    GameOver   // bateu num obstáculo
}

// O "chefe" do jogo: é o único que decide em que momento o jogo está.
// Os outros scripts só perguntam (State) ou avisam (GameOver, Pause...).
// Também conta os pontos da corrida.
public class GameManager : MonoBehaviour
{
    // Acesso fácil de qualquer script: GameManager.Instance
    public static GameManager Instance { get; private set; }

    [Tooltip("Quantos pontos o jogador ganha por segundo correndo.")]
    [SerializeField] private float pointsPerSecond = 10f;

    // Avisos para quem quiser saber (a interface, por exemplo).
    public event Action<GameState> StateChanged;
    public event Action<int> ScoreChanged;

    public GameState State { get; private set; } = GameState.Menu;
    public int Score => Mathf.FloorToInt(scoreExact);

    // Posição no Top 5 da última corrida (0 = recorde). -1 = não entrou.
    public int LastRank { get; private set; } = -1;

    private float scoreExact;

    // "static" sobrevive quando a cena é recarregada: diz se a próxima
    // cena deve começar já correndo (Jogar de novo) ou no menu.
    private static bool startPlayingOnLoad;

    // Garante que o "static" acima volta ao normal toda vez que o Play é apertado no Editor.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        startPlayingOnLoad = false;
        Instance = null;
    }

    private void Awake()
    {
        Instance = this;

        // Time.timeScale vale para o jogo todo e sobrevive ao recarregar a cena,
        // então sempre começamos com o tempo andando normalmente.
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (startPlayingOnLoad)
        {
            startPlayingOnLoad = false;
            StartGame();
        }
        else
        {
            SetState(GameState.Menu);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (State == GameState.Playing)
        {
            int before = Score;
            scoreExact += pointsPerSecond * Time.deltaTime;

            if (Score != before)
            {
                ScoreChanged?.Invoke(Score);
            }
        }

        HandleKeyboardShortcuts();
    }

    // Atalhos de teclado de cada tela.
    private void HandleKeyboardShortcuts()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        switch (State)
        {
            case GameState.Menu:
                if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) StartGame();
                break;
            case GameState.Playing:
                if (keyboard.escapeKey.wasPressedThisFrame) Pause();
                break;
            case GameState.Paused:
                if (keyboard.escapeKey.wasPressedThisFrame) Resume();
                break;
            case GameState.GameOver:
                if (keyboard.rKey.wasPressedThisFrame) Restart();
                break;
        }
    }

    // ---------- Ações (os botões do menu chamam estes métodos) ----------

    public void StartGame()
    {
        scoreExact = 0f;
        LastRank = -1;
        ScoreChanged?.Invoke(0);
        SetState(GameState.Playing);
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;
        Time.timeScale = 0f; // congela o jogo
        SetState(GameState.Paused);
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;
        Time.timeScale = 1f; // descongela
        SetState(GameState.Playing);
    }

    // Chamado pelo obstáculo quando encosta no jogador.
    public void GameOver()
    {
        if (State != GameState.Playing) return;
        Time.timeScale = 0f; // congela a cena no momento da batida
        LastRank = HighScores.Add(Score);
        SetState(GameState.GameOver);
    }

    // Jogar de novo: recarrega a cena e já começa correndo.
    public void Restart()
    {
        startPlayingOnLoad = true;
        ReloadScene();
    }

    // Voltar ao menu: recarrega a cena e mostra a tela inicial.
    public void GoToMenu()
    {
        startPlayingOnLoad = false;
        ReloadScene();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        // No Editor não dá para "fechar o jogo", então só paramos o Play.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Interno ----------

    // Recarregar a cena apaga tudo (obstáculos, posição do jogador) e começa limpo.
    private void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetState(GameState newState)
    {
        State = newState;
        StateChanged?.Invoke(newState);
    }
}
