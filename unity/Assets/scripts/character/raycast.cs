using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class raycast : MonoBehaviour
{
    public float RayDistance = 5f;
    public Transform cameraTransform;
    public WeaponManager weaponManager;

    [Header("UI подсказка")]
    public TextMeshProUGUI pressToText;

    [Header("Блокировка подбора до костюма")]
    public bool canInteract = false;

    private Outline currentOutline;
    private raycast_marker currentMarker;

    void Start()
    {
        if (pressToText != null) pressToText.text = "";
    }

    void Update()
    {
        CheckForOutlineAndMarker();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Interact();
        }
    }

    void Interact()
    {
        Debug.Log("Interact вызван! Луч летит...");

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, RayDistance))
        {
            Debug.Log("Луч попал в: " + hit.collider.name);

            // 1. Костюм можно подобрать ВСЕГДА
            SuitPickup suit = hit.collider.GetComponent<SuitPickup>();
            if (suit != null)
            {
                suit.PickUp();
                ClearText();
                return;
            }

            // 2. Кнопки дверей работают ВСЕГДА
            DoorButton button = hit.collider.GetComponent<DoorButton>();
            if (button != null)
            {
                button.PressButton();
                return;
            }

            // 3. Ключ-предмет (тоже всегда)
            KeyItem keyItem = hit.collider.GetComponent<KeyItem>();
            if (keyItem != null)
            {
                Debug.Log("Найден KeyItem на объекте " + hit.collider.name);
                keyItem.PickUp();
                ClearText();
                return;
            }

            // Всё остальное — только если костюм уже надет
            if (!canInteract) return;

            // 4. Оружие
            WeaponData weaponData = hit.collider.GetComponent<WeaponData>();
            if (weaponData != null && weaponManager != null)
            {
                weaponManager.PickUpWeapon(hit.collider.gameObject);
                ClearText();
                return;
            }

            // 5. Артефакт (включает Dash)
            ArtifactDash artifact = hit.collider.GetComponent<ArtifactDash>();
            if (artifact != null)
            {
                artifact.PickUp();
                ClearText();
                return;
            }
        }
        else
        {
            Debug.Log("Луч никуда не попал!");
        }
    }

    public void ClearText()
    {
        if (pressToText != null) pressToText.text = "";

        if (currentOutline != null)
        {
            currentOutline.enabled = false;
            currentOutline = null;
        }

        currentMarker = null;
    }

    void CheckForOutlineAndMarker()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, RayDistance))
        {
            // Подсветка
            Outline outline = hit.collider.GetComponent<Outline>();
            if (outline != null)
            {
                if (currentOutline != outline)
                {
                    if (currentOutline != null) currentOutline.enabled = false;
                    currentOutline = outline;
                    currentOutline.enabled = true;
                }
            }
            else
            {
                if (currentOutline != null)
                {
                    currentOutline.enabled = false;
                    currentOutline = null;
                }
            }

            // Маркер и текст подсказки
            raycast_marker marker = hit.collider.GetComponent<raycast_marker>();
            if (marker != null)
            {
                if (currentMarker != marker)
                {
                    currentMarker = marker;
                    if (pressToText != null) pressToText.text = marker.interactText;
                }
            }
            else
            {
                if (currentMarker != null)
                {
                    currentMarker = null;
                    if (pressToText != null) pressToText.text = "";
                }
            }
        }
        else
        {
            if (currentOutline != null)
            {
                currentOutline.enabled = false;
                currentOutline = null;
            }
            if (currentMarker != null)
            {
                currentMarker = null;
                if (pressToText != null) pressToText.text = "";
            }
        }
    }
}