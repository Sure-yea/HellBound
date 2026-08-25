
using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{

    [Header("Health")]
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;
    private SpriteRenderer spriteRend;
    private Coroutine invulnerabilityCoroutine;

    [Header("Components")]
    [SerializeField] private Behaviour[] components;
    private bool invulnerable;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    

    public void TakeDamage(float _damage)
    {
        if (invulnerable || dead) return;

        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            if (anim != null)
                anim.SetTrigger("Hurt");

            // Stop old coroutine if running! 🔥
            if (invulnerabilityCoroutine != null)
            {
                StopCoroutine(invulnerabilityCoroutine);
            }

            invulnerabilityCoroutine = StartCoroutine(Invunerability());
        }
        else
        {
            Die();
        }
    }

    public void TakeSilentDamage(float _damage)
    {
        if (dead) return;
        
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /*private void Die()
    {
        if (dead) return;
        
        dead = true;
    
        if (anim != null)
            anim.SetTrigger("Death");
    
        // Disable all components
        foreach (Behaviour component in components)
        {
            if (component != null)
                component.enabled = false;
        }
    
        // Check if this is player or enemy
        if (GetComponent<PlayerMovement>() != null)
        {
            // This is the PLAYER - keep collider ON, freeze the body! 🎯
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero; // Stop moving
                rb.gravityScale = 0; // Turn off gravity
                rb.bodyType = RigidbodyType2D.Static; // Make it static (won't fall)
            }
        }
        else
        {
            // This is an ENEMY - disable collider and destroy
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
                col.enabled = false;
                
            Destroy(gameObject, 2f);
        }
    }

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }

    private IEnumerator Invunerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(8, 9, true);
        
        for (int i = 0; i < numberOfFlashes; i++)
        {
            if (spriteRend != null && !dead)
            {
                spriteRend.color = new Color(1, 0, 0, 0.5f);
                yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            }
            
            if (spriteRend != null && !dead)
            {
                spriteRend.color = Color.white;
                yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            }
        }
        
        Physics2D.IgnoreLayerCollision(8, 9, false);
        invulnerable = false;
    }


/*public void Respawn()
    {
        AddHealth(startingHealth);
        anim.ResetTrigger("Death");
        anim.Play("Idle");
        StartCoroutine(Invunerability());

        //Activate all attached component classes
        foreach (Behaviour component in components)
            component.enabled = true;
    }

}
*/
public void AddHealth(float _value)
{
    currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
}
private IEnumerator Invunerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(8, 9, true);
        
        for (int i = 0; i < numberOfFlashes; i++)
        {
            if (spriteRend != null && !dead)
            {
                spriteRend.color = new Color(1, 0, 0, 0.5f);
                yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            }
            
            if (spriteRend != null && !dead)
            {
                spriteRend.color = Color.white;
                yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            }
        }
        
        Physics2D.IgnoreLayerCollision(8, 9, false);
        invulnerable = false;
    }
private void Die()
{
    
    if (dead) return;
    
    dead = true;

    // STOP ALL MOVEMENT IMMEDIATELY!
    Rigidbody2D rb = GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Static;
    }

    // Trigger death animation
    if (anim != null)
        anim.SetTrigger("Death");

    // Disable all AI scripts
    foreach (Behaviour component in components)
    {
        if (component != null)
            component.enabled = false;
    }
    
    // Force disable patrol if it exists
    EnemyPatrol patrol = GetComponentInParent<EnemyPatrol>();
    if (patrol != null)
        patrol.enabled = false;
    
    // Force disable all enemy types
    MeleeEnemy melee = GetComponent<MeleeEnemy>();
    if (melee != null)
        melee.enabled = false;
    
    RangedEnemy ranged = GetComponent<RangedEnemy>();
    if (ranged != null)
        ranged.enabled = false;
    
    Enemy_Sideways sideways = GetComponent<Enemy_Sideways>();
    if (sideways != null)
        sideways.enabled = false;

    // Disable collider
    Collider2D col = GetComponent<Collider2D>();
    if (col != null)
        col.enabled = false;

    // Check if this is player or enemy
    if (GetComponent<PlayerMovement>() != null)
    {
        // This is the player - RESPAWN after delay! 🔄
        StartCoroutine(RespawnAfterDelay(2f));
    }
    else
    {
        // This is an enemy - destroy after animation
        Destroy(gameObject, 2f);
    }
}

// Add this new coroutine method right after Die()!
private IEnumerator RespawnAfterDelay(float delay)
{
    yield return new WaitForSeconds(delay);
    
    dead = false; // Reset dead flag!
    
    PlayerRespawn respawn = GetComponent<PlayerRespawn>();
    if (respawn != null)
    {
        respawn.Respawn();
    }
}
public void Respawn()
{
    dead = false; // Add this! 🔄
    currentHealth = startingHealth; // Use this instead of AddHealth
    
    if (anim != null)
    {
        anim.ResetTrigger("Death");
        anim.Play("Idle");
    }
    
    StartCoroutine(Invunerability());

    // Re-enable rigidbody! 🔄
    Rigidbody2D rb = GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.velocity = Vector2.zero;
    }

    // Activate all attached component classes
    foreach (Behaviour component in components)
    {
        if (component != null)
            component.enabled = true;
    }
}
}

