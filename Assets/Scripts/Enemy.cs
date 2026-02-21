using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [HideInInspector] public EnemySpawner spawner;

    [Header("Stats")]
    public int health = 20;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private EnemyHealthBar healthBar; 
    [SerializeField] private int maxHealth = 20; 
    private int currentHealth;

    Animator animator; 


    private float cooldownTimer = 0f;

    private Transform player;
    private PlayerHealth playerHealth;

    private void Start()
    {
        // Find player
        player = GameObject.FindWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        currentHealth = maxHealth; 
        healthBar.SetHealth(1f);
    }

    private void Update()
{
    
    if (player == null)
        return;

    cooldownTimer -= Time.deltaTime;

    float distance = Vector3.Distance(transform.position, player.position);

    if (distance <= attackRange && cooldownTimer <= 0f)
    {
        AttackPlayer();
        cooldownTimer = attackCooldown;
    }
}


    private void AttackPlayer()
    {
        animator.SetTrigger("Attack");
        Debug.Log("Enemy attacks player!");

        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            if (spawner != null)
                spawner.OnEnemyKilled();

            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize attack range in editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
