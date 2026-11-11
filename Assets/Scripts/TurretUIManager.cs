using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUIManager : MonoBehaviour
{
    public enum DisplayMode { FullHUD, AmmoOnly, OverheatOnly, PauseMenuOnly }

    [SerializeField] private DisplayMode displayMode = DisplayMode.FullHUD;

    [SerializeField] private GameObject ammoPanel;
    [SerializeField] private GameObject overheatPanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private Image overheatBar;

    [SerializeField] private GunController turret;

    public int maxAmmo = 150;
    public float maxHeat = 100f;
    [SerializeField] private float heatPerShot = 6f;
    [SerializeField] private float coolingRate = 18f;

    private int currentAmmo;
    private float currentHeat = 0f;
    private bool isOverheated = false;
    private bool isPaused = false;
    private bool waveStarted = false;

    private void Start()
    {
        currentAmmo = maxAmmo;
        Time.timeScale = 1f;
        ApplyDisplayMode();
        UpdateUI();

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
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

    public void StartWave()
    {
        waveStarted = true;
        Debug.Log("Ronda d'enemics iniciada!");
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
        currentAmmo = maxAmmo;
        currentHeat = 0f;
        isOverheated = false;
        isPaused = false;
        waveStarted = false;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        UpdateUI();
    }

    public void OpenCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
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

    public void ApplyDisplayMode()
    {
        if (ammoPanel != null) ammoPanel.SetActive(displayMode == DisplayMode.FullHUD || displayMode == DisplayMode.AmmoOnly);
        if (overheatPanel != null) overheatPanel.SetActive(displayMode == DisplayMode.FullHUD || displayMode == DisplayMode.OverheatOnly);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(displayMode == DisplayMode.PauseMenuOnly);
    }

    private void UpdateUI()
    {
        UpdateAmmoUI();
        UpdateHeatUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null) ammoText.text = $"MUNICIO: {currentAmmo}/{maxAmmo}";
    }

    private void UpdateHeatUI()
    {
        if (overheatBar != null) overheatBar.fillAmount = currentHeat / maxHeat;
    }
}