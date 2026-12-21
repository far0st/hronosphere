using UnityEngine;

public class KeyItem : MonoBehaviour
{
    [Header("ID ключа (например, 'card_terminal')")]
    public string keyID = "card";

    [Header("Объекты, которые включатся после подбора")]
    [Tooltip("Перетащи сюда объекты, которые должны появиться/включиться")]
    public GameObject[] objectsToEnable;

    public void PickUp()
    {
        KeyInventory inventory = FindObjectOfType<KeyInventory>();
        if (inventory != null)
        {
            inventory.AddKey(keyID);
        }

        // Включаем все указанные объекты
        if (objectsToEnable != null)
        {
            foreach (GameObject obj in objectsToEnable)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        Debug.Log($"Подобран ключ: {keyID}");
        Destroy(gameObject);
    }
}