using UnityEngine;

public class BreakableRock : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If hit by player attack, destroy immediately
        if (collision.CompareTag("PlayerAttack"))
        {
            Destroy(gameObject);
        }
    }
}