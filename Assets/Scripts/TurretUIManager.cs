using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUIManager : MonoBehaviour
{
    [Header("Panells del Menú")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Elements de Stats UI")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI enemiesText;
    [SerializeField] private Image overheatBar;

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
        Debug.Log("START CLICAT: Generant enemics!");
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
        if (ammoText != null) ammoText.text = $"BALES: {currentAmmo}/{maxAmmo}";
    }

    private void UpdateHeatUI()
    {
        if (overheatBar != null) overheatBar.fillAmount = currentHeat / maxHeat;
    }

    private void UpdateEnemiesUI()
    {
        if (enemiesText != null) enemiesText.text = $"ENEMICS: {remainingEnemies}";
    }
}