using UnityEngine;

public class InstantDeathTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(9999f); // Instant death! 💀
                Debug.Log("Player died from trigger!");
            }
        }
    }
}