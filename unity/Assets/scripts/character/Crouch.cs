using UnityEngine;
using UnityEngine.InputSystem;

public class Crouch : MonoBehaviour
{
    [Header("Множители приседа (можно не трогать)")]
    public float crouchHeightMultiplier = 0.5f; // Присед = 50% от обычной высоты
    public float crouchSpeedMultiplier = 0.5f;  // Скорость = 50% от обычной
    public float crouchTransitionSpeed = 10f;   // Скорость перехода

    private CharacterController controller;
    private movement moveScript;
    private Transform cameraTransform;

    private float normalHeight;
    private float normalCameraY;
    private float normalSpeed;
    private bool isCrouching = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        moveScript = GetComponent<movement>();

        // Ищем камеру в дочерних объектах игрока
        cameraTransform = GetComponentInChildren<Camera>()?.transform;

        // ЗАПОМИНАЕМ ТЕКУЩИЕ ЗНАЧЕНИЯ (тебе не нужно их вводить!)
        if (controller != null)
            normalHeight = controller.height;

        if (cameraTransform != null)
            normalCameraY = cameraTransform.localPosition.y;

        if (moveScript != null)
            normalSpeed = moveScript.speed;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Присед по LeftControl или C
        isCrouching = Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.cKey.isPressed;

        // 1. Высота капсулы
        if (controller != null)
        {
            float targetHeight = isCrouching ? normalHeight * crouchHeightMultiplier : normalHeight;
            controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        }

        // 2. Камера (опускаем на столько же, на сколько уменьшилась капсула)
        if (cameraTransform != null && controller != null)
        {
            float heightDiff = normalHeight - controller.height;
            float targetY = normalCameraY - heightDiff;
            
            Vector3 camPos = cameraTransform.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, targetY, Time.deltaTime * crouchTransitionSpeed);
            cameraTransform.localPosition = camPos;
        }

        // 3. Скорость движения
        if (moveScript != null)
        {
            float targetSpeed = isCrouching ? normalSpeed * crouchSpeedMultiplier : normalSpeed;
            moveScript.speed = Mathf.Lerp(moveScript.speed, targetSpeed, Time.deltaTime * crouchTransitionSpeed);
        }
    }
}