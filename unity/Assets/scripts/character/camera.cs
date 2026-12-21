using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class camera : MonoBehaviour
{
    public float mouseSensivity = 10f;
    public Transform Player;

    private movement moveScript; // Ссылка на скрипт движения

    [Header("Sway Settings")]
    public float swayAmount = 3f;
    public float swaySpeed = 5f;
    
    [Tooltip("мин скорость для наклона")]
    public float minSpeedForSway = 1f; // Поставь 1 или 2

    public float cursorLockDelay = 0.4f; 

    [HideInInspector] public bool canLook = true;
    [HideInInspector] public bool isLimitEnabled = false; 
    [HideInInspector] public float minYLimit = -180f;
    [HideInInspector] public float maxYLimit = 180f;

    private float mouseX;
    private float mouseY;
    private float targetSway;
    private float currentSway = 0f;
    private float xRotation = 0f; 
    private float yRotation = 0f; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        xRotation = 0f;
        yRotation = 0f;
        transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        
        if (Player != null)
        {
            yRotation = Player.localEulerAngles.y;
            moveScript = Player.GetComponent<movement>(); // Ищем скрипт движения
        }

        StartCoroutine(LockCursorWithDelay());
    }

    IEnumerator LockCursorWithDelay()
    {
        yield return new WaitForSeconds(cursorLockDelay);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked || !canLook) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        mouseX = mouseDelta.x * mouseSensivity;
        mouseY = mouseDelta.y * mouseSensivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        yRotation += mouseX;

        if (isLimitEnabled)
        {
            yRotation = Mathf.Clamp(yRotation, minYLimit, maxYLimit);
        }

        if (Player != null)
        {
            Player.localRotation = Quaternion.Euler(0f, yRotation, 0f);
        }

        // --- ЛОГИКА SWAY С ИСПОЛЬЗОВАНИЕМ СКОРОСТИ ИЗ movement ---
        targetSway = 0f;

        bool isMovingFastEnough = false;
        if (moveScript != null && moveScript.currentSpeed >= minSpeedForSway)
        {
            isMovingFastEnough = true;
        }

        if(isMovingFastEnough)
        {
            if(Keyboard.current.aKey.isPressed) targetSway = swayAmount;
            else if (Keyboard.current.dKey.isPressed) targetSway = -swayAmount;
        }

        currentSway = Mathf.Lerp(currentSway, targetSway, Time.deltaTime * swaySpeed);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, currentSway);
    }
}