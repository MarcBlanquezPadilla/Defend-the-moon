using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUIManager : MonoBehaviour
{
    [Header("Panells del Menú")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Elements de Stats UI (Pantalla Central)")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI enemiesText;
    [SerializeField] private Image overheatBar;

    [Header("Colors de la Barra d'Escalfament")]
    [SerializeField] private Color normalColor = new Color(0f, 0.94f, 1f, 1f);
    [SerializeField] private Color warningColor = new Color(1f, 0.6f, 0f, 1f);
    [SerializeField] private Color overheatColor = new Color(1f, 0f, 0.2f, 1f);

    [Header("Referència a la Torreta")]
    [SerializeField] private GunController turret;

    [Header("Paràmetres de Torreta")]
    public int maxAmmo = 150;
    public float maxHeat = 100f;
    [SerializeField] private float heatPerShot = 6f;
    [SerializeField] private float coolingRate = 18f;

    private int currentAmmo;
    private float currentHeat = 0f;
    private int remainingEnemies = 0;
    private bool isOverheated = false;
    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;
        currentAmmo = maxAmmo;
        currentHeat = 0f;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        UpdateUI();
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

        if (Input.GetKeyDown(KeyCode.P) || OVRInput.GetDown(OVRInput.Button.Start))
        {
            TogglePause();
        }
    }

    public void OnShotFired()
    {
        if (currentAmmo <= 0 || isOverheated || isPaused) return;

        currentAmmo--;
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

        UpdateUI();
    }

    public void SetEnemyCount(int count)
    {
        remainingEnemies = count;
        UpdateEnemiesUI();
    }

    public void OnEnemyKilled()
    {
        if (remainingEnemies > 0)
        {
            remainingEnemies--;
            UpdateEnemiesUI();
        }
    }

    public void StartWave()
    {
        Debug.Log("BOTÓ FÍSIC PREMUT: Iniciant onades d'enemics!");

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        if (WaveSpawner.Instance != null)
        {
            WaveSpawner.Instance.StartSpawner();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(isPaused);
        if (creditsPanel != null) creditsPanel.SetActive(false);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        currentAmmo = maxAmmo;
        currentHeat = 0f;
        isOverheated = false;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        UpdateUI();
    }

    public void OpenCredits()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public bool CanShoot() => currentAmmo > 0 && !isOverheated && !isPaused;

    private void UpdateUI()
    {
        UpdateAmmoUI();
        UpdateHeatUI();
        UpdateEnemiesUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = $"BALES: {currentAmmo}/{maxAmmo}";
            ammoText.color = currentAmmo == 0 ? overheatColor : Color.white;
        }
    }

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

    private void UpdateEnemiesUI()
    {
        if (enemiesText != null) enemiesText.text = $"ENEMICS: {remainingEnemies}";
    }
}