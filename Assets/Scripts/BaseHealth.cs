using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseHealth : MonoBehaviour
{
    [Header("Propietats de la vida")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("UI Managers de les 4 Torretes")]
    [SerializeField] private TurretUIManager[] turretUIs;
    private bool isDead;

    private static BaseHealth _instance;
    public static BaseHealth Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<BaseHealth>();
                if (_instance == null)
                {
                    GameObject host = WaveSpawner.Instance != null ? WaveSpawner.Instance.gameObject : null;
                    if (host == null) host = new GameObject("BaseHealth");
                    _instance = host.AddComponent<BaseHealth>();
                }
            }
            return _instance;
        }
    }

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this)
        {
            Destroy(this);
            return;
        }

        if (turretUIs == null || turretUIs.Length == 0)
        {
            turretUIs = FindObjectsOfType<TurretUIManager>();
        }

        currentHealth = maxHealth;
        isDead = false;
    }

    private void Start()
    {
        if (turretUIs == null || turretUIs.Length == 0)
        {
            turretUIs = FindObjectsOfType<TurretUIManager>();
        }
        UpdateHealth();
    }

    public void DoDmg(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        UpdateHealth();
    }

    private void UpdateHealth()
    {
        float healthPercent = maxHealth > 0 ? Mathf.Clamp01((float)currentHealth / maxHealth) : 0f;

        if (turretUIs != null)
        {
            foreach (var ui in turretUIs)
            {
                if (ui != null) ui.UpdateHealthUI(healthPercent);
            }
        }

        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            RestartScene();
        }
    }

    private void RestartScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        Narrator.Instance.Say("loseText");
        SceneChanger.Instance.LoadScene(sceneName, 7f);
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealth();
    }
}
