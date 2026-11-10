using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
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

    void Awake()
    {
        canonNumber = canons.Count;
        currentCanonIndex = 0;
        timer = 0;

        if (verticalRotator != null)
        {
            pitch = verticalRotator.localEulerAngles.x;
            if (pitch > 180f) pitch -= 360f;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > shootTime)
        {
            timer = 0;
            if (canonNumber > 0)
            {
                canons[currentCanonIndex].Shoot();
                currentCanonIndex++;
                if (currentCanonIndex >= canonNumber) currentCanonIndex = 0;
            }
        }

        float horizontalInput = 0f;
        float verticalInput = 0f;

        Keyboard currentKeyboard = Keyboard.current;
        if (currentKeyboard != null)
        {
            if (currentKeyboard.dKey.isPressed || currentKeyboard.rightArrowKey.isPressed) horizontalInput += 1f;
            if (currentKeyboard.aKey.isPressed || currentKeyboard.leftArrowKey.isPressed) horizontalInput -= 1f;

            if (currentKeyboard.wKey.isPressed || currentKeyboard.upArrowKey.isPressed) verticalInput += 1f;
            if (currentKeyboard.sKey.isPressed || currentKeyboard.downArrowKey.isPressed) verticalInput -= 1f;
        }

        MoveHorizontal(horizontalInput);
        MoveVertical(verticalInput);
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
}
