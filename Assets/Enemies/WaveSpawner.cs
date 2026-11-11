using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WaveSpawner : MonoBehaviour
{
    [Header("Referències")]
    public GameObject enemyPrefab;
    public Transform targetPoint;
    [Tooltip("Arrossega aquí els 4 objectes amb BoxCollider")]
    public BoxCollider[] spawnZones;

    [Header("Configuració d'Onades")]
    public int initialEnemyCount = 5;       // Robots a la 1a onada
    public int extraEnemiesPerWave = 3;     // Quants robots més surten a cada nova onada
    public float timeBetweenSpawns = 0.8f;  // Temps entre cada robot de la mateixa onada
    public float timeBetweenWaves = 8f;     // Descans un cop eliminats tots els robots

    [Tooltip("Si és true, tria un dels 4 rectangles a l'atzar. Si és false, va en ordre (1, 2, 3, 4)")]
    public bool randomSpawnZone = true;

    private int currentWave = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (true)
        {
            currentWave++;
            int enemiesToSpawn = initialEnemyCount + ((currentWave - 1) * extraEnemiesPerWave);

            // Escollim per quin dels 4 punts sortirà tota aquesta onada
            int zoneIndex = randomSpawnZone
                ? Random.Range(0, spawnZones.Length)
                : (currentWave - 1) % spawnZones.Length;

            BoxCollider activeZone = spawnZones[zoneIndex];
            Debug.Log($"Iniciant Onada {currentWave}: {enemiesToSpawn} robots a {activeZone.name}");

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemyInZone(activeZone);
                yield return new WaitForSeconds(timeBetweenSpawns);
            }

            // Esperem aquí fins que la llista d'enemics actius quedi completament buida (0 robots a l'escena)
            yield return new WaitUntil(() => AreAllEnemiesDestroyed());

            Debug.Log($"Onada {currentWave} superada! Propera onada en {timeBetweenWaves} segons...");

            // Un cop no queda cap robot, esperem el temps de descans abans de la següent onada
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private bool AreAllEnemiesDestroyed()
    {
        // Elimina de la llista tots els robots que ja han fet Destroy(gameObject)
        activeEnemies.RemoveAll(enemy => enemy == null);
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

        // Afegim el robot acabat de crear a la llista de control
        activeEnemies.Add(newEnemy);

        if (newEnemy.TryGetComponent<EnemyController>(out EnemyController controller))
        {
            controller.SetTarget(targetPoint);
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