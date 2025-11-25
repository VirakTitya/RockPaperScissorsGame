using UnityEngine;

public class FloatingAnimation : MonoBehaviour
{
    public float amplitude = 10f; // Height of the float
    public float frequency = 1f;  // Speed of the float

    private RectTransform rectTransform;
    private Vector2 startPos;
    private float timeOffset;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
        // Random offset to make animations look less mechanical if multiple objects use it
        timeOffset = Random.Range(0f, 2f * Mathf.PI);
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * frequency + timeOffset) * amplitude;
        rectTransform.anchoredPosition = new Vector2(startPos.x, newY);
    }
}
