using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class PooledParticle : MonoBehaviour, IPoolable
{
    ParticleSystem ps;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        var main = ps.main;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void OnSpawn()
    {
        ps.Clear(true);
        ps.Play(true);
    }

    void OnParticleSystemStopped()
    {
        if (gameObject.activeSelf)
            PoolManager.Instance.Despawn(gameObject);
    }

    public void OnDespawn() { }
}
