using UnityEngine;
using UnityEngine.Video;

public class VideoTrigger : MonoBehaviour
{
    [Header("Video Settings")]
    [SerializeField] private VideoPlayer videoPlayer; // Drag VideoPlayer here! ⭐
    [SerializeField] private GameObject videoCanvas; // Optional: Canvas with video ⭐
    [SerializeField] private bool playOnce = true; // Only play once?
    [SerializeField] private bool pauseGameDuringVideo = true; // Freeze game?
    
    private bool hasPlayed = false;
    
    private void Start()
    {
        // Hide video at start
        if (videoCanvas != null)
        {
            videoCanvas.SetActive(false);
        }
        
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (playOnce && hasPlayed) return; // Already played
            
            PlayVideo();
            hasPlayed = true;
        }
    }
    
    private void PlayVideo()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("No VideoPlayer assigned!");
            return;
        }
        
        // Show video canvas
        if (videoCanvas != null)
        {
            videoCanvas.SetActive(true);
        }
        
        // Pause game if enabled
        if (pauseGameDuringVideo)
        {
            Time.timeScale = 0f;
        }
        
        // Play video
        videoPlayer.Play();
        
        // Subscribe to video end event
        videoPlayer.loopPointReached += OnVideoFinished;
    }
    
    private void OnVideoFinished(VideoPlayer vp)
    {
        // Hide video
        if (videoCanvas != null)
        {
            videoCanvas.SetActive(false);
        }
        
        // Resume game
        if (pauseGameDuringVideo)
        {
            Time.timeScale = 1f;
        }
        
        // Unsubscribe
        videoPlayer.loopPointReached -= OnVideoFinished;
        
        Debug.Log("Video finished!");
    }
    
    // Optional: Skip video with key press
    private void Update()
    {
        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
            {
                SkipVideo();
            }
        }
    }
    
    private void SkipVideo()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
        
        OnVideoFinished(videoPlayer);
    }
}