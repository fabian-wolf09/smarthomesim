using UnityEngine;
using UnityEngine.EventSystems;

public class AutoHidePopup : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Tooltip("Sekunden bis das Popup ohne Interaktion wieder verschwindet")]
    [SerializeField] private float hideDelay = 2f;

    private float timer;
    private bool isDragging;
    private bool isPointerOver;

    public bool IsVisible => gameObject.activeSelf;
    public bool IsDragging => isDragging;

    private void Update()
    {
        if (isDragging || isPointerOver) return;

        timer -= Time.unscaledDeltaTime;
        if (timer <= 0f)
        {
            Hide();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        ResetTimer();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        isDragging = false;
        isPointerOver = false;
    }

    public void Toggle()
    {
        if (IsVisible) Hide();
        else Show();
    }

    public void ResetTimer()
    {
        timer = hideDelay;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        ResetTimer();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        ResetTimer();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        ResetTimer();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        ResetTimer();
    }
}
