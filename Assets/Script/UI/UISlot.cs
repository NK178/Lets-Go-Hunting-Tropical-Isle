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
        
        if (e.pointerDrag.TryGetComponent(out UISlot<T> from))
        {
            RaiseSwapRequested(from);
            //OnSwapRequested?.Invoke(slotParent, this);
        }

    }

    //public override void SwapWith(UISlotBase to)
    //{
    //    if (to is not UISlot<T> target) return; // different item types can't swap

    //    ////T? mine = Owner.GetPart(SlotId);
    //    ////T? theirs = target.Owner.GetPart(target.SlotId);

    //    //Owner.SetPart(SlotId, theirs);
    //    //target.Owner.SetPart(target.SlotId, mine);

    //    //Refresh();
    //    //target.Refresh();


    //    //T? fromOwner = ;
    //    //ISlotContainer<PartType> toOwner = to.GetComponent<UISlot<PartType>>().GetSlotOwner();

    //    //ISlotContainer<T> toOwner = to.GetComponent<UISlot<T>>().GetSlotOwner();

    //    UISlot<T> toSlot = to.GetComponent<UISlot<T>>();
    //    ISlotContainer<T> toOwner = toSlot.GetSlotOwner();

    //    T? fromPart = toSlot.GetSlotOwner().GetPart(to.GetSlotId());
    //    T? toPart = toOwner.GetPart(toSlot.GetSlotId());

    //    GetSlotOwner().SetPart(to.GetSlotId(), toPart);
    //    toOwner.SetPart(toSlot.GetSlotId(), fromPart);
    //}


    public override void SwapWith(UISlotBase other)
    {
        if (other == this || other is not UISlot<T> target) return;

        T? mine = owner.GetPart(GetSlotId());
        T? theirs = target.owner.GetPart(target.GetSlotId());

        owner.SetPart(GetSlotId(), theirs);
        target.owner.SetPart(target.GetSlotId(), mine);

        RaiseSwapped(other);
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

