/*using UnityEngine;

public class PlayerMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Transform attackPoint; // Create an empty GameObject as child of player
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private KeyCode attackKey = KeyCode.K;
    [SerializeField] private float attackCooldown = 0.62f; 

    [Header("Audio")]
    [SerializeField] private AudioClip Attack1;
    
    private Animator anim;
    private float cooldownTimer = 0f;
    
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        cooldownTimer -= Time.deltaTime; 
        
        if (Input.GetKeyDown(attackKey) && cooldownTimer <= 0f) 
        {
            Attack();
            cooldownTimer = attackCooldown; 
        }
    }
    
    void Attack()
    {
        SoundManager.instance.PlaySound(Attack1);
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
*/
using System.Collections;
using UnityEngine;

public class PlayerMeleeAttack : MonoBehaviour
{
    [SerializeField] private AudioClip attackSound;
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private KeyCode attackKey = KeyCode.K;
    [SerializeField] private float attackCooldown = 0f;
    
    [Header("Knockback & Stun")]
    [SerializeField] private float enemyKnockbackForce = 8f;
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float stunDuration = 0.3f;
    
    private Animator anim;
    private float cooldownTimer = 0f;
    
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        cooldownTimer -= Time.deltaTime;
        
        if (Input.GetKeyDown(attackKey) && cooldownTimer <= 0f)
        {
            Attack();
            cooldownTimer = attackCooldown;
        }
    }
    
    void Attack()
    {
        AudioSource.PlayClipAtPoint(attackSound, transform.position);
        // Play attack animation
        if (anim != null)
        {
            anim.SetTrigger("Attack");
        }
        
        // Detect enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        
        // Damage them
        foreach (Collider2D enemy in hitEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                
                // KNOCKBACK! 💥
                ApplyEnemyKnockback(enemy.gameObject);
                
                // STUN! ⚡
                StunEnemy(enemy.gameObject);
                
                Debug.Log("Hit enemy! Remaining health: " + enemyHealth.currentHealth);
            }
        }
    }
    
    // KNOCKBACK METHOD FOR DYNAMIC! 💥
    void ApplyEnemyKnockback(GameObject enemy)
    {
        Debug.Log("KNOCKBACK CALLED ON: " + enemy.name); // ADD THIS! 🔍
        Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
        if (enemyRb != null)
        {
            // Calculate direction from player to enemy
            Vector2 direction = (enemy.transform.position - transform.position).normalized;
            
            // Apply instant force
            Vector2 knockback = new Vector2(direction.x * enemyKnockbackForce, 0f);
            enemyRb.AddForce(knockback, ForceMode2D.Impulse);
            
            // Stop the force after duration
            StartCoroutine(StopKnockback(enemyRb));
        }
    }
    
    // STOP KNOCKBACK AFTER TIME! 🔥
    IEnumerator StopKnockback(Rigidbody2D rb)
    {
        yield return new WaitForSeconds(knockbackDuration);
        
        // Stop horizontal movement
        if (rb != null)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
    }
    
    // STUN METHOD! ⚡
    void StunEnemy(GameObject enemy)
    {
        // Disable enemy AI scripts temporarily
        EnemyPatrol patrol = enemy.GetComponentInParent<EnemyPatrol>();
        MeleeEnemy melee = enemy.GetComponent<MeleeEnemy>();
        RangedEnemy ranged = enemy.GetComponent<RangedEnemy>();
        Enemy_Sideways sideways = enemy.GetComponent<Enemy_Sideways>();
        
        if (patrol != null) StartCoroutine(DisableTemporarily(patrol));
        if (melee != null) StartCoroutine(DisableTemporarily(melee));
        if (ranged != null) StartCoroutine(DisableTemporarily(ranged));
        if (sideways != null) StartCoroutine(DisableTemporarily(sideways));
    }
    
    // DISABLE SCRIPT TEMPORARILY! ⚡
    IEnumerator DisableTemporarily(Behaviour script)
    {
        script.enabled = false;
        yield return new WaitForSeconds(stunDuration);
        if (script != null)
            script.enabled = true;
    }
    
    // Visualize attack range in editor
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }


}