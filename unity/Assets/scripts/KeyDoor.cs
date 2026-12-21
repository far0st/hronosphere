using UnityEngine;

public class KeyDoor : MonoBehaviour
{
    [Header("ID ключа, который нужен для открытия")]
    public string requiredKeyID = "card";

    public bool CanOpen()
    {
        KeyInventory inventory = FindObjectOfType<KeyInventory>();
        if (inventory == null) return false;
        return inventory.HasKey(requiredKeyID);
    }
}