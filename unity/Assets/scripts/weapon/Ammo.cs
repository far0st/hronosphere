using UnityEngine;

public class Ammo : MonoBehaviour
{
    [Header("Настройка патронов")]
    public string ammoType = "Пистолет";
    public int ammoAmount = 30;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            WeaponManager manager = other.GetComponentInChildren<WeaponManager>();
            
            if (manager != null)
            {
                if (!manager.reserveAmmo.ContainsKey(ammoType))
                {
                    manager.reserveAmmo[ammoType] = 0;
                }
                
                manager.reserveAmmo[ammoType] += ammoAmount;
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("ОШИБКА: На игроке НЕТ компонента WeaponManager!");
            }
        }
    }
}