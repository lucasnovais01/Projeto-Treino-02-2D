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

    [Tooltip("Quantos pontos por segundo o jogador ganha quando a velocidade está no valor inicial.")]
    [SerializeField] private float pointsPerSecond = 10f;

    [Header("Velocidade do mundo")]
    [Tooltip("Velocidade inicial dos obstáculos, em unidades por segundo.")]
    [SerializeField] private float initialWorldSpeed = 6f;

    [Tooltip("Quanto a velocidade aumenta por segundo.")]
    [SerializeField] private float worldSpeedIncreasePerSecond = 0.15f;

    [Tooltip("Limite máximo da velocidade dos obstáculos.")]
    [SerializeField] private float maxWorldSpeed = 14f;

    // Avisos para quem quiser saber (a interface, por exemplo).
    public event Action<GameState> StateChanged;
    public event Action<int> ScoreChanged;

    public GameState State { get; private set; } = GameState.Menu;
    public int Score => Mathf.FloorToInt(scoreExact);
    public float CurrentWorldSpeed { get; private set; }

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

    private void OnValidate()
    {
        pointsPerSecond = Mathf.Max(0f, pointsPerSecond);
        initialWorldSpeed = Mathf.Max(0.1f, initialWorldSpeed);
        worldSpeedIncreasePerSecond = Mathf.Max(0f, worldSpeedIncreasePerSecond);
        maxWorldSpeed = Mathf.Max(initialWorldSpeed, maxWorldSpeed);
    }

    private void Awake()
    {
        Instance = this;
        GameFeel.Initialize();

        // Time.timeScale vale para o jogo todo e sobrevive ao recarregar a cena,
        // então sempre começamos com o tempo andando normalmente.
        Time.timeScale = 1f;
        CurrentWorldSpeed = initialWorldSpeed;
    }

    private void Start()
    {
        RuntimePresentation.ApplySceneLook();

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
            CurrentWorldSpeed = Mathf.MoveTowards(
                CurrentWorldSpeed,
                maxWorldSpeed,
                worldSpeedIncreasePerSecond * Time.deltaTime);

            // Mantém Points Per Second por segundo na velocidade inicial e aumenta
            // a pontuação conforme o mundo percorre mais unidades por segundo.
            float pointsPerUnit = pointsPerSecond / initialWorldSpeed;
            scoreExact += CurrentWorldSpeed * pointsPerUnit * Time.deltaTime;

            if (Score != before)
            {
                ScoreChanged?.Invoke(Score);

                if (Score / 100 > before / 100)
                {
                    GameFeel.PlayMilestone();
                }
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
        CurrentWorldSpeed = initialWorldSpeed;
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
        GameFeel.PlayCrash(Camera.main);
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
