using UnityEngine;

public class Canon : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] Transform muzzle;
    [SerializeField] float range = 200f;
    [SerializeField] float damage = 10f;
    [SerializeField] float spreadDegrees = 0.5f;
    [SerializeField] LayerMask hitMask = ~0;

    [Header("Efectos")]
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] AudioSource shotAudio;

    ParticleSystem particleSystem;

    private void Awake()
    {
        particleSystem = GetComponentInChildren<ParticleSystem>();
    }

    public void Shoot()
    {
        //Vector3 origin = muzzle.position;

        //Quaternion spread = Quaternion.Euler(
        //    Random.Range(-spreadDegrees, spreadDegrees),
        //    Random.Range(-spreadDegrees, spreadDegrees), 0f);
        //Vector3 dir = muzzle.rotation * spread * Vector3.forward;

        //Vector3 end = origin + dir * range;

        //if (Physics.Raycast(origin, dir, out RaycastHit hit, range, hitMask,
        //                    QueryTriggerInteraction.Ignore))
        //{

        //}

        particleSystem.Play();
    }
}
