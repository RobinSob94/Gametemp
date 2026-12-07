
using System.Collections;
using UnityEngine;

public class SceneFadeIn : MonoBehaviour
{
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private float fadeDuration = 1f;

    private IEnumerator Start()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            blackScreen.alpha = Mathf.Lerp(
                1f,
                0f,
                elapsed / fadeDuration
            );

            yield return null;
        }

        blackScreen.alpha = 0f;
        blackScreen.gameObject.SetActive(false);
    }
}
