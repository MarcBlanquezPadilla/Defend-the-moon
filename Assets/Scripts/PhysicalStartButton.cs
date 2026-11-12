using UnityEngine;

public class PhysicalStartButton : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pressSound;

    private bool isPressed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isPressed) return;

        if (other.CompareTag("Player") || other.CompareTag("GameController") ||
            other.name.Contains("Hand") || other.name.Contains("Poke") || other.name.Contains("Controller"))
        {
            Press();
        }
    }

    // Per connectar directament a l'esdeveniment When Select () de Meta XR
    public void OnPokeSelect()
    {
        Press();
    }

    public void Press()
    {
        if (isPressed) return;
        isPressed = true;

        if (audioSource != null && pressSound != null)
        {
            audioSource.PlayOneShot(pressSound);
        }

        if (WaveSpawner.Instance != null)
        {
            WaveSpawner.Instance.StartSpawner();
        }
    }

    public void ResetButton()
    {
        isPressed = false;
    }
}