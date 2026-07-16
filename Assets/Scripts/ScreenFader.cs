using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField, Min(0.01f)] private float fadeSpeed = 6f;

    private void Awake()
    {
        if (fadeImage != null)
            fadeImage.raycastTarget = false;

        SetAlpha(0f);
    }

    public IEnumerator FadeOut()
    {
        float alpha = fadeImage != null ? fadeImage.color.a : 0f;

        while (alpha < 1f)
        {
            alpha += Time.unscaledDeltaTime * fadeSpeed;
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(1f);
    }

    public IEnumerator FadeIn()
    {
        float alpha = fadeImage != null ? fadeImage.color.a : 1f;

        while (alpha > 0f)
        {
            alpha -= Time.unscaledDeltaTime * fadeSpeed;
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0f);
    }

    private void SetAlpha(float alpha)
    {
        if (fadeImage == null)
            return;

        Color color = fadeImage.color;
        color.a = Mathf.Clamp01(alpha);
        fadeImage.color = color;
    }
}
