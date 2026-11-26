using System.Collections;
using UnityEngine;

public class BossAppearance : MonoBehaviour
{
    public float appearanceDuration = 0.6f;

    private void Start()
    {
        StartCoroutine(Appear());
    }

    private IEnumerator Appear()
    {
        Vector3 targetScale = transform.localScale;

        transform.localScale = Vector3.zero;

        float timer = 0f;

        while (timer < appearanceDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / appearanceDuration;

            transform.localScale = Vector3.Lerp(
                Vector3.zero,
                targetScale,
                progress
            );

            yield return null;
        }

        transform.localScale = targetScale;
    }
}