using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DimensionalDrift : MonoBehaviour
{
    [Header("Drift Settings")]
    [SerializeField] private KeyCode driftKey = KeyCode.E;
    [SerializeField] private float driftDuration = 5f;
    [SerializeField] private float driftCooldown = 10f;
    
    [Header("Visual Effects")]
    [SerializeField] private float darkenAmount = 0.3f; // How much darker (0-1)
    [SerializeField] private SpriteRenderer characterSprite;
    
    [Header("Health Drain")]
    [SerializeField] private float healthDrainPerSecond = 5f;
    [SerializeField] private Health playerHealth; // Reference to your health script
    
    [Header("Platform Management")]
    [SerializeField] private GameObject[] dimensionalPlatforms; // Platforms visible only in drift
    
    [Header("Enemy Spawning")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float enemySpawnInterval = 2f;
    [SerializeField] private int maxEnemiesPerDrift = 5;
    
    [Header("Audio (Optional)")]
    [SerializeField] private AudioClip driftStartSound;
    [SerializeField] private AudioClip driftEndSound;
    [SerializeField] private AudioSource audioSource;
    
    // State tracking
    private bool isDrifting = false;
    private bool canDrift = true;
    private Color originalColor;
    private Color driftColor;
    private Coroutine driftCoroutine;
    private Coroutine enemySpawnCoroutine;
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    
    void Start()
    {
        // Store original sprite color
        if (characterSprite != null)
        {
            originalColor = characterSprite.color;
            driftColor = new Color(
                originalColor.r * (1 - darkenAmount),
                originalColor.g * (1 - darkenAmount),
                originalColor.b * (1 - darkenAmount),
                originalColor.a
            );
        }
        
        // Ensure dimensional platforms are hidden at start
        SetPlatformsActive(false);
        
        // Get audio source if not assigned
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }
    
    void Update()
    {
        // Check for drift activation
        if (Input.GetKeyDown(driftKey) && canDrift && !isDrifting)
        {
            StartDrift();
        }
    }
    
    void StartDrift()
    {
        if (driftCoroutine != null)
        {
            StopCoroutine(driftCoroutine);
        }
        
        driftCoroutine = StartCoroutine(DriftSequence());
    }
    
    IEnumerator DriftSequence()
    {
        isDrifting = true;
        canDrift = false;
        
        // Play start sound
        if (audioSource != null && driftStartSound != null)
        {
            audioSource.PlayOneShot(driftStartSound);
        }
        
        // Visual transition to darker color
        StartCoroutine(TransitionColor(originalColor, driftColor, 0.5f));
        
        // Show dimensional platforms
        SetPlatformsActive(true);
        
        // Start spawning enemies
        enemySpawnCoroutine = StartCoroutine(SpawnEnemiesRoutine());
        
        // Health drain over time
        float elapsed = 0f;
        while (elapsed < driftDuration)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeSilentDamage(healthDrainPerSecond * Time.deltaTime);
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // End drift
        EndDrift();
    }
    
    void EndDrift()
    {
        isDrifting = false;
        
        // Stop enemy spawning
        if (enemySpawnCoroutine != null)
        {
            StopCoroutine(enemySpawnCoroutine);
        }
        
        // Play end sound
        if (audioSource != null && driftEndSound != null)
        {
            audioSource.PlayOneShot(driftEndSound);
        }
        
        // Visual transition back to original color
        StartCoroutine(TransitionColor(driftColor, originalColor, 0.5f));
        
        // Hide dimensional platforms
        SetPlatformsActive(false);
        
        // Clean up spawned enemies (optional - you can keep them alive)
        CleanupEnemies();
        
        // Start cooldown
        StartCoroutine(CooldownRoutine());
    }
    
    IEnumerator TransitionColor(Color from, Color to, float duration)
    {
        if (characterSprite == null) yield break;
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            characterSprite.color = Color.Lerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        characterSprite.color = to;
    }
    
    void SetPlatformsActive(bool active)
    {
        foreach (GameObject platform in dimensionalPlatforms)
        {
            if (platform != null)
            {
                platform.SetActive(active);
            }
        }
    }
    
    IEnumerator SpawnEnemiesRoutine()
    {
        int enemiesSpawned = 0;
        
        while (enemiesSpawned < maxEnemiesPerDrift && isDrifting)
        {
            SpawnEnemy();
            enemiesSpawned++;
            yield return new WaitForSeconds(enemySpawnInterval);
        }
    }
    
    /*void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0) return;
        
        // Random enemy and spawn point
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        
        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        spawnedEnemies.Add(enemy);
    }*/

    void SpawnEnemy()
{
    if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
    {
        Debug.LogError("❌ No enemy prefabs or spawn points assigned!");
        return;
    }
    
    // Random enemy and spawn point
    GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
    Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
    
    // Spawn with correct Z position (same as player)
    Vector3 spawnPosition = new Vector3(
        spawnPoint.position.x, 
        spawnPoint.position.y, 
        0f  // Set Z to 0 so enemy is visible in camera
    );
    
    GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    spawnedEnemies.Add(enemy);
    
    Debug.Log("✅ Enemy spawned at: " + spawnPosition);
}
    
    void CleanupEnemies()
    {
        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        spawnedEnemies.Clear();
    }
    
    IEnumerator CooldownRoutine()
    {
        yield return new WaitForSeconds(driftCooldown);
        canDrift = true;
    }
    
    // Public methods for UI/debugging
    public bool IsDrifting() => isDrifting;
    public bool CanDrift() => canDrift;
    public float GetCooldownRemaining()
    {
        return canDrift ? 0f : driftCooldown; // You can make this more precise if needed
    }
}