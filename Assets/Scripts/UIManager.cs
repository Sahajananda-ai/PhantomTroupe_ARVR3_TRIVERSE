using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Enhanced UIManager with premium medical-style text effects.
/// Handles instructions, score display, warnings, step progress, and completion.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI Text Elements")]
    public TextMeshProUGUI instructionsText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI warningText;
    public TextMeshProUGUI finalScoreText;

    [Header("Panels")]
    public GameObject completionPanel;

    [Header("Step Display")]
    public TextMeshProUGUI stepIndicatorText; // Optional: shows "Step 2/6"

    private Coroutine typingCoroutine;
    private Coroutine warningCoroutine;

    private void Start()
    {
        if (completionPanel != null) completionPanel.SetActive(false);
        if (warningText != null) warningText.gameObject.SetActive(false);
        if (stepIndicatorText != null) stepIndicatorText.text = "";

        // Style the text elements at runtime
        StyleText(instructionsText, new Color(0.85f, 0.95f, 1f), 32);
        StyleText(scoreText, new Color(0.4f, 1f, 0.6f), 28);
        StyleText(warningText, new Color(1f, 0.3f, 0.3f), 30);
    }

    /// <summary>
    /// Shows an instruction with a smooth typewriter animation.
    /// </summary>
    public void ShowInstruction(string text)
    {
        if (instructionsText == null) return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypewriterEffect(instructionsText, text, 0.03f));
    }

    /// <summary>
    /// Shows an instruction with step counter (e.g., "Step 3/6").
    /// </summary>
    public void ShowInstructionWithStep(string text, int currentStep, int totalSteps)
    {
        ShowInstruction(text);

        if (stepIndicatorText != null)
        {
            stepIndicatorText.text = $"Step {currentStep} / {totalSteps}";
        }
    }

    /// <summary>
    /// Updates the score display with a pulse animation.
    /// </summary>
    public void UpdateScoreText(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
            StartCoroutine(PulseText(scoreText, 1.3f, 0.2f));
        }
    }

    /// <summary>
    /// Shows a warning that auto-hides after 3 seconds with fade effect.
    /// </summary>
    public void ShowWarning(string warningMessage)
    {
        if (warningText == null) return;

        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(ShowWarningRoutine(warningMessage));
    }

    private IEnumerator ShowWarningRoutine(string message)
    {
        warningText.text = "⚠ " + message;
        warningText.gameObject.SetActive(true);

        // Flash red
        warningText.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        warningText.color = new Color(1f, 0.3f, 0.3f);

        // Wait then fade out
        yield return new WaitForSeconds(2.5f);

        // Fade
        float fade = 1f;
        Color c = warningText.color;
        while (fade > 0f)
        {
            fade -= Time.deltaTime * 2f;
            warningText.color = new Color(c.r, c.g, c.b, fade);
            yield return null;
        }

        warningText.gameObject.SetActive(false);
        warningText.color = new Color(1f, 0.3f, 0.3f, 1f); // Reset alpha
    }

    /// <summary>
    /// Shows the completion panel with final score.
    /// </summary>
    public void ShowCompletionScreen(int finalScore)
    {
        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + finalScore;
        }
    }

    // --- Visual Effects ---

    private IEnumerator TypewriterEffect(TextMeshProUGUI textElement, string fullText, float delay)
    {
        textElement.text = "";
        foreach (char c in fullText)
        {
            textElement.text += c;
            yield return new WaitForSeconds(delay);
        }
    }

    private IEnumerator PulseText(TextMeshProUGUI textElement, float maxScale, float duration)
    {
        Vector3 originalScale = textElement.transform.localScale;
        Vector3 bigScale = originalScale * maxScale;

        // Scale up
        float elapsed = 0f;
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            textElement.transform.localScale = Vector3.Lerp(originalScale, bigScale, elapsed / (duration / 2f));
            yield return null;
        }

        // Scale back down
        elapsed = 0f;
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            textElement.transform.localScale = Vector3.Lerp(bigScale, originalScale, elapsed / (duration / 2f));
            yield return null;
        }

        textElement.transform.localScale = originalScale;
    }

    private void StyleText(TextMeshProUGUI text, Color color, int fontSize)
    {
        if (text == null) return;
        text.color = color;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
    }
}
