using UnityEngine;

public class GunController : MonoBehaviour
{
    [SerializeField] private TurretUIManager uiManager;
    [SerializeField] private Canon[] canons;
    [SerializeField] private Transform horizontalRotator;
    [SerializeField] private Transform verticalRotator;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 45f;
    [SerializeField] private float fireRate = 0.15f;

    private float currentPitch = 0f;
    private float nextFireTime = 0f;
    private int currentCanonIndex = 0;

    private void Awake()
    {
        if (canons == null || canons.Length == 0)
        {
            canons = GetComponentsInChildren<Canon>();
        }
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
        if (uiManager != null && !uiManager.CanShoot())
        {
            return;
        }

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            FireSingleCanon();

            if (uiManager != null)
            {
                uiManager.OnShotFired();
            }
        }
    }

    private void FireSingleCanon()
    {
        if (canons == null || canons.Length == 0) return;

        if (canons[currentCanonIndex] != null)
        {
            canons[currentCanonIndex].Shoot();
        }

        currentCanonIndex = (currentCanonIndex + 1) % canons.Length;
    }

    public void SetFiring(bool firing)
    {
    }
}