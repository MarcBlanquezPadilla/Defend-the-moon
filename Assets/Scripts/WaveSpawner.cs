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

    [Tooltip("Les 4 zones de spawn correlatives a les 4 torretes (Índex 0, 1, 2, 3)")]
    public BoxCollider[] spawnZones;

    [Header("UI Managers de les 4 Torretes")]
    [SerializeField] private TurretUIManager[] turretUIs;

    [Header("Configuració d'Onades")]
    public int initialEnemyCount = 5;
    public int extraEnemiesPerWave = 3;
    public float timeBetweenSpawns = 0.8f;

    private int currentWave = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool waveInProgress = false;
    private int nextRequiredTurret = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Tria la primera torreta a l'atzar en començar i avisa a les pantalles
        nextRequiredTurret = Random.Range(0, spawnZones.Length);
        UpdateAllUIsStatus($"GO TO TURRET {nextRequiredTurret + 1}");
    }

    public void TryStartWaveFromTurret(int turretIndex)
    {
        if (waveInProgress) return;

        // Només permet iniciar si el jugador prem el botó de la torreta indicada
        if (turretIndex != nextRequiredTurret)
        {
            return;
        }

        StartCoroutine(ExecuteWave(turretIndex));
    }

    private IEnumerator ExecuteWave(int turretIndex)
    {
        waveInProgress = true;
        currentWave++;

        // Amaga el text de totes les pantalles un cop comença l'onada
        UpdateAllUIsStatus("");

        int enemiesToSpawn = initialEnemyCount + ((currentWave - 1) * extraEnemiesPerWave);
        BoxCollider activeZone = spawnZones[turretIndex];

        if (Narrator.Instance != null)
        {
            Narrator.Instance.Say("wave_start");
        }

        // Fa sortir els enemics per la zona corresponent a aquesta torreta
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemyInZone(activeZone);
            UpdateEnemiesCountOnUIs();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        // Espera fins que s'hagin eliminat tots els enemics
        yield return new WaitUntil(() => AreAllEnemiesDestroyed());

        // Tria la següent torreta (forçant que sigui diferent de l'actual)
        int newTurret = nextRequiredTurret;
        while (newTurret == nextRequiredTurret && spawnZones.Length > 1)
        {
            newTurret = Random.Range(0, spawnZones.Length);
        }
        nextRequiredTurret = newTurret;

        waveInProgress = false;

        // Torna a mostrar el text indicant la nova torreta
        UpdateAllUIsStatus($"GO TO TURRET {nextRequiredTurret + 1}");
    }

    private bool AreAllEnemiesDestroyed()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        UpdateEnemiesCountOnUIs();
        return activeEnemies.Count == 0;
    }

    private void SpawnEnemyInZone(BoxCollider box)
    {
        Vector3 randomPoint = GetRandomPointInBox(box);

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 20f, NavMesh.AllAreas))
        {
            randomPoint = hit.position;
        }

        GameObject newEnemy = Instantiate(enemyPrefab, randomPoint, box.transform.rotation);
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
        UpdateEnemiesCountOnUIs();
    }

    private void UpdateEnemiesCountOnUIs()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        int count = activeEnemies.Count;

        if (turretUIs == null) return;
        foreach (var ui in turretUIs)
        {
            if (ui != null) ui.SetEnemyCount(count);
        }
    }

    private void UpdateAllUIsStatus(string message)
    {
        if (turretUIs == null) return;
        foreach (var ui in turretUIs)
        {
            if (ui != null) ui.SetStatusText(message);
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