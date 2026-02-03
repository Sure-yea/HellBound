using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] protected float damage;
    [SerializeField] protected float knockbackForce = 10f;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            // Check if player is dashing
            PlayerMovement playerMovement = collision.GetComponent<PlayerMovement>();
            if (playerMovement != null && playerMovement.IsDashing())
            {
                // Player is dashing - NO DAMAGE! 🔥
                return;
            }
            
            // Player is NOT dashing - TAKE DAMAGE AND KNOCKBACK!
            collision.GetComponent<Health>().TakeDamage(damage);
            ApplyKnockback(collision.gameObject);
        }
    }
    
    // KNOCKBACK METHOD! 💥
    private void ApplyKnockback(GameObject player)
    {
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            // Calculate direction from enemy to player
            Vector2 direction = (player.transform.position - transform.position).normalized;
            
            // Apply knockback force
            playerRb.velocity = new Vector2(direction.x * knockbackForce, knockbackForce * 0.5f);
        }
    }
}