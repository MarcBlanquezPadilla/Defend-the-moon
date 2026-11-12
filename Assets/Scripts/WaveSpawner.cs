using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner Instance { get; private set; }

    [Header("Referències")]
    public GameObject enemyPrefab;
    public Transform targetPoint;
    [Tooltip("Arrossega aquí els 4 objectes amb BoxCollider")]
    public BoxCollider[] spawnZones;

    [Header("UI Managers de les Torretes")]
    [SerializeField] private TurretUIManager[] turretUIs;

    [Header("Configuració d'Onades")]
    public int initialEnemyCount = 5;
    public int extraEnemiesPerWave = 3;
    public float timeBetweenSpawns = 0.8f;
    public float timeBetweenWaves = 8f;

    [Tooltip("Si és true, tria un dels 4 rectangles a l'atzar. Si és false, va en ordre (1, 2, 3, 4)")]
    public bool randomSpawnZone = true;

    private int currentWave = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool isSpawnerStarted = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartSpawner()
    {
        if (isSpawnerStarted) return;
        isSpawnerStarted = true;
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (true)
        {
            currentWave++;
            int enemiesToSpawn = initialEnemyCount + ((currentWave - 1) * extraEnemiesPerWave);

            if (Narrator.Instance != null)
            {
                Narrator.Instance.Say("wave_start");
            }

            int zoneIndex = randomSpawnZone
                ? Random.Range(0, spawnZones.Length)
                : (currentWave - 1) % spawnZones.Length;

            BoxCollider activeZone = spawnZones[zoneIndex];
            Debug.Log($"Iniciant Onada {currentWave}: {enemiesToSpawn} robots a {activeZone.name}");

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemyInZone(activeZone);
                UpdateAllUIs();
                yield return new WaitForSeconds(timeBetweenSpawns);
            }

            yield return new WaitUntil(() => AreAllEnemiesDestroyed());

            Debug.Log($"Onada {currentWave} superada! Propera onada en {timeBetweenWaves} segons...");

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private bool AreAllEnemiesDestroyed()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        UpdateAllUIs();
        return activeEnemies.Count == 0;
    }

    private void SpawnEnemyInZone(BoxCollider zone)
    {
        Vector3 randomPoint = GetRandomPointInBox(zone);

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 20f, NavMesh.AllAreas))
        {
            randomPoint = hit.position;
        }

        GameObject newEnemy = Instantiate(enemyPrefab, randomPoint, zone.transform.rotation);
        activeEnemies.Add(newEnemy);

        if (newEnemy.TryGetComponent<EnemyController>(out EnemyController controller))
        {
            controller.SetTarget(targetPoint);
        }
    }

    public void OnEnemyDestroyed(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
        }
        UpdateAllUIs();
    }

    private void UpdateAllUIs()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        int count = activeEnemies.Count;

        if (turretUIs == null) return;
        foreach (var ui in turretUIs)
        {
            if (ui != null)
            {
                ui.SetEnemyCount(count);
            }
        }
    }

    private Vector3 GetRandomPointInBox(BoxCollider box)
    {
        Vector3 extents = box.size * 0.5f;
        Vector3 localPoint = new Vector3(
            Random.Range(-extents.x, extents.x),
            0f,
            Random.Range(-extents.z, extents.z)
        );
        return box.transform.TransformPoint(box.center + localPoint);
    }
}