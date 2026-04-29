using UnityEngine;
using System.Collections;

/// <summary>
/// Handles the intro sequence: a brief cinematic moment before the procedure begins.
/// Fades in, shows a welcome message, then transitions to the Intro/Greeting flow.
/// </summary>
public class IntroSequence : MonoBehaviour
{
    [Header("Fade")]
    public CanvasGroup fadePanel;       // Full-screen black panel for fade-in
    public float fadeDuration = 2f;

    [Header("References")]
    public UIManager uiManager;

    private void Start()
    {
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        // Start with black screen
        if (fadePanel != null)
        {
            fadePanel.alpha = 1f;
            fadePanel.blocksRaycasts = true;
        }

        yield return new WaitForSeconds(1f);

        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            if (fadePanel != null)
                fadePanel.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }

        if (fadePanel != null)
        {
            fadePanel.alpha = 0f;
            fadePanel.blocksRaycasts = false;
        }

        // Show welcome instruction
        if (uiManager != null)
            uiManager.ShowInstruction("Welcome, Doctor. Walk towards the patient to begin.");

        yield return new WaitForSeconds(1f);

        // The GreetingTrigger will handle the next transition when the player walks close
    }
}
