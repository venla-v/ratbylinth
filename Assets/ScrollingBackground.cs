using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ScrollingBackground : MonoBehaviour
{
    public float verticalTiles = 5f;

    [Range(0f, 1.5f)]
    public float speedMultiplier = 0.05f;

    public Camera targetCamera;

    private RawImage rawImage;
    private RectTransform rectTransform;

    void Awake()
    {
        rawImage = GetComponent<RawImage>();
        rectTransform = GetComponent<RectTransform>();
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (targetCamera == null || rawImage.texture == null) return;

        // Use the actual rendered RectTransform dimensions so Canvas Scaler never distorts proportions
        float rectWidth = rectTransform.rect.width;
        float rectHeight = rectTransform.rect.height;
        if (rectHeight <= 0f) return;

        float rectAspect = rectWidth / rectHeight;

        // Account for the texture's own aspect ratio so each tile renders as a true 1:1 square
        float texAspect = (float)rawImage.texture.width / Mathf.Max(1, rawImage.texture.height);

        float tilesY = verticalTiles;
        float tilesX = (verticalTiles * rectAspect) / texAspect;

        float worldScreenHeight = targetCamera.orthographicSize * 2f;
        float worldTileSize = worldScreenHeight / verticalTiles;

        float offsetX = (targetCamera.transform.position.x / worldTileSize) * speedMultiplier;
        float offsetY = (targetCamera.transform.position.y / worldTileSize) * speedMultiplier;

        rawImage.uvRect = new Rect(offsetX, offsetY, tilesX, tilesY);
    }
}