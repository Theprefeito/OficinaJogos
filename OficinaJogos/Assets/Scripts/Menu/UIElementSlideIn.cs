
using UnityEngine;
using System.Collections;

public class UIElementSlideIn : MonoBehaviour
{
    [Header("Configurações")]
    public Vector2 startOffset = new Vector2(-800f, 0f);
    public float duration = 0.8f;
    public float delay = 0f;

    private RectTransform rectTransform;
    private Vector2 targetPosition;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        targetPosition = rectTransform.anchoredPosition;

        // Define a posição inicial fora da posição original
        rectTransform.anchoredPosition = targetPosition + startOffset;
    }

    void Start()
    {
        StartCoroutine(AnimateIn());
    }

    IEnumerator AnimateIn()
    {
        yield return new WaitForSecondsRealtime(delay);

        float elapsed = 0f;

        Vector2 startPosition = rectTransform.anchoredPosition;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Suavização da animação
            float smoothT = t * t * (3f - 2f * t);

            rectTransform.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                smoothT
            );

            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition;
    }
}
