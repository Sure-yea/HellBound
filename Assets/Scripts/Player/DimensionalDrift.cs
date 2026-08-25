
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
    [SerializeField] private float darkenAmount = 0.3f;
    [SerializeField] private SpriteRenderer characterSprite;
    //[SerializeField] private VignetteEffect vignetteEffect;
    
    [Header("Health Drain")]
    [SerializeField] private float healthDrainPerSecond = 5f;
    [SerializeField] private Health playerHealth;
    
    [Header("Platform Management")]
    [SerializeField] private GameObject[] dimensionalPlatforms; // Visible only in drift (underworld)
    [SerializeField] private GameObject[] overworldObjects; // Visible only in overworld! ⭐
    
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
        
        // Ensure overworld objects are visible at start! ⭐
        SetOverworldObjectsActive(true);
        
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
        AudioSource.PlayClipAtPoint(driftStartSound, transform.position);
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
        
        // Show dimensional platforms (underworld)
        SetPlatformsActive(true);
        
        // Hide overworld objects! 👻
        SetOverworldObjectsActive(false);
        
        // Show vignette
        // if (vignetteEffect != null)
        // {
            // vignetteEffect.ShowVignette();
        // }
        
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
        AudioSource.PlayClipAtPoint(driftEndSound, transform.position);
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
        
        // Show overworld objects again! 🌍
        SetOverworldObjectsActive(true);
        
        // Hide vignette
        // if (vignetteEffect != null)
        // {
            // vignetteEffect.HideVignette();
        // }
        
        // Clean up spawned enemies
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
    
    // NEW METHOD! ⭐
    void SetOverworldObjectsActive(bool active)
    {
        foreach (GameObject obj in overworldObjects)
        {
            if (obj != null)
            {
                obj.SetActive(active);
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
    
    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogError("❌ No enemy prefabs or spawn points assigned!");
            return;
        }
        
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        
        Vector3 spawnPosition = new Vector3(
            spawnPoint.position.x, 
            spawnPoint.position.y, 
            0f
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
        return canDrift ? 0f : driftCooldown;
    }
}