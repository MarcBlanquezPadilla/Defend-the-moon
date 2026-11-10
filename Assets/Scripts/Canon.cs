using UnityEngine;

public class Canon : MonoBehaviour
{
    ParticleSystem particleSystem;

    private void Awake()
    {
        particleSystem = GetComponentInChildren<ParticleSystem>();
    }

    public void Shoot()
    {
        particleSystem.Play();
    }
}
