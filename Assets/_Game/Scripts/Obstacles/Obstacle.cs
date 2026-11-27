using UnityEngine;

public enum ObstacleType
{
    Low,
    Tall,
    Wide,
    Double
}

// Um obstáculo: anda sozinho para a esquerda e se apaga quando sai da tela.
// A velocidade é compartilhada pelo GameManager e pode aumentar durante a corrida.
[RequireComponent(typeof(Rigidbody2D))]
public class Obstacle : MonoBehaviour
{
    private const float LowHeight = 1.2f;

    [Tooltip("Quando passar deste X (bem à esquerda, fora da tela), o obstáculo é apagado.")]
    [SerializeField] private float destroyAtX = -15f;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Configure(ObstacleType type, float floorY)
    {
        Vector2 size = SizeFor(type);
        transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            switch (type)
            {
                case ObstacleType.Tall: spriteRenderer.color = RuntimePresentation.ColorFromHex("#F2A447"); break;
                case ObstacleType.Wide: spriteRenderer.color = RuntimePresentation.ColorFromHex("#A967D5"); break;
                case ObstacleType.Double: spriteRenderer.color = RuntimePresentation.ColorFromHex("#58AFC4"); break;
                default: spriteRenderer.color = RuntimePresentation.ColorFromHex("#E45F54"); break;
            }
        }

        if (type == ObstacleType.Double && transform.Find("Double Seam") == null)
        {
            var seam = new GameObject("Double Seam").transform;
            seam.SetParent(transform, false);
            seam.localScale = new Vector3(0.035f, 0.85f, 1f);

            SpriteRenderer seamRenderer = seam.gameObject.AddComponent<SpriteRenderer>();
            seamRenderer.sprite = RuntimePresentation.SquareSprite;
            seamRenderer.color = RuntimePresentation.ColorFromHex("#397A8A");
            seamRenderer.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder + 1 : 1;
        }

        // Mantém a base apoiada no chão mesmo quando a altura muda.
        Vector3 position = transform.position;
        position.y = floorY + size.y * 0.5f;
        transform.position = position;
    }

    public static Vector2 SizeFor(ObstacleType type)
    {
        switch (type)
        {
            case ObstacleType.Tall: return new Vector2(0.6f, 1.8f);
            case ObstacleType.Wide: return new Vector2(2f, 0.9f);
            case ObstacleType.Double: return new Vector2(1.6f, LowHeight);
            default: return new Vector2(0.8f, LowHeight);
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance == null) return;

        // Kinematic = a física não empurra o obstáculo; quem manda nele é este script.
        body.linearVelocity = Vector2.left * GameManager.Instance.CurrentWorldSpeed;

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
