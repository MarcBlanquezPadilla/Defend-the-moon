using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUIManager : MonoBehaviour
{
    [Header("Elements de Stats UI")]
    [SerializeField] private TextMeshProUGUI enemiesText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image overheatBar;
    [SerializeField] private Image healthBar;
    [SerializeField] private int screenNum = 0;

    [Header("Outline")]
    [SerializeField] private GameObject outline;

    [Header("Colors de la Barra d'Escalfament")]
    [SerializeField] private Color heatNormalColor = new Color(0f, 0.94f, 1f, 1f);
    [SerializeField] private Color heatWarningColor = new Color(1f, 0.6f, 0f, 1f);
    [SerializeField] private Color heatOverheatColor = new Color(1f, 0f, 0.2f, 1f);
    [SerializeField, Range(0f, 1f)] private float heatWarningThreshold = 0.65f;
    
    [Header("Colors de la Barra de vida")]
    [SerializeField] private Color healthNormalColor = new Color(0f, 0.94f, 1f, 1f);
    [SerializeField] private Color healthWarningColor = new Color(1f, 0.6f, 0f, 1f);
    [SerializeField] private Color healthCriticalColor = new Color(1f, 0f, 0.2f, 1f);
    [SerializeField, Range(0f, 1f)] private float healthWarningThreshold = 0.66f;
    [SerializeField, Range(0f, 1f)] private float healthCriticalThreshold = 0.33f;

    [Header("Referencia a la Torreta")]
    [SerializeField] private GunController turret;
    [Header("Referencia a la BaseHealth")]
    [SerializeField] private BaseHealth baseHealth;

    private int remainingEnemies = 0;
    private Color defaultStatusColor = Color.white;

    private void Awake()
    {
        if (statusText != null)
        {
            defaultStatusColor = statusText.color;
        }
    }

    private void OnEnable()
    {
        if (turret != null)
        {
            turret.HeatChanged += UpdateHeatUI;
        }
    }

    private void OnDisable()
    {
        if (turret != null)
        {
            turret.HeatChanged -= UpdateHeatUI;
        }
    }

    private void Start()
    {
        if (turret != null)
        {
            UpdateHeatUI(turret.Heat01, turret.IsOverheated);
        }
    }

    public void SetEnemyCount(int count)
    {
        remainingEnemies = count;
        if (enemiesText != null)
        {
            if (WaveSpawner.Instance != null && WaveSpawner.Instance.CurrentWave > 0)
            {
                enemiesText.text = $"WAVE {WaveSpawner.Instance.CurrentWave}/{WaveSpawner.Instance.TotalWaves} | ENEMIES: {remainingEnemies}";
            }
            else
            {
                enemiesText.text = $"ENEMIES: {remainingEnemies}";
            }
        }
    }

    public void SetStatusText(string text, Color? color = null)
    {
        if (statusText != null)
        {
            statusText.text = text;
            statusText.color = color ?? defaultStatusColor;
        }
    }

    public void ShowVictory()
    {
        if (statusText != null)
        {
            statusText.text = "VICTORY!\nBASE DEFENDED";
            statusText.color = new Color(0.2f, 1f, 0.4f, 1f);
        }
        if (enemiesText != null)
        {
            enemiesText.text = "ALL CLEARED";
        }
        if (outline != null)
        {
            outline.SetActive(true);
        }
    }

    public void ShowGameOver()
    {
        if (statusText != null)
        {
            statusText.text = "GAME OVER\nBASE DESTROYED";
            statusText.color = new Color(1f, 0.2f, 0.2f, 1f);
        }
        if (enemiesText != null)
        {
            enemiesText.text = "DEFEAT";
        }
        if (outline != null)
        {
            outline.SetActive(true);
        }
    }

    public void SetNextScreen(int screenNum)
    {
        if (!outline) return;
        if (screenNum == this.screenNum)
        {
            outline.SetActive(true);
        }
        else
        {
            outline.SetActive(false);
        }
    }

    private void UpdateHeatUI(float fill, bool isOverheated)
    {
        if (overheatBar == null) return;

        overheatBar.fillAmount = fill;

        if (isOverheated)
        {
            overheatBar.color = heatOverheatColor;
        }
        else if (fill > heatWarningThreshold)
        {
            overheatBar.color = heatWarningColor;
        }
        else
        {
            overheatBar.color = heatNormalColor;
        }
    }
    
    public void UpdateHealthUI(float fill)
    {
        if (healthBar == null) return;

        healthBar.fillAmount = fill;

        if (fill < healthCriticalThreshold)
        {
            healthBar.color = healthCriticalColor;
        }
        else if (fill < healthWarningThreshold)
        {
            healthBar.color = healthWarningColor;
        }
        else
        {
            healthBar.color = healthNormalColor;
        }
    }
}
