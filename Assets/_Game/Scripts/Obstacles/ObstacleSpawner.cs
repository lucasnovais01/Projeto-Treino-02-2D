using UnityEngine;

// Cria obstáculos de tempos em tempos, na posição deste objeto (fora da tela, à direita).
public class ObstacleSpawner : MonoBehaviour
{
    [Tooltip("O molde (prefab) do obstáculo que será copiado.")]
    [SerializeField] private Obstacle obstaclePrefab;

    [Tooltip("Velocidade com que os obstáculos andam para a esquerda.")]
    [SerializeField] private float obstacleSpeed = 6f;

    [Tooltip("Menor tempo (segundos) entre um obstáculo e o próximo.")]
    [SerializeField] private float minInterval = 1.2f;

    [Tooltip("Maior tempo (segundos) entre um obstáculo e o próximo.")]
    [SerializeField] private float maxInterval = 2.5f;

    private float timeUntilNext;

    private void Start()
    {
        ScheduleNext();
    }

    private void Update()
    {
        // Só cria obstáculos enquanto o jogo está rodando (não no menu, nem no Game Over).
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

        // Conta o tempo para trás; quando chega a zero, cria um obstáculo.
        timeUntilNext -= Time.deltaTime;

        if (timeUntilNext <= 0f)
        {
            Spawn();
            ScheduleNext();
        }
    }

    private void Spawn()
    {
        Obstacle obstacle = Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
        obstacle.Speed = obstacleSpeed;
    }

    // Sorteia quanto tempo falta para o próximo obstáculo.
    private void ScheduleNext()
    {
        timeUntilNext = Random.Range(minInterval, maxInterval);
    }
}
