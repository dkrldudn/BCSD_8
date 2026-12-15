using System.Collections;
using UnityEngine;

public class Hitstop : MonoBehaviour
{
    private Coroutine hitstopCoroutine;
    private float previousTimeScale = 1f;

    public void PlayHitstop(float duration)
    {
        if(hitstopCoroutine != null || Time.timeScale == 0f || duration <= 0f)
            return;

            hitstopCoroutine = StartCoroutine(HitstopRoutine(duration));
    }

    private IEnumerator HitstopRoutine(float duration)
    {
        previousTimeScale = Time.timeScale;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousTimeScale;

        hitstopCoroutine = null;
    }

    private void Osable()
    {
        if(hitstopCoroutine != null)
        {
            StopCoroutine(hitstopCoroutine);

            Time.timeScale = previousTimeScale;

            hitstopCoroutine = null;
        }        
    }
}
