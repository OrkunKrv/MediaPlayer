using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class MediaController : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;     
    [SerializeField] private VideoPlayer videoPlayer;    

    public bool playAudio = true;       

    public void PlayPause()
    {
        if (playAudio)
        {
            
            if (audioSource == null) return;

            if (audioSource.isPlaying)
                audioSource.Pause();
            else
                audioSource.Play();
        }
        else
        {
            if (videoPlayer == null) return;

            if (videoPlayer.isPlaying)
                videoPlayer.Pause();
            else
                videoPlayer.Play();
        }
    }

    public void Stop()
    {
        if (playAudio && audioSource != null)
        {
            audioSource.Stop();
        }
        else if (!playAudio && videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.time = 0;
        }
    }

    public void SetModeAudio() => playAudio = true;
    public void SetModeVideo() => playAudio = false;
}
