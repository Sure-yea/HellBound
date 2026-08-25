/*using UnityEngine;
using UnityEngine.Video;

public class SimpleVideoTrigger : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private bool playOnce = true; // Only trigger once?
    
    private bool hasPlayed = false;
    
    private void Start()
    {
        // Subscribe to video finished event
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playOnce && hasPlayed) return; // Already played
        
        if (collision.CompareTag("Player") && videoPlayer != null)
        {
            Debug.Log("Playing video!");
            videoPlayer.Play();
            hasPlayed = true;
        }
    }
    
    // Called when video finishes! ⭐
    private void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video finished! Stopping...");
        videoPlayer.Stop(); // Stop the video
    }
    
    private void OnDestroy()
    {
        // Unsubscribe when destroyed
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}*/

using UnityEngine;
using UnityEngine.Video;

public class SimpleVideoTrigger : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private bool playOnce = true;
    
    private bool hasPlayed = false;
    private bool isPlaying = false;
    
    private void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }
    
    private void Update()
    {
        // Press ESC to skip video! ⭐
        if (isPlaying && Input.GetKeyDown(KeyCode.Escape))
        {
            StopVideo();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playOnce && hasPlayed) return;
        
        if (collision.CompareTag("Player") && videoPlayer != null)
        {
            Debug.Log("Playing video!");
            videoPlayer.Play();
            isPlaying = true;
            hasPlayed = true;
        }
    }
    
    private void OnVideoFinished(VideoPlayer vp)
    {
        StopVideo();
    }
    
    private void StopVideo()
    {
        Debug.Log("Video stopped!");
        videoPlayer.Stop();
        isPlaying = false;
    }
    
    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}