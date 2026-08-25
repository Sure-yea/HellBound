using UnityEngine;

public class PlayerAudioManager : MonoBehaviour
{
    [Header("Movement Sounds")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip doubleJumpSound;
    [SerializeField] private AudioClip landSound;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private AudioClip dashSound;
    
    [Header("Combat Sounds")]
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip hitEnemySound;
    [SerializeField] private AudioClip deflectSound;
    
    [Header("Damage Sounds")]
    [SerializeField] private AudioClip takeDamageSound;
    [SerializeField] private AudioClip deathSound;
    
    [Header("Special Sounds")]
    [SerializeField] private AudioClip dimensionalDriftStartSound;
    [SerializeField] private AudioClip dimensionalDriftEndSound;
    [SerializeField] private AudioClip checkpointSound;
    [SerializeField] private AudioClip healthPickupSound;
    
    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float defaultVolume = 1f;
    
    private void Awake()
    {
        // Get or add AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
    }
    
    // Safe play method - doesn't error if sound is null!
    private void PlaySound(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, defaultVolume * volumeMultiplier);
        }
    }
    
    // Public methods to call from other scripts
    public void PlayJump() => PlaySound(jumpSound);
    public void PlayDoubleJump() => PlaySound(doubleJumpSound);
    public void PlayLand() => PlaySound(landSound);
    public void PlayFootstep() => PlaySound(footstepSound, 0.5f);
    public void PlayDash() => PlaySound(dashSound);
    
    public void PlayAttack() => PlaySound(attackSound);
    public void PlayHitEnemy() => PlaySound(hitEnemySound);
    public void PlayDeflect() => PlaySound(deflectSound);
    
    public void PlayTakeDamage() => PlaySound(takeDamageSound);
    public void PlayDeath() => PlaySound(deathSound);
    
    public void PlayDriftStart() => PlaySound(dimensionalDriftStartSound);
    public void PlayDriftEnd() => PlaySound(dimensionalDriftEndSound);
    public void PlayCheckpoint() => PlaySound(checkpointSound);
    public void PlayHealthPickup() => PlaySound(healthPickupSound);
}