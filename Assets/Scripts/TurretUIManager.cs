using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUIManager : MonoBehaviour
{
    [Header("Elements de Stats UI")]
    [SerializeField] private TextMeshProUGUI enemiesText;
    [SerializeField] private TextMeshProUGUI statusText; // Text d'estat / propera torreta
    [SerializeField] private Image overheatBar;

    [Header("Colors de la Barra d'Escalfament")]
    [SerializeField] private Color normalColor = new Color(0f, 0.94f, 1f, 1f);
    [SerializeField] private Color warningColor = new Color(1f, 0.6f, 0f, 1f);
    [SerializeField] private Color overheatColor = new Color(1f, 0f, 0.2f, 1f);

    [Header("Referència a la Torreta")]
    [SerializeField] private GunController turret;

    [Header("Paràmetres de Torreta")]
    public float maxHeat = 100f;
    [SerializeField] private float heatPerShot = 6f;
    [SerializeField] private float coolingRate = 18f;

    private float currentHeat = 0f;
    private int remainingEnemies = 0;
    private bool isOverheated = false;

    private void Start()
    {
        currentHeat = 0f;
        UpdateHeatUI();
    }

    private void Update()
    {
        if (currentHeat > 0)
        {
            currentHeat -= coolingRate * Time.deltaTime;
            currentHeat = Mathf.Clamp(currentHeat, 0, maxHeat);

            if (isOverheated && currentHeat < maxHeat * 0.2f)
            {
                isOverheated = false;
            }

            UpdateHeatUI();
        }
    }

    public void OnShotFired()
    {
        if (isOverheated) return;

        currentHeat += heatPerShot;

        if (currentHeat >= maxHeat)
        {
            currentHeat = maxHeat;
            isOverheated = true;
            if (turret != null) turret.SetFiring(false);

            if (Narrator.Instance != null)
            {
                Narrator.Instance.Say("overheat_warning");
            }
        }

        UpdateHeatUI();
    }

    public void SetEnemyCount(int count)
    {
        remainingEnemies = count;
        if (enemiesText != null)
        {
            enemiesText.text = $"ENEMIES: {remainingEnemies}";
        }
    }

    public void SetStatusText(string text)
    {
        if (statusText != null)
        {
            statusText.text = text;
        }
    }

    public bool CanShoot() => !isOverheated;

    private void UpdateHeatUI()
    {
        if (overheatBar != null)
        {
            float fill = currentHeat / maxHeat;
            overheatBar.fillAmount = fill;

            if (isOverheated)
            {
                overheatBar.color = overheatColor;
            }
            else if (fill > 0.65f)
            {
                overheatBar.color = warningColor;
            }
            else
            {
                overheatBar.color = normalColor;
            }
        }
    }
}