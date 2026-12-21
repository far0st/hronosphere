using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 2f;
    public float stoppingDistance = 1.5f; // Дистанция атаки

    [Header("Обнаружение")]
    public Transform player;
    public float viewDistance = 10f;
    public float viewAngle = 60f; // Половина угла обзора
    public LayerMask obstacleMask; // Слой стен

    [Header("Атака")]
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;
    private float nextAttackTime = 0f;

    [Header("Агр")]
    private bool isAggro = false;
    private bool isDead = false;

    private EnemyHealth health;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        health = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        if (isDead) return;
        if (health != null && health.IsDead()) 
        {
            isDead = true;
            return;
        }

        if (player == null) return;

        // Проверка видимости (если ещё не агр)
        if (!isAggro && CanSeePlayer())
        {
            isAggro = true;
            Debug.Log($"[{gameObject.name}] Враг увидел игрока!");
        }

        if (isAggro)
        {
            MoveTowardsPlayer();
            TryAttack();
        }
    }

    bool CanSeePlayer()
    {
        Vector3 dirToPlayer = player.position - transform.position;
        float distance = dirToPlayer.magnitude;

        if (distance > viewDistance) return false;

        // Проверка угла
        float angle = Vector3.Angle(transform.forward, dirToPlayer);
        if (angle > viewAngle) return false;

        // Проверка стен
        if (Physics.Raycast(transform.position + Vector3.up, dirToPlayer.normalized, distance, obstacleMask))
            return false;

        return true;
    }

    void MoveTowardsPlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        float distance = dir.magnitude;

        if (distance > stoppingDistance)
        {
            // Двигаемся к игроку
            transform.position += dir.normalized * moveSpeed * Time.deltaTime;

            // Поворачиваемся к игроку
            if (dir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 5f);
            }
        }
    }

    void TryAttack()
    {
        if (Time.time < nextAttackTime) return;

        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        float distance = dir.magnitude;

        if (distance <= stoppingDistance)
        {
            // Атака: наносим урон игроку (нужно, чтобы у игрока был скрипт PlayerHealth)
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }

            nextAttackTime = Time.time + attackCooldown;
            Debug.Log($"[{gameObject.name}] Атакует игрока на {attackDamage} урона!");
        }
    }

    // Вызывается из EnemyHealth при получении урона
    public void OnDamaged()
    {
        if (!isAggro)
        {
            isAggro = true;
            Debug.Log($"[{gameObject.name}] Враг агрится от урона!");
        }
    }
}