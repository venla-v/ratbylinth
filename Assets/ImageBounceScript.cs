using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ImageBounceScript : MonoBehaviour
{
    public Image image;
    public float speed = 18f;
    public float bounceHeight = 20f;
    private Vector3 startPosition;
    private RectTransform rectTransform;

    public bool isBouncing = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        if (isBouncing)
        {
            float yOffset = Mathf.PingPong(Time.time * speed, bounceHeight);
            rectTransform.anchoredPosition = startPosition + new Vector3(0, yOffset, 0);
        }
        else
        {
            rectTransform.anchoredPosition = startPosition;
        }
    }

    public void SetBouncing(bool active)
    {
        isBouncing = active;
        if (!isBouncing && rectTransform != null)
        {
            rectTransform.anchoredPosition = startPosition;
        }
    }
}
