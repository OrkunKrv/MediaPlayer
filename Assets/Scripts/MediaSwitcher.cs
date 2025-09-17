using UnityEngine;
using UnityEngine.Experimental.Video;
using UnityEngine.UI;
using UnityEngine.Video;

public class MediaSwitcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VideoPlayer videoPlayer;     
    [SerializeField] private GameObject videoObject;      
    [SerializeField] private RawImage videoRawImage;      
    [SerializeField] private AudioSource audioSource;     
    [SerializeField] private MediaTimeDisplay mediaTimeDisplay;
    [SerializeField] VideoProgressBar videoProgressBar;

    [Header("UI")]
    [SerializeField] private PlayPauseButton playPauseButton;
    
    public void PlayMp3()
    {   
        if (videoPlayer != null && videoPlayer.isPlaying)
            videoPlayer.Stop();

        if (videoObject != null)
            videoObject.SetActive(false);

       
        if (videoPlayer != null && videoPlayer.targetTexture != null)
        {
            RenderTexture rt = videoPlayer.targetTexture;
            RenderTexture.active = rt;
            GL.Clear(true, true, Color.clear);
            RenderTexture.active = null;
        }

       
        if (videoRawImage != null)
        {
            videoRawImage.texture = null;
            videoRawImage.enabled = false;
        }

       
        if (audioSource != null)
        {
            audioSource.gameObject.SetActive(true);
            audioSource.Play();
        }
        if (playPauseButton != null)
            playPauseButton.SetVideoMode(false);

        if (mediaTimeDisplay != null)
            mediaTimeDisplay.SetAudioMode();
        videoProgressBar.enabled = false;
    }
   
    public void PlayMp4()
    {     

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        if (audioSource != null)
            audioSource.gameObject.SetActive(false);

        
        if (videoObject != null)
            videoObject.SetActive(true);

        if (videoRawImage != null)
        {
            videoRawImage.enabled = true;
            videoRawImage.texture = videoPlayer.targetTexture;
        }

        if (videoPlayer != null)
            videoPlayer.Play();

        if (playPauseButton != null)
            playPauseButton.SetVideoMode(true);

        if (mediaTimeDisplay != null)
            mediaTimeDisplay.SetVideoMode();
        videoProgressBar.enabled = true;
    }
}


