using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class MuteButton : MonoBehaviour
{
    private Sprite soundOn;
    [Header("UI")]
    [SerializeField] private Sprite soundOff;
    [SerializeField] private Button button;
    private bool isOn = true;
    [Header("References")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource videoAudioSource;
    void Start()
    {
        soundOn = button.image.sprite;
    }

    public void Mute()
    {
        if (isOn)
        {
            button.image.sprite = soundOff;
            isOn = false;
            audioSource.mute = true;
            videoAudioSource.mute = true;
        }
        else
        {
            button.image.sprite = soundOn;
            isOn = true;
            audioSource.mute = false;
            videoAudioSource.mute = false;
        }
    }
}
