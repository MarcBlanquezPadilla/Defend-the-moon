using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [Header("Propietats de la vida")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("UI Managers de les 4 Torretes")]
    [SerializeField] private TurretUIManager[] turretUIs;

    public static BaseHealth Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealth();
    }

    public void DoDmg(int damage)
    {
        currentHealth -= damage;
        UpdateHealth();
    }

    private void UpdateHealth()
    {
        float healthPercent = maxHealth > 0 ? Mathf.Clamp01((float)currentHealth / maxHealth) : 0f;
        if (turretUIs == null) return;
        foreach (var ui in turretUIs)
        {
            if (ui != null) ui.UpdateHealthUI(healthPercent);
        }
    }
}