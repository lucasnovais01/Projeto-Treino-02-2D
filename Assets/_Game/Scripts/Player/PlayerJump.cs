using UnityEngine;
using UnityEngine.InputSystem;

// Faz o jogador pular com Espaço ou Seta para cima, mas só quando ele está no chão.
// Precisa de um Rigidbody 2D (física) e de um Collider 2D (corpo que encosta nas coisas).
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerJump : MonoBehaviour
{
    [Tooltip("Velocidade para cima no momento do pulo. Maior = pulo mais alto.")]
    [SerializeField] private float jumpVelocity = 12f;

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private ContactFilter2D groundFilter;
    private bool jumpRequested;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();

        // "Chão" é qualquer coisa que encosta EMBAIXO do jogador
        // (uma superfície virada para cima, entre 45° e 135°).
        // Assim, encostar de lado num obstáculo não conta como estar no chão.
        groundFilter = new ContactFilter2D();
        groundFilter.SetNormalAngle(45f, 135f);
    }

    private void Update()
    {
        // Só pula enquanto o jogo está rodando (não no menu, na pausa ou no Game Over).
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

        // O Update roda uma vez por frame: é onde lemos o teclado.
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        // O FixedUpdate roda no ritmo da física: é onde mexemos no Rigidbody.
        if (jumpRequested && IsGrounded())
        {
            // Mantém a velocidade de lado e troca a de cima pela velocidade do pulo.
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpVelocity);
        }

        jumpRequested = false;
    }

    // Está encostando em algo embaixo dos pés?
    public bool IsGrounded()
    {
        return bodyCollider.IsTouching(groundFilter);
    }
}
