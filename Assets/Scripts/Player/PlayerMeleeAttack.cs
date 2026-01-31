using UnityEngine;

public class PlayerMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Transform attackPoint; // Create an empty GameObject as child of player
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private KeyCode attackKey = KeyCode.K;
    
    private Animator anim;
    
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(attackKey))
        {
            Attack();
        }
    }
    
    void Attack()
    {
        // Play attack animation
        if (anim != null)
        {
            anim.SetTrigger("Attack");
        }
        
        // Detect enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        
        // Damage them using YOUR Health script
        foreach (Collider2D enemy in hitEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log("Hit enemy! Remaining health: " + enemyHealth.currentHealth);
            }
        }
    }
    
    // Visualize attack range in editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}