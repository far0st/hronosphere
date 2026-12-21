using UnityEngine;

public class SuitPickup : MonoBehaviour
{
    [Header("UI, который включится после подбора")]
    public GameObject canvasToEnable;

    [Header("Скрипт raycast (чтобы разблокировать подбор)")]
    public raycast raycastScript;

    [Header("Камера игрока")]
    public Camera playerCamera; // Перетащи Main Camera
    public float newFOV = 90f;  // Новый FOV

    public void PickUp()
    {
        // 1. Включаем Canvas
        if (canvasToEnable != null)
            canvasToEnable.SetActive(true);

        // 2. Разблокируем подбор
        if (raycastScript != null)
            raycastScript.canInteract = true;

        // 3. Меняем FOV камеры
        if (playerCamera != null)
            playerCamera.fieldOfView = newFOV;

        Destroy(gameObject);
    }
}