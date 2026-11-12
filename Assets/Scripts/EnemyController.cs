using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    public float destroyDelay = 4f;
    public float dmg = 10f;

    private NavMeshAgent agent;
    private Animator anim;
    private Transform currentTarget;
    private bool isDead = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (currentTarget != null && !isDead && agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(currentTarget.position);
        }
    }

    public void SetTarget(Transform target)
    {
        currentTarget = target;

        if (isDead || target == null || agent == null) return;

        if (!agent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 15f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
        }

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
        }
    }

    public void TakeHit()
    {
        if (isDead) return;
        isDead = true;

        if (WaveSpawner.Instance != null)
        {
            WaveSpawner.Instance.OnEnemyDestroyed(gameObject);
        }

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }
        if (agent != null) agent.enabled = false;

        if (TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = false;
        }

        if (anim != null)
        {
            anim.enabled = false;
            foreach (var rb in GetComponentsInChildren<Rigidbody>()) rb.isKinematic = false;
        }

        Destroy(gameObject, destroyDelay);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Bullet"))
        {
            TakeHit();
        }
        else if (other.CompareTag("Base"))
        {
            if (BaseHealth.Instance != null)
            {
                BaseHealth.Instance.DoDmg(10);
            }

            isDead = true;

            if (WaveSpawner.Instance != null)
            {
                WaveSpawner.Instance.OnEnemyDestroyed(gameObject);
            }

            Destroy(gameObject);
        }
    }
}
