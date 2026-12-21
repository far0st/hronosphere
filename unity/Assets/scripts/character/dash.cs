using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class Dash : MonoBehaviour
{
    [Header("Настройки рывка")]
    public float dashSpeed = 25f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private CharacterController controller;
    private movement moveScript;
    private bool isDashing = false;
    private float nextDashTime = 0f;

    [Header("Настройка FOV")]
    public Camera cam;
    public float normalFOV = 90f;
    public float dashFOV = 100f;
    public float fovSpeed = 8f;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        moveScript = GetComponent<movement>();
    }

    void Update()
    {
        if (cam != null)
        {
            float targetFOV = isDashing ? dashFOV : normalFOV;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView , targetFOV, Time.deltaTime * fovSpeed);
        }
        
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && !isDashing && Time.time >= nextDashTime)
        {
            // Считываем ввод прямо здесь, перед рывком
            Vector2 moveInput = Vector2.zero;
            if (Keyboard.current.wKey.isPressed) moveInput.y += 1;
            if (Keyboard.current.sKey.isPressed) moveInput.y -= 1;
            if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
            if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

            // Передаем направление в корутину
            StartCoroutine(PerformDash(moveInput.normalized));
        }
    }

    IEnumerator PerformDash(Vector2 moveInput)
    {
        isDashing = true;
        nextDashTime = Time.time + dashCooldown;

        if (moveScript != null) moveScript.enabled = false;

        Vector3 dashDirection;

        // Если зажаты WASD, берем направление движения
        if (moveInput.magnitude > 0.1f)
        {
            dashDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        }
        else
        {
            // Если WASD не зажаты, рывок вперед
            dashDirection = transform.forward;
        }

        float elapsedTime = 0f;
        while (elapsedTime < dashDuration)
        {
            // Двигаемся в выбранном направлении
            controller.Move(dashDirection.normalized * dashSpeed * Time.deltaTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (moveScript != null) moveScript.enabled = true;
        isDashing = false;
    }
}