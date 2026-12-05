using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static class PhotoClueAnimation
{
    public static IEnumerator Show(RectTransform photoImage, CanvasGroup photoGroup,
        Button clueButton, Canvas photoCanvas, float displayTime, Action unlockClue)
    {
        yield return new WaitForSecondsRealtime(0.22f);

        photoImage.anchoredPosition = new Vector2(0f, 30f);
        photoImage.localScale = Vector3.one * 0.75f;
        photoGroup.alpha = 0f;
        photoImage.gameObject.SetActive(true);
        float timer = 0f;

        while (timer < 0.25f)
        {
            timer += Time.unscaledDeltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, timer / 0.25f);
            photoImage.localScale = Vector3.one * Mathf.Lerp(0.75f, 1f, progress);
            photoGroup.alpha = progress;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(displayTime);

        Vector3 start = photoImage.position;
        RectTransform buttonRect = clueButton.GetComponent<RectTransform>();
        Vector3 destination = buttonRect.TransformPoint(buttonRect.rect.center);
        timer = 0f;

        while (timer < 0.65f)
        {
            timer += Time.unscaledDeltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, timer / 0.65f);
            photoImage.position = Vector3.Lerp(start, destination, progress) +
                Vector3.up * Mathf.Sin(progress * Mathf.PI) * 80f * photoCanvas.scaleFactor;
            photoImage.localScale = Vector3.one * Mathf.Lerp(1f, 0.08f, progress);
            photoGroup.alpha = Mathf.Lerp(1f, 0.3f, progress);
            yield return null;
        }

        photoImage.gameObject.SetActive(false);
        unlockClue?.Invoke();
        Vector3 buttonScale = clueButton.transform.localScale;
        timer = 0f;

        while (timer < 0.3f)
        {
            timer += Time.unscaledDeltaTime;
            clueButton.transform.localScale = buttonScale *
                (1f + Mathf.Sin(Mathf.Clamp01(timer / 0.3f) * Mathf.PI) * 0.15f);
            yield return null;
        }

        clueButton.transform.localScale = buttonScale;
    }
}
