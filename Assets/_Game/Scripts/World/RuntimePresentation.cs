using UnityEngine;

// Monta os detalhes visuais simples do protótipo sem depender de pacotes externos.
public static class RuntimePresentation
{
    private static Sprite squareSprite;

    public static void ApplySceneLook()
    {
        Camera gameCamera = Camera.main;
        if (gameCamera != null)
        {
            gameCamera.clearFlags = CameraClearFlags.SolidColor;
            gameCamera.backgroundColor = ColorFromHex("#24364B");
            CreateClouds(gameCamera);
        }

        GameObject ground = GameObject.Find("Ground");
        if (ground != null)
        {
            SpriteRenderer groundRenderer = ground.GetComponent<SpriteRenderer>();
            if (groundRenderer != null) groundRenderer.enabled = false;

            Camera cameraForGround = Camera.main;
            if (cameraForGround != null && GameObject.Find("Scrolling Ground Decoration") == null)
            {
                float halfWidth = cameraForGround.orthographicSize * cameraForGround.aspect;
                var scrollingGround = new GameObject("Scrolling Ground Decoration");
                scrollingGround.AddComponent<GroundScroller>().Initialize(
                    cameraForGround.transform.position.x - halfWidth,
                    cameraForGround.transform.position.x + halfWidth,
                    ground.transform.position.y);
            }
        }

        GameObject player = GameObject.Find("Player");
        if (player != null && player.GetComponent<PlayerAppearance>() == null)
        {
            player.AddComponent<PlayerAppearance>();
        }
    }

    internal static Sprite SquareSprite
    {
        get
        {
            if (squareSprite != null) return squareSprite;

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                name = "Runtime White Pixel",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            squareSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            squareSprite.name = "Runtime White Pixel Sprite";
            squareSprite.hideFlags = HideFlags.DontSave;
            return squareSprite;
        }
    }

    internal static Color ColorFromHex(string value)
    {
        ColorUtility.TryParseHtmlString(value, out Color color);
        return color;
    }

    private static void CreateClouds(Camera gameCamera)
    {
        if (GameObject.Find("Cloud Left") != null) return;

        float halfWidth = gameCamera.orthographicSize * gameCamera.aspect;
        float cloudY = gameCamera.transform.position.y + gameCamera.orthographicSize * 0.48f;
        CreateCloud("Cloud Left", gameCamera.transform.position.x - halfWidth + 2f, cloudY, 1f);
        CreateCloud("Cloud Center", gameCamera.transform.position.x + 1f, cloudY - 0.8f, 0.7f);
        CreateCloud("Cloud Right", gameCamera.transform.position.x + halfWidth - 1f, cloudY + 0.2f, 1.2f);
    }

    internal static void AddGroundPart(Transform parent, string name, Vector2 position, Vector2 size, string color)
    {
        var part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;

        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = SquareSprite;
        renderer.color = ColorFromHex(color);
        renderer.sortingOrder = -1;
    }

    private static void CreateCloud(string name, float x, float y, float scale)
    {
        var cloud = new GameObject(name);
        cloud.transform.position = new Vector3(x, y, 2f);
        cloud.transform.localScale = Vector3.one * scale;
        cloud.AddComponent<ParallaxCloud>();

        AddCloudPart(cloud.transform, new Vector2(0f, 0f), new Vector2(1.4f, 0.28f));
        AddCloudPart(cloud.transform, new Vector2(-0.28f, 0.12f), new Vector2(0.58f, 0.42f));
        AddCloudPart(cloud.transform, new Vector2(0.25f, 0.16f), new Vector2(0.66f, 0.5f));
    }

    private static void AddCloudPart(Transform parent, Vector2 position, Vector2 size)
    {
        var part = new GameObject("Cloud Shape");
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;

        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = SquareSprite;
        renderer.color = ColorFromHex("#A9C7D2");
        renderer.sortingOrder = -10;
    }
}

// As nuvens acompanham o mundo bem devagar e voltam pela direita ao sair da câmera.
public class ParallaxCloud : MonoBehaviour
{
    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

        float speed = GameManager.Instance.CurrentWorldSpeed * 0.08f;
        transform.position += Vector3.left * speed * Time.deltaTime;

        Camera gameCamera = Camera.main;
        if (gameCamera == null) return;

        float halfWidth = gameCamera.orthographicSize * gameCamera.aspect;
        float leftEdge = gameCamera.transform.position.x - halfWidth - 2f;
        if (transform.position.x < leftEdge)
        {
            Vector3 position = transform.position;
            position.x = gameCamera.transform.position.x + halfWidth + 2f;
            transform.position = position;
        }
    }
}
