using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InventorySlot : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{

    [Header("UI")]
    [SerializeField] private Image visual;

    public static event Action<int, int> OnSwapRequested;

    public static event Action<InventorySlot, PointerEventData> OnDragStarted;
    public static event Action<PointerEventData> OnDragging;
    public static event Action OnDragEnded;

    private int slotId = 0;
    public void OnBeginDrag(PointerEventData e)
    {
        if (visual.sprite == null) 
        { 
            e.pointerDrag = null; 
            return; 
        }
        OnDragStarted?.Invoke(this, e);
    }

    public void OnDrag(PointerEventData e)
    {
        OnDragging?.Invoke(e);
    }

    public void OnEndDrag(PointerEventData e)
    {
        OnDragEnded?.Invoke();
    }

    public void OnDrop(PointerEventData e)
    {
        //var src = e.pointerDrag ? e.pointerDrag.GetComponentInParent<InventorySlot>() : null;
        //if (src != null && src != this)
        //    OnSwapRequested?.Invoke(src.GetSlotId(), GetSlotId());

        //var src = e.pointerDrag ? e.pointerDrag.GetComponentInParent<InventorySlot>() : null;
        //if (src != null && src != this)

        //if (e.pointerDrag.TryGetComponent<GhostPartUI>(out GhostPartUI ghostPart)){
        //    OnSwapRequested?.Invoke(ghostPart.GetPreviousOwnerId(), GetSlotId());
        //}
        //OnSwapRequested?.Invoke(src.GetSlotId(), GetSlotId());


        if (e.pointerDrag.TryGetComponent<InventorySlot>(out InventorySlot slotParent))
        {
            Debug.Log("PARENT: " + slotParent.GetSlotId() + " U: " + GetSlotId());

            OnSwapRequested?.Invoke(slotParent.GetSlotId(), GetSlotId());
        }

    }

    public void SetVisual(Sprite sprite)
    {  
        visual.sprite = sprite;
    }

    public Sprite GetVisual()
    {
        return visual.sprite;
    }

    public int GetSlotId()
    {
        return slotId; 
    }

    public void SetSlotId(int slotId)
    {
        this.slotId = slotId; 
    }
}
