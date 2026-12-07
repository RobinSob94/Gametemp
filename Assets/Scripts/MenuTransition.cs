/*using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuTransition : MonoBehaviour
{
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private GameObject introImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float introDuration = 3f;

    public void Play()
    {
        Debug.Log("BOUTON PLAY CLIQUÉ !");
        Debug.Log("BlackScreen : " + blackScreen);

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // Fondu vers le noir
        yield return StartCoroutine(Fade(0f, 1f));

        // Afficher l'image
        introImage.SetActive(true);

        // Faire apparaître l'image
        yield return StartCoroutine(Fade(1f, 0f));

        // Laisser l'image visible quelques secondes
        yield return new WaitForSeconds(introDuration);

        // Fondu vers le noir avant le niveau
        yield return StartCoroutine(Fade(0f, 1f));

        // Charger le niveau du poisson
        SceneManager.LoadScene("Level1");
    }

    private IEnumerator Fade(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            blackScreen.alpha = Mathf.Lerp(
                start,
                end,
                elapsed / fadeDuration
            );

            Debug.Log("Alpha BlackScreen : " + blackScreen.alpha);

            yield return null;
        }

        blackScreen.alpha = end;
    }
}
*/

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuTransition : MonoBehaviour
{
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private GameObject introImage;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float introDuration = 3f;

    public void Play()
    {
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {

         //Debug.Log("1 - Début de la transition");

    blackScreen.blocksRaycasts = true;
    blackScreen.interactable = true;

    yield return StartCoroutine(Fade(0f, 1f));

    //Debug.Log("2 - Écran noir atteint");

    // Afficher le fond noir et l'image
    introImage.transform.parent.Find("IntroBackground").gameObject.SetActive(true);

    introImage.SetActive(true);

    UnityEngine.UI.Image img =
    introImage.GetComponent<UnityEngine.UI.Image>();

    img.enabled = true;
    //Debug.Log("3 - IntroImage activée : " + introImage.activeSelf);

    blackScreen.blocksRaycasts = false;
    blackScreen.interactable = false;

    yield return StartCoroutine(Fade(1f, 0f));

    //Debug.Log("4 - Fondu terminé");

    yield return new WaitForSeconds(introDuration);

    blackScreen.blocksRaycasts = true;
    blackScreen.interactable = true;

    yield return StartCoroutine(Fade(0f, 1f));

    SceneManager.LoadScene("Level 1");
    }

    private IEnumerator Fade(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            blackScreen.alpha = Mathf.Lerp(
                start,
                end,
                elapsed / fadeDuration
            );

            yield return null;
        }

        blackScreen.alpha = end;
    }
}
