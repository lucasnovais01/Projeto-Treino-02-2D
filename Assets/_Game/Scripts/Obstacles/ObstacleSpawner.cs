using UnityEngine;

// Cria obstáculos com intervalos medidos em distância, na posição deste objeto.
public class ObstacleSpawner : MonoBehaviour
{
    [Tooltip("O molde (prefab) do obstáculo que será copiado.")]
    [SerializeField] private Obstacle obstaclePrefab;

    [Tooltip("Menor espaço livre (unidades) entre dois obstáculos.")]
    [SerializeField] private float minObstacleGap = 7f;

    [Tooltip("Maior espaço livre (unidades) entre dois obstáculos.")]
    [SerializeField] private float maxObstacleGap = 14f;

    [Header("Desbloqueio dos obstáculos")]
    [Tooltip("Pontuação a partir da qual podem aparecer obstáculos altos.")]
    [SerializeField] private int tallObstacleScore = 75;

    [Tooltip("Pontuação a partir da qual podem aparecer obstáculos largos.")]
    [SerializeField] private int wideObstacleScore = 200;

    [Tooltip("Pontuação a partir da qual podem aparecer obstáculos duplos.")]
    [SerializeField] private int doubleObstacleScore = 400;

    private float distanceUntilNext;
    private float floorY;
    private ObstacleType nextType;
    private ObstacleType previousType;
    private bool hasSpawned;

    private void OnValidate()
    {
        minObstacleGap = Mathf.Max(0.1f, minObstacleGap);
        maxObstacleGap = Mathf.Max(minObstacleGap, maxObstacleGap);
        tallObstacleScore = Mathf.Max(0, tallObstacleScore);
        wideObstacleScore = Mathf.Max(tallObstacleScore, wideObstacleScore);
        doubleObstacleScore = Mathf.Max(wideObstacleScore, doubleObstacleScore);
    }

    private void Start()
    {
        // O gerador fica no centro do obstáculo baixo. Recuperamos a altura do chão.
        floorY = transform.position.y - Obstacle.SizeFor(ObstacleType.Low).y * 0.5f;
        ScheduleNext();
    }

    private void Update()
    {
        // Só cria obstáculos enquanto o jogo está rodando (não no menu, nem no Game Over).
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

        // Conta a distância percorrida, assim a separação não muda com a velocidade.
        distanceUntilNext -= GameManager.Instance.CurrentWorldSpeed * Time.deltaTime;

        if (distanceUntilNext <= 0f)
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        Obstacle obstacle = Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
        obstacle.Configure(nextType, floorY);
        previousType = nextType;
        hasSpawned = true;
        ScheduleNext();
    }

    // Sorteia o espaço livre entre as bordas, somando metade da largura de cada peça.
    private void ScheduleNext()
    {
        nextType = ChooseObstacleType();
        float gap = Random.Range(minObstacleGap, maxObstacleGap);

        if (!hasSpawned)
        {
            distanceUntilNext = gap;
            return;
        }

        float previousHalfWidth = Obstacle.SizeFor(previousType).x * 0.5f;
        float nextHalfWidth = Obstacle.SizeFor(nextType).x * 0.5f;
        distanceUntilNext = previousHalfWidth + gap + nextHalfWidth;
    }

    // Cada formato só entra no sorteio depois que a pontuação chega ao limite.
    private ObstacleType ChooseObstacleType()
    {
        int score = GameManager.Instance != null ? GameManager.Instance.Score : 0;
        int availableTypes = 1;

        if (score >= tallObstacleScore) availableTypes++;
        if (score >= wideObstacleScore) availableTypes++;
        if (score >= doubleObstacleScore) availableTypes++;

        return (ObstacleType)Random.Range(0, availableTypes);
    }
}
