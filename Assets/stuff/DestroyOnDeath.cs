using UnityEngine;

public class DestroyOnDeath : MonoBehaviour
{
    [Header("Object to Destroy")]
    [SerializeField] private GameObject objectToDestroy; // Drag object here! ⭐
    
    [Header("Destroy Settings")]
    [SerializeField] private float destroyDelay = 2f;
    [SerializeField] private bool destroyImmediately = false;
    
    private Health health;
    private bool hasBeenDestroyed = false;
    
    private void Awake()
    {
        health = GetComponent<Health>();
        
        // If no object assigned, destroy this object by default
        if (objectToDestroy == null)
        {
            objectToDestroy = gameObject;
        }
    }
    
    private void Update()
    {
        // Check if dead
        if (health != null && health.currentHealth <= 0 && !hasBeenDestroyed)
        {
            DestroyObject();
        }
    }
    
    private void DestroyObject()
    {
        hasBeenDestroyed = true;
        
        if (objectToDestroy == null)
        {
            Debug.LogWarning("No object assigned to destroy!");
            return;
        }
        
        if (destroyImmediately)
        {
            Destroy(objectToDestroy); // Instant! 💥
        }
        else
        {
            Destroy(objectToDestroy, destroyDelay); // After delay ⏱️
        }
    }
}