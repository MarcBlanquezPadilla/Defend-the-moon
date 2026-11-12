using UnityEngine;

public class PhysicalStartButton : MonoBehaviour
{
    [Header("Referència UI")]
    [SerializeField] private TurretUIManager uiManager;

    [Header("Visuals del Botó")]
    [SerializeField] private Transform buttonCap;
    [SerializeField] private float pressDistance = 0.015f; // Baixa 1.5 cm
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pressSound;

    private bool isPressed = false;
    private Vector3 initialLocalPos;

    private void Start()
    {
        if (buttonCap != null)
        {
            initialLocalPos = buttonCap.localPosition;
        }
    }

    // Aquest mètode el cridarem quan el Poke del controlador premi el botó
    public void OnPokeSelect()
    {
        if (isPressed) return;
        isPressed = true;

        // Baixem la peça del botó visualment
        if (buttonCap != null)
        {
            buttonCap.localPosition = initialLocalPos - new Vector3(0, pressDistance, 0);
        }

        // So de clic (opcional)
        if (audioSource != null && pressSound != null)
        {
            audioSource.PlayOneShot(pressSound);
        }

        // Tanquem menú i arranquem el WaveSpawner
        if (uiManager != null)
        {
            uiManager.StartWave();
        }
    }

    // Per si vols reiniciar el botó entre rondes
    public void ResetButton()
    {
        isPressed = false;
        if (buttonCap != null)
        {
            buttonCap.localPosition = initialLocalPos;
        }
    }
}