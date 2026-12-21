using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI ammoText;
    public WeaponManager weaponManager;

    void Update()
    {
        if (weaponManager == null || ammoText == null) return;

        GameObject currentWeapon = weaponManager.GetCurrentWeapon();
        
        if (currentWeapon != null)
        {
            WeaponData data = currentWeapon.GetComponent<WeaponData>();

            if(data != null)
            {
                if (data.slotType == WeaponSlotType.Melee)
                {
                    ammoText.text = "";
                    return;
                }
                
                int reserveAmmo = 0;
                if(weaponManager.reserveAmmo.ContainsKey(data.weaponName))
                {
                    reserveAmmo = weaponManager.reserveAmmo[data.weaponName];
                }

                ammoText.text = data.currentAmmo + " / " + reserveAmmo;
            }
        }
        else
        {
            ammoText.text = "";
        }
    }
}