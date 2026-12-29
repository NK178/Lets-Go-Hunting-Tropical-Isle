using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class UISlot<T> : UISlotBase,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    where T : struct 
{

    [Header("UI")]
    [SerializeField] private Image visual;

    //public static event Action<UISlot<T>, UISlot<T>> OnSwapRequested;

    //Moving this stuff to base 

    //public static event Action<UISlot<T>, PointerEventData> OnDragStarted;
    //public static event Action<PointerEventData> OnDragging;
    //public static event Action OnDragEnded;

    //private int slotId = 0;

    //private SLOTTYPE slotType; 

    //op way to point to owner without needing direct reference 
    private ISlotContainer<T> owner;


    public void OnBeginDrag(PointerEventData e)
    {
        if (visual.sprite == null)
        {
            e.pointerDrag = null;
            return;
        }

        RaiseDragStarted(e);      
        //OnDragStarted?.Invoke(this, e);
    }

    public void OnDrag(PointerEventData e)
    {
        //OnDragging?.Invoke(e);
        RaiseDragging(e);
    }

    public void OnEndDrag(PointerEventData e)
    {
        //OnDragEnded?.Invoke();
        RaiseDragEnded();
    }

    public void OnDrop(PointerEventData e)
    {
        
        if (e.pointerDrag.TryGetComponent(out UISlot<T> slotParent))
        {
            RaiseSwapRequest(slotParent, this);
            //OnSwapRequested?.Invoke(slotParent, this);
        }

    }

    public void SetVisual(Sprite sprite)
    {
        visual.sprite = sprite;
    }

    //public Sprite GetVisual()
    //{
    //    return visual.sprite;
    //}

    //public int GetSlotId()
    //{
    //    return slotId;
    //}

    //public void SetSlotId(int slotId)
    //{
    //    this.slotId = slotId;
    //}

    public void SetSlotOwner(ISlotContainer<T> owner)
    {
        this.owner = owner;

        //RequestSetSlotOwner(owner); 
    }

    public ISlotContainer<T> GetSlotOwner()
    {
        return owner;
    }

    public override Sprite GetVisual()
    {
        return visual.sprite; 
    }
}

