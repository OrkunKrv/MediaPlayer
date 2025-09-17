using UnityEngine;
using UnityEngine.Video;
using TMPro;

public class MediaTimeDisplay : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;
    public VideoPlayer videoPlayer;
    public TextMeshProUGUI timeText;

    private bool isAudioMode = false;
    private bool hasMedia = false;
    private double videoDuration = 0;

    void Start()
    {
        ResetDisplay();

        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted += OnVideoPrepared;
        }
    }

    void Update()
    {
        if (timeText == null) return;

        if (!hasMedia)
        {
            ResetDisplay();
            return;
        }

        if (isAudioMode) 
        {
            if (audioSource != null && audioSource.clip != null)
            {
                double currentTime = audioSource.time;
                double totalTime = audioSource.clip.length;
                timeText.text = FormatTime(currentTime) + " / " + FormatTime(totalTime);
            }
            else
            {
                ResetDisplay();
            }
        }
        else 
        {
            if (videoPlayer != null && videoPlayer.clip != null && videoDuration > 0)
            {
                double currentTime = videoPlayer.time;
                timeText.text = FormatTime(currentTime) + " / " + FormatTime(videoDuration);
            }
            else
            {
                ResetDisplay();
            }
        }
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        videoDuration = vp.length; 
        hasMedia = true;
    }

    string FormatTime(double timeInSeconds)
    {
        int minutes = Mathf.FloorToInt((float)timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt((float)timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void ResetDisplay()
    {
        if (timeText != null)
            timeText.text = "00:00 / 00:00";
    }

    public void SetAudioMode()
    {
        isAudioMode = true;
        hasMedia = true;
    }

    public void SetVideoMode()
    {
        isAudioMode = false;
    }

    public void ClearMedia()
    {
        hasMedia = false;
        ResetDisplay();
    }
}
