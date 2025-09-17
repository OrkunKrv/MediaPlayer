using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Sprites;
using UnityEngine.UI;

public class PlayPauseButton : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private AudioSource audioSource; 

    [Header("Button")]
    [SerializeField] private Button button;

    [Header("Sprites")]
    [SerializeField] private Sprite playSprite;
    [SerializeField] private Sprite pauseSprite;

    private bool isVideoMode = true; 

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();
    }

    public void SetVideoMode(bool active)
    {
        isVideoMode = active; 
    }

    public void ChargePlayPause()
    {
        if (isVideoMode) 
        {
            if (!videoPlayer.isPlaying)
            {
                videoPlayer.Play();
                button.image.sprite = pauseSprite;
            }
            else
            {
                videoPlayer.Pause();
                button.image.sprite = playSprite;
            }
        }
        else 
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
                button.image.sprite = pauseSprite;
            }
            else
            {
                audioSource.Pause();
                button.image.sprite = playSprite;
            }
        }
    }
}
