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
    [SerializeField] public int totalWavesToWin = 3;

    private int currentWave = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool waveInProgress = false;
    private int nextRequiredTurret = 0;
    private bool isGameOver = false;
    private bool isVictory = false;

    public bool IsGameOver => isGameOver;
    public bool IsVictory => isVictory;
    public int CurrentWave => currentWave;
    public int TotalWaves => totalWavesToWin;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Assegurar BaseHealth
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
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Alpha1)) TeleportToTurret(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TeleportToTurret(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TeleportToTurret(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) TeleportToTurret(3);
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return))
        {
            TryStartWaveFromTurret(nextRequiredTurret);
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            SpawnTestRobotInFrontOfPlayer();
        }
#endif
    }

    public void StartSpawner()
    {
        TryStartWaveFromTurret(nextRequiredTurret);
    }

    public void TryStartWaveFromTurret(int turretIndex)
    {
        if (isGameOver)
        {
            RestartGame();
            return;
        }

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

        // Important: quan comenca l'onada netegem el text de statusText (screenNum = 0) perque NO tapi la visio del jugador
        UpdateAllUIsStatus(0);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayStartingWave();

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
                if (isGameOver) yield break;
                SpawnEnemyInZone(activeZone);
                UpdateEnemiesCountOnUIs();
                yield return new WaitForSeconds(timeBetweenSpawns);
            }
        }

        yield return new WaitUntil(() => AreAllEnemiesDestroyed() || isGameOver);

        if (isGameOver) yield break;

        // Comprovar si s'han guanyat totes les onades
        if (currentWave >= totalWavesToWin)
        {
            TriggerVictory();
            yield break;
        }

        int newTurret = nextRequiredTurret;
        while (newTurret == nextRequiredTurret && spawnZones != null && spawnZones.Length > 1)
        {
            newTurret = Random.Range(0, spawnZones.Length);
        }
        nextRequiredTurret = newTurret;

        waveInProgress = false;
        UpdateAllUIsStatus(nextRequiredTurret + 1);
    }

    public void TriggerVictory()
    {
        isGameOver = true;
        isVictory = true;
        waveInProgress = false;

        StopAllCoroutines();
        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();

        if (turretUIs != null)
        {
            foreach (var ui in turretUIs)
            {
                if (ui != null) ui.ShowVictory();
            }
        }

        if (Narrator.Instance != null)
        {
            Narrator.Instance.Say("victory");
        }
    }

    public void TriggerDefeat()
    {
        if (isGameOver) return;

        isGameOver = true;
        isVictory = false;
        waveInProgress = false;

        StopAllCoroutines();
        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();

        foreach (var enemy in activeEnemies)
        {
            if (enemy != null && enemy.TryGetComponent<EnemyController>(out var ctrl))
            {
                ctrl.TakeHit();
            }
        }
        activeEnemies.Clear();

        if (turretUIs != null)
        {
            foreach (var ui in turretUIs)
            {
                if (ui != null) ui.ShowGameOver();
            }
        }

        if (Narrator.Instance != null)
        {
            Narrator.Instance.Say("defeat");
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
        if (isGameOver) return;
        if (turretUIs == null) return;
        foreach (var ui in turretUIs)
        {
            if (ui != null)
            {
                // Si screenNum == 0 (onada en curs), buidem el text central per no tapar la visio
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

    private void TeleportToTurret(int turretIndex)
    {
        GameObject player = GameObject.Find("PlayerRoot");
        if (player == null) player = GameObject.Find("OVRCameraRig");
        if (player == null) return;

        Vector3[] deskPos = new Vector3[]
        {
            new Vector3(6.5f, 0f, 0f),
            new Vector3(-6.5f, 0f, 0f),
            new Vector3(0f, 0f, -6.5f),
            new Vector3(0f, 0f, 6.5f)
        };

        float[] yawAngles = new float[] { 90f, 270f, 180f, 0f };

        if (turretIndex >= 0 && turretIndex < deskPos.Length)
        {
            player.transform.position = deskPos[turretIndex];
            player.transform.rotation = Quaternion.Euler(0f, yawAngles[turretIndex], 0f);
        }
    }

    private void SpawnTestRobotInFrontOfPlayer()
    {
        if (enemyPrefab == null) return;

        Camera cam = Camera.main;
        Vector3 origin = cam != null ? cam.transform.position : transform.position;
        Vector3 fwd = cam != null ? cam.transform.forward : transform.forward;
        fwd.y = 0f;
        fwd.Normalize();

        Vector3 spawnPos = origin + fwd * 12f;
        if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            spawnPos = hit.position;
        }

        GameObject robot = Instantiate(enemyPrefab, spawnPos, Quaternion.LookRotation(-fwd));
        activeEnemies.Add(robot);

        if (robot.TryGetComponent<EnemyController>(out EnemyController ctrl))
        {
            ctrl.SetTarget(GetNearestTarget(spawnPos));
        }

        UpdateEnemiesCountOnUIs();
    }

    private void OnGUI()
    {
        if (isGameOver)
        {
            GUIStyle bannerStyle = new GUIStyle(GUI.skin.box);
            bannerStyle.fontSize = 24;
            bannerStyle.fontStyle = FontStyle.Bold;
            bannerStyle.alignment = TextAnchor.MiddleCenter;

            if (isVictory)
            {
                bannerStyle.normal.textColor = Color.green;
                GUI.Box(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 75, 500, 150), 
                    "\nVICTORIA! BASE DEFESADA\n\nPrem 'R' o el boto per tornar a jugar", bannerStyle);
            }
            else
            {
                bannerStyle.normal.textColor = Color.red;
                GUI.Box(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 75, 500, 150), 
                    "\nGAME OVER! BASE DESTRUIDA\n\nPrem 'R' o el boto per reintentar", bannerStyle);
            }
            return;
        }

        GUI.color = Color.yellow;
        string info = $"Onada: {currentWave}/{totalWavesToWin} | Torreta: {nextRequiredTurret + 1}";
        if (waveInProgress) info += " (EN CURS)";
        GUI.Label(new Rect(10, 10, 350, 25), info);
        GUI.Label(new Rect(10, 30, 400, 25), "Tecles: [1-4] TP Torreta | [E] Boto | [T] Robot Prova | [R] Reset");
    }
}
