using System;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class UISlotBase : MonoBehaviour
{
    public static event Action<UISlotBase, PointerEventData> OnDragStarted;
    public static event Action<PointerEventData> OnDragging;
    public static event Action OnDragEnded;

    public static event Action<UISlotBase, UISlotBase> OnSwapRequested;
    public static event Action<UISlotBase, UISlotBase> OnSwapped;

    private int slotId = 0;

    //public int SlotId { get; protected set; }

    // subclasses can't invoke a base class event directly, so expose these
    protected void RaiseDragStarted(PointerEventData e) => OnDragStarted?.Invoke(this, e);
    protected void RaiseDragging(PointerEventData e) => OnDragging?.Invoke(e);
    protected void RaiseDragEnded() => OnDragEnded?.Invoke();

    protected void RaiseSwapRequested(UISlotBase from)
    {
        OnSwapRequested?.Invoke(from, this);
    }

    protected void RaiseSwapped(UISlotBase to)
    {
        OnSwapped?.Invoke(this, to); 
    }

    public abstract void SwapWith(UISlotBase other);

    //protected void RequestSetSlotOwner<T>(ISlotContainer<T> owner) where T : struct 
    //{

    //}


    public int GetSlotId()
    {
        return slotId;
    }

    public void SetSlotId(int slotId)
    {
        this.slotId = slotId;
    }

    public abstract Sprite GetVisual();
}
