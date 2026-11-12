using System;
using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Canons i Moviment")]
    [SerializeField] private Canon[] canons;
    [SerializeField] private Transform horizontalRotator;
    [SerializeField] private Transform verticalRotator;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 45f;
    [SerializeField] private float fireRate = 0.15f;

    [Header("Escalfament")]
    [SerializeField] private float maxHeat = 100f;
    [SerializeField] private float heatPerShot = 6f;
    [SerializeField] private float coolingRate = 18f;
    [SerializeField, Range(0f, 1f)] private float recoverThreshold = 0.2f;

    public event Action<float, bool> HeatChanged;
    public event Action Overheated;
    public event Action Recovered;

    public float MaxHeat => maxHeat;
    public float CurrentHeat => currentHeat;
    public float Heat01 => maxHeat > 0f ? currentHeat / maxHeat : 0f;
    public bool IsOverheated => isOverheated;
    public bool CanShoot => !isOverheated;

    private float currentPitch = 0f;
    private float nextFireTime = 0f;
    private int currentCanonIndex = 0;

    private float currentHeat = 0f;
    private bool isOverheated = false;

    private void Awake()
    {
        if (canons == null || canons.Length == 0)
        {
            canons = GetComponentsInChildren<Canon>();
        }
    }

    private void Update()
    {
        if (currentHeat <= 0f) return;

        currentHeat = Mathf.Max(0f, currentHeat - coolingRate * Time.deltaTime);

        if (isOverheated && currentHeat < maxHeat * recoverThreshold)
        {
            isOverheated = false;
            Recovered?.Invoke();
        }

        HeatChanged?.Invoke(Heat01, isOverheated);
    }

    public void MoveHorizontal(float input)
    {
        if (horizontalRotator == null || Mathf.Abs(input) < 0.01f) return;
        horizontalRotator.Rotate(Vector3.up, input * rotationSpeed * Time.deltaTime, Space.Self);
    }

    public void MoveVertical(float input)
    {
        if (verticalRotator == null || Mathf.Abs(input) < 0.01f) return;
        currentPitch = Mathf.Clamp(currentPitch - input * rotationSpeed * Time.deltaTime, minPitch, maxPitch);
        verticalRotator.localEulerAngles = new Vector3(currentPitch, 0f, 0f);
    }

    public void Shoot()
    {
        if (isOverheated) return;
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireRate;
        FireSingleCanon();
        AddHeat(heatPerShot);
    }

    private void FireSingleCanon()
    {
        if (canons == null || canons.Length == 0) return;

        if (canons[currentCanonIndex] != null)
        {
            canons[currentCanonIndex].Shoot();
        }

        currentCanonIndex = (currentCanonIndex + 1) % canons.Length;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayTurretShot(transform.position);
    }

    private void AddHeat(float amount)
    {
        currentHeat = Mathf.Min(currentHeat + amount, maxHeat);

        if (currentHeat >= maxHeat && !isOverheated)
        {
            isOverheated = true;
            Overheated?.Invoke();

            if (Narrator.Instance != null)
            {
                Narrator.Instance.Say("overheat_warning");
            }
        }

        HeatChanged?.Invoke(Heat01, isOverheated);
    }
}