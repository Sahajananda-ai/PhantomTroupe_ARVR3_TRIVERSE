using UnityEngine;
using System.Collections;

/// <summary>
/// Controls the patient's reactions: mouth reveal, pain flinch, etc.
/// Since the Meshy_AI mouth is a single mesh (no separate jaw),
/// we simulate "opening" by revealing/scaling the mouth model.
/// </summary>
public class PatientController : MonoBehaviour
{
    [Header("Mouth Model")]
    [Tooltip("Drag the Meshy_AI mouth GameObject here")]
    public GameObject mouthModel;

    [Header("Mouth Animation Settings")]
    public float mouthRevealDuration = 1.5f;

    private Animator animator;
    private bool mouthIsOpen = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Hide mouth at the start — patient's mouth is "closed"
        if (mouthModel != null)
        {
            mouthModel.SetActive(false);
        }
    }

    /// <summary>
    /// Called by ProcedureManager during the Greeting phase.
    /// Smoothly reveals the mouth model to simulate the patient opening their mouth.
    /// </summary>
    public void OpenMouth()
    {
        if (mouthIsOpen) return;
        mouthIsOpen = true;

        if (mouthModel != null)
        {
            StartCoroutine(RevealMouth());
        }
        else
        {
            // Fallback to animator if available
            if (animator != null)
                animator.SetTrigger("OpenMouth");
            else
                Debug.LogWarning("[DENTAVERSE] No mouth model assigned to PatientController!");
        }
    }

    private IEnumerator RevealMouth()
    {
        // Enable the mouth model
        mouthModel.SetActive(true);

        // Start from tiny scale and grow to full size (smooth reveal)
        Vector3 targetScale = mouthModel.transform.localScale;
        mouthModel.transform.localScale = Vector3.zero;

        float elapsed = 0f;
        while (elapsed < mouthRevealDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / mouthRevealDuration;
            // Use smooth ease-out curve
            t = 1f - Mathf.Pow(1f - t, 3f);
            mouthModel.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t);
            yield return null;
        }

        mouthModel.transform.localScale = targetScale;
        Debug.Log("[DENTAVERSE] ✅ Patient mouth opened!");
    }

    /// <summary>
    /// Called when the wrong tool is used on the wrong zone.
    /// Makes the patient flinch and plays a pain sound.
    /// </summary>
    public void ReactToPain()
    {
        // Try animator flinch
        if (animator != null)
            animator.SetTrigger("Flinch");

        // Play pain audio
        AudioManager.Instance.PlayPainSound();

        // Quick shake effect on the patient body
        StartCoroutine(PainShake());
    }

    private IEnumerator PainShake()
    {
        Vector3 originalPos = transform.localPosition;
        float shakeDuration = 0.3f;
        float shakeAmount = 0.02f;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float offsetX = Random.Range(-shakeAmount, shakeAmount);
            float offsetY = Random.Range(-shakeAmount, shakeAmount);
            transform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0);
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}
