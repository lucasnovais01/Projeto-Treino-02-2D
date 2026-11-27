using System.Collections.Generic;
using UnityEngine;

// Faixas decorativas passam sob o personagem; o collider original do chão fica parado.
public class GroundScroller : MonoBehaviour
{
    private readonly List<Transform> tiles = new List<Transform>();
    private float tileWidth = 4f;
    private float leftEdge;

    public void Initialize(float cameraLeft, float cameraRight, float groundY)
    {
        leftEdge = cameraLeft - tileWidth;
        float rightEdge = cameraRight + tileWidth;
        int tileCount = Mathf.CeilToInt((rightEdge - leftEdge) / tileWidth) + 1;

        for (int i = 0; i < tileCount; i++)
        {
            float x = leftEdge + tileWidth * (i + 0.5f);
            CreateTile(x, groundY, i);
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

        float speed = GameManager.Instance.CurrentWorldSpeed * 0.7f;
        foreach (Transform tile in tiles)
        {
            tile.position += Vector3.left * speed * Time.deltaTime;
        }

        float rightmostX = float.MinValue;
        foreach (Transform tile in tiles)
        {
            rightmostX = Mathf.Max(rightmostX, tile.position.x);
        }

        foreach (Transform tile in tiles)
        {
            if (tile.position.x < leftEdge - tileWidth * 0.5f)
            {
                Vector3 position = tile.position;
                position.x = rightmostX + tileWidth;
                tile.position = position;
                rightmostX = position.x;
            }
        }
    }

    private void CreateTile(float x, float y, int index)
    {
        var tile = new GameObject("Ground Tile").transform;
        tile.SetParent(transform, false);
        tile.position = new Vector3(x, y, 0f);
        tiles.Add(tile);

        string baseColor = index % 2 == 0 ? "#47736D" : "#416B65";
        RuntimePresentation.AddGroundPart(tile, "Ground", Vector2.zero, new Vector2(tileWidth, 1f), baseColor);
        RuntimePresentation.AddGroundPart(tile, "Top Edge", new Vector2(0f, 0.43f), new Vector2(tileWidth, 0.12f), "#8CCB87");

        // Pedrinhas simples dão movimento visível sem usar imagens externas.
        RuntimePresentation.AddGroundPart(tile, "Stone A", new Vector2(-1.15f, 0.08f), new Vector2(0.22f, 0.06f), "#76948A");
        RuntimePresentation.AddGroundPart(tile, "Stone B", new Vector2(0.62f, -0.18f), new Vector2(0.14f, 0.05f), "#355A55");
    }
}
