using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [Header("Импульс при смерти")]
    public float deathImpulseForce = 2f;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log($"[{gameObject.name}] Урон: {amount}. HP: {currentHealth} / {maxHealth}");

        // --- ВОТ ЭТА СТРОЧКА ДОЛЖНА БЫТЬ ---
        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null) ai.OnDamaged();

        if (currentHealth <= 0) Die();
    }

    public bool IsDead()
    {
        return isDead;
    }

    void Die()
    {
        isDead = true;
        Debug.Log($"[{gameObject.name}] Враг умер!");

        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;

            Vector3 impulseDir = -transform.forward;
            rb.AddForce(impulseDir * deathImpulseForce, ForceMode.Impulse);
            
            rb.AddTorque(new Vector3(
                Random.Range(-1f, 1f),
                0,
                Random.Range(-1f, 1f)
            ) * deathImpulseForce, ForceMode.Impulse);
        }
    }
}