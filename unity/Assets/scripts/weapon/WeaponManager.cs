using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;

public class WeaponManager : MonoBehaviour
{
    private GameObject[] primaryWeapons = new GameObject[9];
    private GameObject[] meleeWeapons = new GameObject[9];

    private int activePrimaryIndex = -1;
    private int activeMeleeIndex = -1;

    public Dictionary<string, int> reserveAmmo = new Dictionary<string, int>();
    public Image reloadCircleUI;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) TryEquip(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) TryEquip(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) TryEquip(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) TryEquip(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) TryEquip(4);
    }

    public void PickUpWeapon(GameObject groundWeapon)
    {
        WeaponData groundData = groundWeapon.GetComponent<WeaponData>();
        if (groundData == null) return;

        Destroy(groundWeapon);

        GameObject handWeapon = groundData.handWeaponInPlayer;

        if (handWeapon == null)
        {
            Debug.LogError("В WeaponData не указан Hand Weapon In Player!");
            return;
        }

        int index = groundData.HotkeyNumber - 1;

        if (groundData.slotType == WeaponSlotType.Primary)
        {
            if (primaryWeapons[index] != null) Destroy(primaryWeapons[index]);
            primaryWeapons[index] = handWeapon;

            activePrimaryIndex = index;
            activeMeleeIndex = -1;

            handWeapon.SetActive(true);
            UpdateHands();

            WeaponEquipAnimation equipAnim = handWeapon.GetComponent<WeaponEquipAnimation>();
            if (equipAnim != null) equipAnim.PlayEquipAnimation();

            Weapon wScript = handWeapon.GetComponent<Weapon>();
            if (wScript != null) wScript.reloadCircle = reloadCircleUI;
        }
        else if (groundData.slotType == WeaponSlotType.Melee)
        {
            if (meleeWeapons[index] != null) Destroy(meleeWeapons[index]);
            meleeWeapons[index] = handWeapon;

            activeMeleeIndex = index;
            activePrimaryIndex = -1;

            handWeapon.SetActive(true);
            UpdateHands();

            WeaponEquipAnimation equipAnim = handWeapon.GetComponent<WeaponEquipAnimation>();
            if (equipAnim != null) equipAnim.PlayEquipAnimation();
        }
    }

    void TryEquip(int index)
    {
        // Если это оружие уже в руках — не делаем ничего
        if (activePrimaryIndex == index && primaryWeapons[index] != null) return;
        if (activeMeleeIndex == index && meleeWeapons[index] != null) return;

        if (primaryWeapons[index] != null)
        {
            activePrimaryIndex = index;
            activeMeleeIndex = -1;
            UpdateHands();

            WeaponEquipAnimation equipAnim = primaryWeapons[index].GetComponent<WeaponEquipAnimation>();
            if (equipAnim != null) equipAnim.PlayDrawAnimation();
            return;
        }

        if (meleeWeapons[index] != null)
        {
            activeMeleeIndex = index;
            activePrimaryIndex = -1;
            UpdateHands();

            WeaponEquipAnimation equipAnim = meleeWeapons[index].GetComponent<WeaponEquipAnimation>();
            if (equipAnim != null) equipAnim.PlayDrawAnimation();
        }
    }

    void UpdateHands()
    {
        if (reloadCircleUI != null)
        {
            reloadCircleUI.fillAmount = 0f;
            reloadCircleUI.gameObject.SetActive(false);
        }

        if (activePrimaryIndex != -1 && primaryWeapons[activePrimaryIndex] != null)
        {
            Weapon w = primaryWeapons[activePrimaryIndex].GetComponent<Weapon>();
            if (w != null) w.CancelReload();
        }
        if (activeMeleeIndex != -1 && meleeWeapons[activeMeleeIndex] != null)
        {
            Weapon w = meleeWeapons[activeMeleeIndex].GetComponent<Weapon>();
            if (w != null) w.CancelReload();
        }

        for (int i = 0; i < primaryWeapons.Length; i++)
        {
            if (primaryWeapons[i] != null) primaryWeapons[i].SetActive(false);
        }
        for (int i = 0; i < meleeWeapons.Length; i++)
        {
            if (meleeWeapons[i] != null) meleeWeapons[i].SetActive(false);
        }

        if (activePrimaryIndex != -1 && primaryWeapons[activePrimaryIndex] != null)
        {
            primaryWeapons[activePrimaryIndex].SetActive(true);
        }

        if (activeMeleeIndex != -1 && meleeWeapons[activeMeleeIndex] != null)
        {
            meleeWeapons[activeMeleeIndex].SetActive(true);
        }
    }

    public GameObject GetCurrentWeapon()
    {
        if (activePrimaryIndex != -1 && primaryWeapons[activePrimaryIndex] != null)
            return primaryWeapons[activePrimaryIndex];

        if (activeMeleeIndex != -1 && meleeWeapons[activeMeleeIndex] != null)
            return meleeWeapons[activeMeleeIndex];

        return null;
    }

    public void AddAmmo(string weaponName, int amount)
    {
        if (reserveAmmo.ContainsKey(weaponName))
        {
            reserveAmmo[weaponName] += amount;
        }
    }
}