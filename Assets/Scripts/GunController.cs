using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
    public TurretUIManager uiManager;

    [Header("TURRET")]
    public Transform horizontalRotator;
    public Transform verticalRotator;
    public float rotationSpeed = 90f;

    [Header("SHOOT")]
    public List<Canon> canons;
    public float shootTime = 0.3f;

    [Header("AIM")]
    public float minPitch = -20f; 
    public float maxPitch = 60f;


    private int currentCanonIndex;
    private int canonNumber;
    private float timer;
    private float pitch;
    private bool shooting ;

    void Awake()
    {
        canonNumber = canons.Count;
        currentCanonIndex = 0;
        timer = 0;
        shooting = false;

        if (verticalRotator != null)
        {
            pitch = verticalRotator.localEulerAngles.x;
            if (pitch > 180f) pitch -= 360f;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (shooting && timer > shootTime)
        {
            timer = 0;
            if (canonNumber > 0)
            {
                canons[currentCanonIndex].Shoot();
                currentCanonIndex++;
                if (currentCanonIndex >= canonNumber) currentCanonIndex = 0;
            }
        }

        if (shooting && timer > shootTime)
        {
            timer = 0;
            if (canonNumber > 0)
            {
                canons[currentCanonIndex].Shoot(); 
                currentCanonIndex++;
                if (currentCanonIndex >= canonNumber) currentCanonIndex = 0;

               
                if (uiManager != null) uiManager.OnShotFired();
            }
        }
    }

    public void MoveHorizontal(float value)
    {
        if (horizontalRotator != null)
        {
            float rotationAmount = value * rotationSpeed * Time.deltaTime;
            horizontalRotator.Rotate(Vector3.up, rotationAmount);
        }
    }

    public void MoveVertical(float value)
    {
        if (verticalRotator != null)
        {
            pitch += value * rotationSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            Vector3 e = verticalRotator.localEulerAngles;
            verticalRotator.localEulerAngles = new Vector3(pitch, e.y, e.z);
        }
    }

    public void SetFiring(bool b)
    {
        shooting = b;
    }

}
