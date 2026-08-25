using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private AudioClip checkpoint;
    private Transform currentCheckpoint;
    private Health playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
    }

    public void Respawn()
    {
        // Check if checkpoint exists!
        if (currentCheckpoint == null)
        {
            Debug.LogWarning("No checkpoint set! Player can't respawn.");
            return;
        }
        
        playerHealth.Respawn(); //Restore player health and reset animation
        transform.position = currentCheckpoint.position; //Move player to checkpoint location

        //Move the camera to the checkpoint's room
        //Camera.main.GetComponent<CameraController>().MoveToNewRoom(currentCheckpoint.parent);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Checkpoint")
        {
            currentCheckpoint = collision.transform;
            
            // Check if SoundManager exists before using it!
            if (SoundManager.instance != null && checkpoint != null)
            {
                SoundManager.instance.PlaySound(checkpoint);
            }
            
            collision.GetComponent<Collider2D>().enabled = false;
            
            Animator checkpointAnim = collision.GetComponent<Animator>();
            if (checkpointAnim != null)
            {
                checkpointAnim.SetTrigger("appear");
            }
        }
    }
    
    // REMOVED AddHealth - it belongs in Health.cs, not here! ❌
}