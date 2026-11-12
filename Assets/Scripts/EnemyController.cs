using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    public float destroyDelay = 4f;
    public float dmg = 5;

    private NavMeshAgent agent;
    private Animator anim;
    private Transform currentTarget;
    private bool isDead = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        // GetComponentInChildren troba l'Animator tant si està a l'arrel com en un fill
        anim = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        // Si ja tenim objectiu assignat des del Spawner, iniciem la ruta aquí
        if (currentTarget != null && !isDead && agent.isOnNavMesh)
        {
            agent.SetDestination(currentTarget.position);
        }
    }

    public void SetTarget(Transform target)
    {
        currentTarget = target;

        if (isDead || target == null) return;

        // Si el punt de spawn ha quedat uns centímetres fora del NavMesh, Warp l'enganxa al punt blau més proper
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

        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }
        agent.enabled = false;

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

        // 1. Si toca una bala de la torreta -> fa l'animació de mort i desapareix al cap d'uns segons
        if (other.CompareTag("Bullet"))
        {
            TakeHit();
        }
        // 2. Si arriba i toca la caseta -> es destrueix a l'instant sense animació
        else if (other.CompareTag("Base"))
        {
            BaseHealth.Instance.DoDmg(5);
            isDead = true;
            Destroy(gameObject); // Desapareix immediatament al mateix frame
        }
    }
}