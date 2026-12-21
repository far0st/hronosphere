using UnityEngine;

public class BreakableBox : MonoBehaviour
{
    [Header("HP")]
    public float maxHealth = 50f;
    private float currentHealth;

    [Header("Drop")]
    public GameObject[] dropPrefabs;

    [Header("Setting Drop")]
    [Range(0f,1f)]
    public float dropChance = 1f;

    public int minDrops = 1;
    public int maxDrops = 2;

    void Start()
    {

        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if(currentHealth <= 0)
        {
            Break();
        }
    }
    void Break()
    {
        if(Random.value <= dropChance && dropPrefabs.Length > 0)
        {
            int amountToDrop = Random.Range(minDrops, maxDrops + 1);

            for(int i = 0; i < amountToDrop; i++)
            {
                int randomIndex = Random.Range(0, dropPrefabs.Length);
                GameObject drop = dropPrefabs[randomIndex];

                Vector3 spawnPos = transform.position + Vector3.up * 0.5f;

                Instantiate(drop, spawnPos, Quaternion.identity);
            }
        }
        Destroy(gameObject);
    }
}
