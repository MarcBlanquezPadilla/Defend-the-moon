using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner Instance { get; private set; }

    [Header("Referencies")]
    public GameObject enemyPrefab;
    [Tooltip("Els punts objectiu on van els enemics")]
    public Transform[] targetPoints;

    [Tooltip("Les 4 zones de spawn correlatives a les 4 torretes (Index 0, 1, 2, 3)")]
    public BoxCollider[] spawnZones;

    [Header("UI Managers de les 4 Torretes")]
    [SerializeField] private TurretUIManager[] turretUIs;

    [Header("Configuracio d'Onades")]
    public int initialEnemyCount = 4;
    public int extraEnemiesPerWave = 2;
    public float timeBetweenSpawns = 0.8f;
    public float startDelay = 1f;

    private int currentWave = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool waveInProgress = false;
    private int nextRequiredTurret = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        _ = BaseHealth.Instance;

        if (turretUIs == null || turretUIs.Length == 0)
        {
            turretUIs = FindObjectsOfType<TurretUIManager>();
        }
    }

    private void Start()
    {
        nextRequiredTurret = (spawnZones != null && spawnZones.Length > 0) ? Random.Range(0, spawnZones.Length) : 0;
        UpdateAllUIsStatus(nextRequiredTurret + 1);
        if (!AudioManager.Instance.IsPlaying("music")) AudioManager.Instance.Play("music");
        Narrator.Instance.Say("startText");
    }


    public void StartSpawner()
    {
        TryStartWaveFromTurret(nextRequiredTurret);
    }

    public void TryStartWaveFromTurret(int turretIndex)
    {
        if (waveInProgress) return;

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
        

        yield return new WaitForSeconds(startDelay);

        UpdateAllUIsStatus(0);

        if (AudioManager.Instance != null) AudioManager.Instance.Play("alarm");

        yield return new WaitUntil(() => !AudioManager.Instance.IsPlaying("alarm"));

        Narrator.Instance.Say("startRound");

        int enemiesToSpawn = initialEnemyCount + ((currentWave - 1) * extraEnemiesPerWave);
        BoxCollider activeZone = (spawnZones != null && turretIndex < spawnZones.Length) ? spawnZones[turretIndex] : null;

        if (Narrator.Instance != null)
        {
            Narrator.Instance.Say("wave_start");
        }

        if (activeZone != null && enemyPrefab != null)
        {
            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemyInZone(activeZone);
                UpdateEnemiesCountOnUIs();
                yield return new WaitForSeconds(timeBetweenSpawns);
            }
        }

        yield return new WaitUntil(() => AreAllEnemiesDestroyed());

        Narrator.Instance.Say("endRound");

        int newTurret = nextRequiredTurret;
        while (newTurret == nextRequiredTurret && spawnZones != null && spawnZones.Length > 1)
        {
            newTurret = Random.Range(0, spawnZones.Length);
        }
        nextRequiredTurret = newTurret;

        waveInProgress = false;
        UpdateAllUIsStatus(nextRequiredTurret + 1);
    }

    private bool AreAllEnemiesDestroyed()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        UpdateEnemiesCountOnUIs();
        return activeEnemies.Count == 0;
    }

    private void SpawnEnemyInZone(BoxCollider box)
    {
        if (box == null || enemyPrefab == null) return;

        Vector3 randomPoint = GetRandomPointInBox(box);

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 20f, NavMesh.AllAreas))
        {
            randomPoint = hit.position;
        }

        GameObject newEnemy = Instantiate(enemyPrefab, randomPoint, box.transform.rotation);
        activeEnemies.Add(newEnemy);

        if (newEnemy.TryGetComponent<EnemyController>(out EnemyController controller))
        {
            controller.SetTarget(GetNearestTarget(randomPoint));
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

    private void UpdateAllUIsStatus(int screenNum)
    {
        if (turretUIs == null) return;
        foreach (var ui in turretUIs)
        {
            if (ui != null)
            {
                string msg = (screenNum != 0) ? $"GO TO TURRET {screenNum}" : "";
                ui.SetStatusText(msg);
                ui.SetNextScreen(screenNum);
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

    private Transform GetNearestTarget(Vector3 from)
    {
        if (targetPoints == null || targetPoints.Length == 0) return transform;

        Transform best = null;
        float bestDistance = float.MaxValue;

        foreach (Transform t in targetPoints)
        {
            if (t == null) continue;

            float d = (t.position - from).sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                best = t;
            }
        }
        return best != null ? best : transform;
    }
}
