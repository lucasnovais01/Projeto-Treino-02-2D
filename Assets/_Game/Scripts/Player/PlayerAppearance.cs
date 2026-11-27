using UnityEngine;

// Aparência flat do personagem montada com formas simples durante a partida.
public class PlayerAppearance : MonoBehaviour
{
    private Transform body;
    private Transform leftLeg;
    private Transform rightLeg;
    private PlayerJump jump;
    private Rigidbody2D playerBody;

    private void Awake()
    {
        jump = GetComponent<PlayerJump>();
        playerBody = GetComponent<Rigidbody2D>();

        SpriteRenderer originalRenderer = GetComponent<SpriteRenderer>();
        if (originalRenderer != null) originalRenderer.enabled = false;

        BuildCharacter();
    }

    private void Update()
    {
        bool running = GameManager.Instance != null
            && GameManager.Instance.State == GameState.Playing
            && jump != null
            && jump.IsGrounded();

        if (running)
        {
            float stride = Mathf.Sin(Time.time * 18f) * 28f;
            leftLeg.localRotation = Quaternion.Euler(0f, 0f, stride);
            rightLeg.localRotation = Quaternion.Euler(0f, 0f, -stride);
            body.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(Time.time * 18f)) * 0.035f, 0f);
        }
        else
        {
            leftLeg.localRotation = Quaternion.identity;
            rightLeg.localRotation = Quaternion.identity;
            body.localPosition = Vector3.zero;

            if (playerBody != null && Mathf.Abs(playerBody.linearVelocity.y) > 0.1f)
            {
                body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(playerBody.linearVelocity.y * 0.5f, -8f, 8f));
            }
            else
            {
                body.localRotation = Quaternion.identity;
            }
        }
    }

    public void Land()
    {
        StopAllCoroutines();
        StartCoroutine(LandingSquash());
    }

    private System.Collections.IEnumerator LandingSquash()
    {
        Vector3 originalScale = body.localScale;
        body.localScale = new Vector3(1.12f, 0.82f, 1f);
        yield return new WaitForSecondsRealtime(0.1f);
        body.localScale = originalScale;
    }

    private void BuildCharacter()
    {
        body = new GameObject("Dinosaur Body").transform;
        body.SetParent(transform, false);

        AddPart(body, "Tail", new Vector2(-0.48f, -0.02f), new Vector2(0.42f, 0.18f), "#239C62", -15f, 0);
        AddPart(body, "Body", new Vector2(0f, -0.04f), new Vector2(0.78f, 0.62f), "#36C27A", 0f, 1);
        AddPart(body, "Belly", new Vector2(0.13f, -0.08f), new Vector2(0.36f, 0.4f), "#C8F0A5", 0f, 2);
        AddPart(body, "Neck", new Vector2(0.28f, 0.24f), new Vector2(0.26f, 0.4f), "#36C27A", -8f, 2);
        AddPart(body, "Head", new Vector2(0.39f, 0.43f), new Vector2(0.48f, 0.34f), "#36C27A", 0f, 3);
        AddPart(body, "Snout", new Vector2(0.59f, 0.34f), new Vector2(0.28f, 0.16f), "#86D990", 0f, 4);
        AddPart(body, "Eye", new Vector2(0.46f, 0.48f), new Vector2(0.07f, 0.09f), "#17313B", 0f, 5);

        leftLeg = CreateLeg("Left Leg", -0.19f);
        rightLeg = CreateLeg("Right Leg", 0.12f);
    }

    private Transform CreateLeg(string name, float x)
    {
        var pivot = new GameObject(name).transform;
        pivot.SetParent(transform, false);
        pivot.localPosition = new Vector3(x, -0.33f, 0f);
        AddPart(pivot, "Foot", new Vector2(0f, -0.12f), new Vector2(0.18f, 0.28f), "#F2A447", 0f, 0);
        return pivot;
    }

    private static void AddPart(Transform parent, string name, Vector2 position, Vector2 size, string color, float rotation, int order)
    {
        var part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        part.transform.localRotation = Quaternion.Euler(0f, 0f, rotation);

        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = RuntimePresentation.SquareSprite;
        renderer.color = RuntimePresentation.ColorFromHex(color);
        renderer.sortingOrder = order;
    }
}
