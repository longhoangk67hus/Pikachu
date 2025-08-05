using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
public static class Utilities
{
    public static IEnumerator DelayThenDo(float delaySeconds, Action action)
    {
        yield return new WaitForSeconds(delaySeconds);
        action?.Invoke();
    }
    public static IEnumerator ScaleClickEffect(Transform target, float scaleFactor = 0.9f, float duration = 0.1f)
    {
        Vector3 originalScale = target.localScale;
        Vector3 downScale = originalScale * scaleFactor;

        // Scale down
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            target.localScale = Vector3.Lerp(originalScale, downScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        target.localScale = downScale;

        // Scale back
        elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            target.localScale = Vector3.Lerp(downScale, originalScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        target.localScale = originalScale;
    }
    public static IEnumerator MoveFastToSlow(Transform tf, Vector3 start, Vector3 end, float time)
    {
        float elapsed = 0f;

        while (elapsed < time)
        {
            float t = elapsed / time;

            // Ease out: fast to slow using SmoothStep or custom curve
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            tf.position = Vector3.Lerp(start, end, easedT);
            elapsed += Time.deltaTime;
            yield return null;
        }

        tf.position = end;
    }
    public static IEnumerator FadeOutAndDestroy(GameObject target, float duration)
    {
        SpriteRenderer sr = target.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            UnityEngine.Object.Destroy(target); // No sprite, just destroy
            yield break;
        }

        Color originalColor = sr.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, Mathf.Lerp(1f, 0f, t));
            elapsed += Time.deltaTime;
            yield return null;
        }

        sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        UnityEngine.Object.Destroy(target);
    }

}