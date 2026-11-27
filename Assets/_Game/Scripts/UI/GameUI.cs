using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

// Controla as telas do jogo (menu, HUD, pausa, Game Over).
// Ele não decide nada sozinho: só escuta o GameManager e mostra a tela certa.
// Os botões, ao serem clicados, pedem a ação para o GameManager.
public class GameUI : MonoBehaviour
{
    [Header("Telas (cada uma é um objeto filho do Canvas)")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Textos")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text menuHighScoresText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text newRecordText;
    [SerializeField] private TMP_Text gameOverHighScoresText;

    [Header("Botões")]
    [SerializeField] private UnityEngine.UI.Button playButton;
    [SerializeField] private UnityEngine.UI.Button quitButton;
    [SerializeField] private UnityEngine.UI.Button resumeButton;
    [SerializeField] private UnityEngine.UI.Button pauseMenuButton;
    [SerializeField] private UnityEngine.UI.Button retryButton;
    [SerializeField] private UnityEngine.UI.Button gameOverMenuButton;

    private GameManager game;

    private void Start()
    {
        game = GameManager.Instance;
        if (game == null)
        {
            Debug.LogError("GameUI: nenhum GameManager na cena.");
            return;
        }

        // Liga cada botão à ação do GameManager.
        playButton.onClick.AddListener(game.StartGame);
        quitButton.onClick.AddListener(game.QuitGame);
        resumeButton.onClick.AddListener(game.Resume);
        pauseMenuButton.onClick.AddListener(game.GoToMenu);
        retryButton.onClick.AddListener(game.Restart);
        gameOverMenuButton.onClick.AddListener(game.GoToMenu);

        playButton.onClick.AddListener(GameFeel.PlayButton);
        quitButton.onClick.AddListener(GameFeel.PlayButton);
        resumeButton.onClick.AddListener(GameFeel.PlayButton);
        pauseMenuButton.onClick.AddListener(GameFeel.PlayButton);
        retryButton.onClick.AddListener(GameFeel.PlayButton);
        gameOverMenuButton.onClick.AddListener(GameFeel.PlayButton);

        // Passa a escutar os avisos do GameManager.
        game.StateChanged += ShowScreenFor;
        game.ScoreChanged += UpdateScore;

        // Mostra a tela do momento atual (caso o GameManager já tenha começado antes).
        ShowScreenFor(game.State);
        UpdateScore(game.Score);
    }

    private void OnDestroy()
    {
        if (game != null)
        {
            game.StateChanged -= ShowScreenFor;
            game.ScoreChanged -= UpdateScore;
        }
    }

    // Liga só a tela que combina com o momento do jogo.
    private void ShowScreenFor(GameState state)
    {
        menuPanel.SetActive(state == GameState.Menu);
        // A pontuação do canto aparece correndo e na pausa. No Game Over ela já aparece grande no centro.
        hudPanel.SetActive(state == GameState.Playing || state == GameState.Paused);
        pausePanel.SetActive(state == GameState.Paused);
        gameOverPanel.SetActive(state == GameState.GameOver);

        if (state == GameState.Menu)
        {
            menuHighScoresText.text = FormatHighScores(HighScores.Load(), -1);
        }
        else if (state == GameState.GameOver)
        {
            finalScoreText.text = game.Score.ToString("D5");
            newRecordText.text = RecordMessage(game.LastRank);
            gameOverHighScoresText.text = FormatHighScores(HighScores.Load(), game.LastRank);
        }
    }

    private void UpdateScore(int score)
    {
        scoreText.text = score.ToString("D5"); // 5 dígitos: 00042
    }

    private static string RecordMessage(int rank)
    {
        if (rank == 0) return "NOVO RECORDE!";
        if (rank > 0) return "Entrou no Top 5: " + (rank + 1) + "º lugar";
        return "";
    }

    // Monta a lista do Top 5. As "tags" entre < > são do TextMeshPro:
    // <size> muda o tamanho, <color> a cor, <cspace> o espaço entre letras e
    // <mspace> deixa todos os caracteres com a mesma largura (assim os números ficam alinhados).
    // highlight = posição para destacar em amarelo (a corrida que acabou de entrar), ou -1.
    private static string FormatHighScores(List<int> scores, int highlight)
    {
        var text = new StringBuilder("<size=24><color=#B3B8C2><cspace=0.3em>RECORDES</cspace></color></size>\n");
        text.Append("<mspace=0.6em>");
        for (int i = 0; i < HighScores.MaxEntries; i++)
        {
            string value = i < scores.Count ? scores[i].ToString("D5") : "-----";
            string line = (i + 1) + ".  " + value;
            text.Append(i == highlight ? "<color=#F2B21E>" + line + "</color>" : line);
            if (i < HighScores.MaxEntries - 1) text.Append('\n');
        }
        text.Append("</mspace>");
        return text.ToString();
    }
}
