using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TextScript : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public float speed = 0.3f;
    public float bounceHeight = 0.3f;
    private Vector3 startPosition;
    private RectTransform rectTransform;
    private void Start()
    {
        // Store the starting position of the title text
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        // Make the title text bounce up and down
        float yOffset = Mathf.PingPong(Time.time * speed, bounceHeight);
        rectTransform.anchoredPosition = startPosition + new Vector3(0, yOffset, 0);
    }
}
