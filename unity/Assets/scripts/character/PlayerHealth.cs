using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Здоровье игрока")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("UI")]
    [Tooltip("Перетащи сюда объект TextMeshProUGUI из Canvas")]
    public TextMeshProUGUI healthText;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0; // чтобы не ушло в минус


        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = $"HP: {currentHealth}";
        }
    }

    void Die()
    {
        Debug.Log("Игрок умер!");
        // Здесь можно добавить перезагрузку сцены или экран смерти
    }
}