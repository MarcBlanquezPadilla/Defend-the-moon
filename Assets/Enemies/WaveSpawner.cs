using System.Collections;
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
    public float timeBetweenWaves = 6f;     // Descans entre onades

    [Tooltip("Si és true, tria un dels 4 rectangles a l'atzar. Si és false, va en ordre (1, 2, 3, 4)")]
    public bool randomSpawnZone = true;

    private int currentWave = 0;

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

            // Esperem abans de llançar la següent onada
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private void SpawnEnemyInZone(BoxCollider zone)
    {
        Vector3 randomPoint = GetRandomPointInBox(zone);

        // Ampliem el radi de 5f a 20f perquè sempre trobi el NavMesh encara que el rectangle sigui gran o alt
        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 20f, NavMesh.AllAreas))
        {
            randomPoint = hit.position;
        }

        GameObject newEnemy = Instantiate(enemyPrefab, randomPoint, zone.transform.rotation);

        if (newEnemy.TryGetComponent<EnemyController>(out EnemyController controller))
        {
            controller.SetTarget(targetPoint);
        }
    }

    // Calcula una posició aleatòria dins de tot el rectangle ( fins i tot si el gires )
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