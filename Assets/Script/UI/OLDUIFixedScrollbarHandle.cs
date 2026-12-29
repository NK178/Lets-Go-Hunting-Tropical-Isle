
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 
/// Custom scoll bar that handle does not resize
/// usually in unity scoll bar, handle will auto resize based on content size 
/// 
/// 
/// </summary>

public class OLDUIFixedScrollbarHandle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform dummyHandleRect;
    [SerializeField] private RectTransform visualHandleRect;

    [Header("Handle Size Settings")]
    [Range(0.05f, 1f)]
    [SerializeField] private float fixedHandleHeightPercent = 0.2f; // 20% of the container height

    private Scrollbar scrollbar;
    private RectTransform slidingAreaRect;

    void Awake()
    {
        scrollbar = GetComponent<Scrollbar>();

        // Grab the sliding area parent automatically
        if (dummyHandleRect != null)
        {
            slidingAreaRect = dummyHandleRect.parent as RectTransform;
        }
    }

    void Start()
    {
        // Automatically assign the dummy handle if it was left blank in the inspector
        if (dummyHandleRect == null && scrollbar.handleRect != null)
        {
            dummyHandleRect = scrollbar.handleRect;
            slidingAreaRect = dummyHandleRect.parent as RectTransform;
        }
    }

    void LateUpdate()
    {
        if (dummyHandleRect == null || visualHandleRect == null || slidingAreaRect == null)
            return;

        // 1. Calculate the exact pixel height our visual handle SHOULD be
        float totalTrackHeight = slidingAreaRect.rect.height;
        float desiredHeight = totalTrackHeight * fixedHandleHeightPercent;

        // Set our custom size without touching the width
        visualHandleRect.sizeDelta = new Vector2(visualHandleRect.sizeDelta.x, desiredHeight);

        // 2. Track the physical position of the dummy handle smoothly
        // We match the center pivot point of the dummy handle controlled by Unity
        Vector2 targetPosition = dummyHandleRect.anchoredPosition;

        // Because the dummy changes size, its center point shifts slightly.
        // We offset it so our fixed handle stays perfectly centered on where the click tracker is.
        float currentScrollValue = scrollbar.value; // 0 (bottom) to 1 (top)
        float maxOffset = (totalTrackHeight - desiredHeight) * 0.5f;

        // Interpolate the position naturally based on the scroll value
        targetPosition.y = Mathf.Lerp(-maxOffset, maxOffset, currentScrollValue);

        visualHandleRect.anchoredPosition = targetPosition;
    }
}