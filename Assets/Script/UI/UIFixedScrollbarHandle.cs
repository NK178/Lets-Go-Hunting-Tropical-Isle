using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

/// <summary>
/// Scrollbar with a fixed size handle, horizontal or vertical.
/// Uses anchors (not sizeDelta), so the handle scales with its parent.
/// </summary>
[RequireComponent(typeof(Scrollbar))]
public class UIFixedScrollbarHandle : MonoBehaviour
{
    public enum BarMode { Horizontal, Vertical }

    [Header("Mode")]
    [SerializeField] private BarMode mode = BarMode.Vertical;

    [Header("References")]
    [SerializeField] private RectTransform visualHandleRect;

    [Header("Handle Size Settings")]
    [Range(0.05f, 1f)]
    [FormerlySerializedAs("fixedHandleHeightPercent")]
    [SerializeField] private float fixedHandlePercent = 0.2f; // 20% of the parent

    private Scrollbar scrollbar;
    private BarMode appliedMode;

    // Lets you toggle from code or a UI button
    public BarMode Mode
    {
        get => mode;
        set => mode = value;
    }

    public void ToggleMode()
    {
        mode = mode == BarMode.Vertical ? BarMode.Horizontal : BarMode.Vertical;
    }

    void Awake()
    {
        scrollbar = GetComponent<Scrollbar>();
        appliedMode = mode;
    }

    void LateUpdate()
    {
        if (visualHandleRect == null)
            return;

        // Clear the old axis layout when the mode changes
        if (mode != appliedMode)
        {
            visualHandleRect.anchorMin = Vector2.zero;
            visualHandleRect.anchorMax = Vector2.one;
            visualHandleRect.offsetMin = Vector2.zero;
            visualHandleRect.offsetMax = Vector2.zero;
            appliedMode = mode;
        }

        SyncDirection();

        int axis = mode == BarMode.Horizontal ? 0 : 1; // 0 = X, 1 = Y

        float value = scrollbar.value;
        if (scrollbar.direction == Scrollbar.Direction.RightToLeft ||
            scrollbar.direction == Scrollbar.Direction.TopToBottom)
            value = 1f - value;

        float start = value * (1f - fixedHandlePercent);

        // Only change the scrolling axis. The other axis stays as you set it.
        Vector2 anchorMin = visualHandleRect.anchorMin;
        Vector2 anchorMax = visualHandleRect.anchorMax;
        anchorMin[axis] = start;
        anchorMax[axis] = start + fixedHandlePercent;
        visualHandleRect.anchorMin = anchorMin;
        visualHandleRect.anchorMax = anchorMax;

        // Zero the offsets on this axis so the handle matches its anchors exactly
        Vector2 offsetMin = visualHandleRect.offsetMin;
        Vector2 offsetMax = visualHandleRect.offsetMax;
        offsetMin[axis] = 0f;
        offsetMax[axis] = 0f;
        visualHandleRect.offsetMin = offsetMin;
        visualHandleRect.offsetMax = offsetMax;
    }

    // Keeps the Scrollbar's drag direction matching the mode
    private void SyncDirection()
    {
        bool isHorizontal = scrollbar.direction == Scrollbar.Direction.LeftToRight ||
                            scrollbar.direction == Scrollbar.Direction.RightToLeft;

        if (mode == BarMode.Horizontal && !isHorizontal)
            scrollbar.direction = Scrollbar.Direction.LeftToRight;
        else if (mode == BarMode.Vertical && isHorizontal)
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
    }
}
