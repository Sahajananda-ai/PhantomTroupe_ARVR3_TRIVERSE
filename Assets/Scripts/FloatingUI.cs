using UnityEngine;

/// <summary>
/// Attach this to the InstructionsCanvas to make it gently float 
/// up and down in VR for a premium holographic effect.
/// </summary>
public class FloatingUI : MonoBehaviour
{
    [Header("Float Settings")]
    public float floatAmplitude = 0.03f;  // How far up/down it moves
    public float floatSpeed = 1.5f;       // How fast it bobs

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = startPosition + new Vector3(0, yOffset, 0);
    }
}
