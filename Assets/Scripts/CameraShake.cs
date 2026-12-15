using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    public void Shake(float duration, float strength)
    {
        if(shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = originalPosition;
        }

        originalPosition = transform.localPosition;

        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, strength));
    }

    private IEnumerator ShakeRoutine(float duration, float strength)
    {
        float elapsed = 0f;

        while(elapsed < duration)
        {
            Vector2 offset = Random.insideUnitCircle * strength;

            transform.localPosition = originalPosition + new Vector3(offset.x, offset.y, 0f);

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }    

        transform.localPosition = originalPosition;

        shakeCoroutine = null;
    }

    private void OnDisable()
    {
        if(shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = originalPosition;
            shakeCoroutine = null;
        }
    }
}
