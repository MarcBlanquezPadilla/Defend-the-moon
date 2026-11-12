using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    [System.Serializable]
    public class PoolConfig
    {
        public GameObject prefab;
        public int prewarm = 20;
    }

    [SerializeField] List<PoolConfig> prewarmPools = new();

    readonly Dictionary<GameObject, Queue<GameObject>> pools = new();
    readonly Dictionary<GameObject, GameObject> instanceToPrefab = new();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        foreach (var cfg in prewarmPools)
            Prewarm(cfg.prefab, cfg.prewarm);
    }

    void Prewarm(GameObject prefab, int count)
    {
        var queue = GetQueue(prefab);
        for (int i = 0; i < count; i++)
            queue.Enqueue(Create(prefab));
    }

    Queue<GameObject> GetQueue(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
        }
        return queue;
    }

    GameObject Create(GameObject prefab)
    {
        var go = Instantiate(prefab, transform);
        go.SetActive(false);
        instanceToPrefab[go] = prefab;
        return go;
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        var queue = GetQueue(prefab);

        GameObject go = null;
        while (queue.Count > 0 && go == null)
            go = queue.Dequeue();

        if (go == null) go = Create(prefab);

        go.transform.SetPositionAndRotation(position, rotation);
        go.SetActive(true);

        foreach (var p in go.GetComponents<IPoolable>())
            p.OnSpawn();

        return go;
    }

    public void Despawn(GameObject go)
    {
        if (go == null) return;

        if (!instanceToPrefab.TryGetValue(go, out var prefab))
        {
            Destroy(go);
            return;
        }

        foreach (var p in go.GetComponents<IPoolable>())
            p.OnDespawn();

        go.SetActive(false);
        go.transform.SetParent(transform);
        GetQueue(prefab).Enqueue(go);
    }

    public void Despawn(GameObject go, float delay)
    {
        StartCoroutine(DespawnDelayed(go, delay));
    }

    System.Collections.IEnumerator DespawnDelayed(GameObject go, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (go != null && go.activeSelf) Despawn(go);
    }
}

public interface IPoolable
{
    void OnSpawn();
    void OnDespawn();
}
