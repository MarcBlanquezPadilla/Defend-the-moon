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


    private int currentCanonIndex;
    private int canonNumber;
    private float timer;
   
    void Awake()
    {
        canonNumber = canons.Count;
        currentCanonIndex = 0;
        timer = 0;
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
        Debug.Log("Input horizontal recibido: " + value);
        if (horizontalRotator != null)
        {
            float rotationAmount = value * rotationSpeed * Time.deltaTime;
            horizontalRotator.Rotate(Vector3.up, rotationAmount);
        }
    }

    public void MoveVertical(float value)
    {
        Debug.Log("Input vertical recibido: " + value);
        if (verticalRotator != null)
        {
            float rotationAmount = value * rotationSpeed * Time.deltaTime;
            verticalRotator.Rotate(Vector3.right, rotationAmount);
        }
    }
}
