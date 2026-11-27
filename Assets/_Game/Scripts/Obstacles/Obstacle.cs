using UnityEngine;

// Um obstáculo: anda sozinho para a esquerda e se apaga quando sai da tela.
// Quem cria e define a velocidade é o ObstacleSpawner.
[RequireComponent(typeof(Rigidbody2D))]
public class Obstacle : MonoBehaviour
{
    [Tooltip("Velocidade para a esquerda (unidades por segundo). O ObstacleSpawner define este valor.")]
    [SerializeField] private float speed = 6f;

    [Tooltip("Quando passar deste X (bem à esquerda, fora da tela), o obstáculo é apagado.")]
    [SerializeField] private float destroyAtX = -15f;

    private Rigidbody2D body;

    public float Speed
    {
        get => speed;
        set => speed = value;
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Kinematic = a física não empurra o obstáculo; quem manda nele é este script.
        body.linearVelocity = Vector2.left * speed;

        // Saiu da tela pela esquerda? Apaga, para não acumular objetos esquecidos.
        if (body.position.x < destroyAtX)
        {
            Destroy(gameObject);
        }
    }

    // O Collider do obstáculo é um Trigger (sensor): avisa quando algo entra nele.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Encostou no jogador? Bateu, perdeu.
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
