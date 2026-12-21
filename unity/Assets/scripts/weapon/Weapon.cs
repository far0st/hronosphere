using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    private WeaponData data;
    private WeaponManager manager;
    private AudioSource audioSource;
    private Animator animator;

    [Header("Камера")]
    [Tooltip("Перетащи сюда камеру, от которой идет стрельба (обычно Main Camera)")]
    public Camera fpsCam;

    private bool isReloading = false;
    private float nextFireTime = 0f;

    [Header("UI")]
    public Image reloadCircle;

    [Header("Эффекты")]
    [Tooltip("Префаб партикла крови (BloodHitFX)")]
    public GameObject bloodHitPrefab;

    [Tooltip("Префаб партикла взрыва головы (HeadExplosionFX)")]
    public GameObject headExplosionPrefab;

    void Start()
    {
        data = GetComponent<WeaponData>();
        manager = FindObjectOfType<WeaponManager>();
        audioSource = GetComponentInChildren<AudioSource>();
        animator = GetComponent<Animator>();

        if (fpsCam == null)
        {
            fpsCam = Camera.main;
            if (fpsCam == null)
            {
                Debug.LogError("Weapon: Камера не назначена и Camera.main не найдена!");
            }
        }

        if (reloadCircle != null) reloadCircle.gameObject.SetActive(false);
    }

    void Update()
    {
        if (transform.parent == null) return;

        // --- БЛОКИРОВКА СТРЕЛЬБЫ НА ВРЕМЯ АНИМАЦИИ ДОСТАВАНИЯ ---
        if (animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("takes") || stateInfo.IsName("gun_up") || stateInfo.IsName("draw"))
            {
                if (stateInfo.normalizedTime < 1f) return;
            }
        }

        bool isFiring = false;

        if (data.isAutomatic)
        {
            isFiring = Mouse.current.leftButton.isPressed;
        }
        else
        {
            isFiring = Mouse.current.leftButton.wasPressedThisFrame;
        }

        if (isFiring && !isReloading)
        {
            if (data.currentAmmo > 0)
            {
                if (Time.time >= nextFireTime)
                {
                    Shoot();

                    if (data.isAutomatic)
                    {
                        nextFireTime = Time.time + data.fireRate;
                    }
                    else
                    {
                        nextFireTime = Time.time;
                    }
                }
            }
            else
            {
                if (CanReload())
                {
                    StartCoroutine(Reload());
                }
            }
        }

        if (Keyboard.current.rKey.wasPressedThisFrame && !isReloading && data.currentAmmo < data.magazineSize)
        {
            if (CanReload())
            {
                StartCoroutine(Reload());
            }
        }
    }

    bool CanReload()
    {
        if (manager == null) return false;
        if (!manager.reserveAmmo.ContainsKey(data.weaponName)) return false;
        return manager.reserveAmmo[data.weaponName] > 0;
    }

    void Shoot()
    {
        if (fpsCam == null)
        {
            Debug.LogError("Weapon: fpsCam равен null! Не могу выстрелить.");
            return;
        }

        // 1. Тратим патрон
        data.currentAmmo--;

        // 2. Анимация стрельбы
        if (animator != null)
        {
            animator.Play("fire", 0, 0f);
        }

        // 3. Звук стрельбы
        if (audioSource != null && data.fireSound != null)
        {
            audioSource.PlayOneShot(data.fireSound);
        }

        // 4. Луч и урон
        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, data.range))
        {
            if (hit.collider == null) return;

            float distance = hit.distance;
            float finalDamage = CalculateDamage(distance);

            // ИСПРАВЛЕНО: HitBox с большой B
            HitBox hitbox = hit.collider.GetComponent<HitBox>();
            EnemyHealth enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();

            if (hitbox != null && enemyHealth != null)
            {
                float damageWithMultiplier = finalDamage * hitbox.damageMultiplier;
                enemyHealth.TakeDamage(damageWithMultiplier);

                // Обычные брызги
                SpawnBloodEffect(hit.point, hit.normal);

                // --- КРИТ В ГОЛОВУ ---
                // ИСПРАВЛЕНО: HitBox.BodyPart.Head
                if (hitbox.partType == HitBox.BodyPart.Head)
                {
                    if (enemyHealth.IsDead())
                    {
                        // Удаляем голову
                        Destroy(hit.collider.gameObject);

                        // Спавним отдельный партикл для головы
                        if (headExplosionPrefab != null)
                        {
                            GameObject fx = Instantiate(headExplosionPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                            Destroy(fx, 2f);
                        }
                    }
                }

                return;
            }

            BreakableBox box = hit.collider.GetComponent<BreakableBox>();
            if (box != null)
            {
                box.TakeDamage(finalDamage);
                return;
            }
        }
    }

    void SpawnBloodEffect(Vector3 position, Vector3 normal)
    {
        if (bloodHitPrefab != null)
        {
            GameObject fx = Instantiate(bloodHitPrefab, position, Quaternion.LookRotation(normal));
            Destroy(fx, 1.5f);
        }
    }

    float CalculateDamage(float distance)
    {
        if (distance <= data.maxDamageRange) return data.damage;

        float distanceBeyondMax = distance - data.maxDamageRange;
        float maxDistanceBeyond = data.range - data.maxDamageRange;
        if (maxDistanceBeyond <= 0) return data.damage;

        float falloffFactor = distanceBeyondMax / maxDistanceBeyond;
        float damageMultiplier = Mathf.Lerp(1f, data.minDamagePercent, falloffFactor);
        return data.damage * damageMultiplier;
    }

    IEnumerator Reload()
    {
        if (!CanReload()) yield break;

        isReloading = true;

        if (reloadCircle != null) reloadCircle.gameObject.SetActive(true);

        float elapsedTime = 0f;

        while (elapsedTime < data.reloadTime)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / data.reloadTime;

            if (reloadCircle != null) reloadCircle.fillAmount = progress;

            yield return null;
        }

        if (manager != null && manager.reserveAmmo.ContainsKey(data.weaponName))
        {
            int ammoNeeded = data.magazineSize - data.currentAmmo;
            int ammoAvailable = manager.reserveAmmo[data.weaponName];

            if (ammoAvailable > 0)
            {
                int ammoToTake = Mathf.Min(ammoNeeded, ammoAvailable);
                data.currentAmmo += ammoToTake;
                manager.reserveAmmo[data.weaponName] -= ammoToTake;
            }
        }
        else
        {
            data.currentAmmo = Mathf.Min(data.currentAmmo, data.magazineSize);
        }

        isReloading = false;

        if (reloadCircle != null) reloadCircle.gameObject.SetActive(false);
    }

    public void CancelReload()
    {
        StopAllCoroutines();
        isReloading = false;

        if (reloadCircle != null)
        {
            reloadCircle.fillAmount = 0f;
            reloadCircle.gameObject.SetActive(false);
        }
    }
}