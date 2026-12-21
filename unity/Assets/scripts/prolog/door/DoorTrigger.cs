using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("Дверь, которую открываем")]
    public DoorController doorController;

    [Header("Срабатывает только один раз?")]
    public bool onlyOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (onlyOnce && hasTriggered) return;

        // Проверяем, что в триггер вошёл игрок
        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            if (doorController != null)
            {
                doorController.OpenDoor();
            }
            else
            {
                Debug.LogWarning("DoorTrigger: не назначен DoorController!");
            }
        }
    }
}