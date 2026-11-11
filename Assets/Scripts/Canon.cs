using UnityEngine;
using static PoolManager;

public class Canon : MonoBehaviour
{
    [Header("SHOOT")]
    [SerializeField] float range = 200f;
    [SerializeField] float damage = 10f;
    [SerializeField] float spreadDegrees = 0.5f;
    [SerializeField] LayerMask hitMask = ~0;


    [Header("REFERENCES")]
    [SerializeField] GameObject shootParticlesPrefab;
    [SerializeField] GameObject tracerPrefab;
    [SerializeField] GameObject impactParticlesPrefab;


    private void Awake()
    {
    }

    public void Shoot()
    {
        Vector3 origin = transform.position;

        Quaternion spread = Quaternion.Euler(
            Random.Range(-spreadDegrees, spreadDegrees),
            Random.Range(-spreadDegrees, spreadDegrees), 0f);
        Vector3 dir = transform.rotation * spread * Vector3.forward;

        Vector3 end = origin + dir * range;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, range, hitMask,
                            QueryTriggerInteraction.Ignore))
        {
            PoolManager.Instance.Spawn(
            impactParticlesPrefab,
            hit.point + hit.normal * 0.02f,
            Quaternion.LookRotation(hit.normal));
        }

        if (shootParticlesPrefab != null)
        {
            GameObject shootParticle = PoolManager.Instance.Spawn(shootParticlesPrefab, transform.position, transform.rotation);
            
            if (shootParticle)
            {
                shootParticle.transform.SetParent(transform, true);
            }
        }
        
        if (tracerPrefab != null)
        {
            GameObject tracer = PoolManager.Instance.Spawn(tracerPrefab, transform.position, transform.rotation);
            if (tracer.TryGetComponent<Tracer>(out Tracer t))
            {
                t.Fire(origin, end);
            }
            else PoolManager.Instance.Despawn(tracer);
        }
    }
}
