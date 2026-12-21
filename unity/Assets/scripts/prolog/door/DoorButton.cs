using UnityEngine;

public class DoorButton : MonoBehaviour
{
    [HideInInspector] public DoorController doorController;

    public void PressButton()
    {
        if (doorController == null)
        {
            Debug.LogWarning("Кнопка не привязана к двери!");
            return;
        }

        // Проверяем, есть ли на двери KeyDoor
        KeyDoor keyDoor = doorController.GetComponent<KeyDoor>();
        if (keyDoor != null)
        {
            if (!keyDoor.CanOpen())
            {
                Debug.Log("Дверь заперта! Нужен ключ: " + keyDoor.requiredKeyID);
                return;
            }
        }

        doorController.OpenDoor();
    }
}