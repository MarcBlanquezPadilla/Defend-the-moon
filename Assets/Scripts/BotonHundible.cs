using UnityEngine;

public class BotonHundible : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float profundidad = 0.01f;
    [SerializeField] float velocidad = 20f;

    [Header("Identificador de Torreta (0, 1, 2 o 3)")]
    [SerializeField] private int turretIndex = 0;

    [Header("Àudio (Opcional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pressSound;

    Vector3 posInicial;
    Vector3 objetivo;

    void Start()
    {
        if (visual == null) visual = transform;
        posInicial = visual.localPosition;
        objetivo = posInicial;
    }

    void Update()
    {
        visual.localPosition = Vector3.Lerp(visual.localPosition, objetivo, Time.deltaTime * velocidad);
    }

    public void Pulsar()
    {
        objetivo = posInicial + Vector3.down * profundidad;

        if (audioSource != null && pressSound != null)
        {
            audioSource.PlayOneShot(pressSound);
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonPressed(transform.position);
        }

        if (WaveSpawner.Instance != null)
        {
            WaveSpawner.Instance.TryStartWaveFromTurret(turretIndex);
        }
    }

    public void Soltar()
    {
        objetivo = posInicial;
    }
}