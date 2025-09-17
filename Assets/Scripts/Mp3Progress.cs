using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Mp3Progress : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Image progressFill; 
    [SerializeField] private RectTransform progressArea; 

    void Update()
    {
        if (audioSource.clip != null)
        {
            float progress = audioSource.time / audioSource.clip.length;
            progressFill.fillAmount = progress; 
            Debug.Log("Progress: " + progress + " / FillAmount: " + progressFill.fillAmount);
        }
        if (audioSource != null && audioSource.clip != null && audioSource.isPlaying)
        {
            float progress = audioSource.time / audioSource.clip.length;
            progressFill.fillAmount = progress;
        }
    }

    public void OnPointerDown(PointerEventData eventData) => Seek(eventData);
    public void OnDrag(PointerEventData eventData) => Seek(eventData);

    private void Seek(PointerEventData eventData)
    {
        if (audioSource.clip == null) return;

        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(progressArea, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            float width = progressArea.rect.width;
            float normalized = Mathf.Clamp01((localPoint.x - progressArea.rect.x) / width);

            audioSource.time = normalized * audioSource.clip.length;
            progressFill.fillAmount = normalized;
        }
    }
}
