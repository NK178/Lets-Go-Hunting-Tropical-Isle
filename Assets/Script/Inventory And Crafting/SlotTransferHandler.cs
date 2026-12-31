using System;
using UnityEngine;


/// <summary>
/// 
/// Technically dont need for now, but I will keep for now incase i need changing interactions 
/// 
/// </summary>
public class SlotTransferHandler : MonoBehaviour
{
    public static Action<int, int> OnInventorySwapRequeted;
    public static Action<int, PartType?> OnInventoryUpdateSlotRequested;
    public static Action<int, PartType?> OnCraftingUpdateSlotRequested;

    private void OnEnable()
    {
        UISlotBase.OnSwapRequested += OnSwapRequested;
    }

    private void OnDisable()
    {
        UISlotBase.OnSwapRequested -= OnSwapRequested;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnSwapRequested(UISlotBase from, UISlotBase to)
    {

        from.SwapWith(to);
    }


    //private void OnSwapRequested(UISlotBase from, UISlotBase to)
    //{

    //    ISlotContainer<PartType> fromOwner = from.GetComponent<UISlot<PartType>>().GetSlotOwner();
    //    ISlotContainer<PartType> toOwner = to.GetComponent<UISlot<PartType>>().GetSlotOwner();

    //    PartType? fromPart = fromOwner.GetPart(from.GetSlotId());
    //    PartType? toPart = toOwner.GetPart(to.GetSlotId());

    //    fromOwner.SetPart(from.GetSlotId(), toPart);
    //    toOwner.SetPart(to.GetSlotId(), fromPart);
    //}


    //private void OnSwapRequested(InventorySlot fromSlot, InventorySlot toSlot)
    //{
    //    SLOTTYPE fromSlotType = fromSlot.GetSlotType();
    //    SLOTTYPE toSlotType = toSlot.GetSlotType();
    //    //PartType fromPartType = fromSlot.Get

    //    if (fromSlotType == SLOTTYPE.INVENTORY && toSlotType == SLOTTYPE.INVENTORY)
    //    {
    //        OnInventorySwapRequeted?.Invoke(fromSlot.GetSlotId(), toSlot.GetSlotId());      
    //    }
    //    else if (fromSlotType == SLOTTYPE.INVENTORY && toSlotType == SLOTTYPE.CRAFTING)
    //    {

    //        OnInventoryUpdateSlotRequested?.Invoke(fromSlot.GetSlotId(), null, );
    //        OnInventoryUpdateSlotRequested?.Invoke(fromSlot.GetSlotId(), null);
    //    }

    //}

}








//using System;
//using UnityEngine;

//public class SlotTransferHandler : MonoBehaviour
//{
//    public static Action<int, int> OnInventorySwapRequeted;
//    public static Action<int, PartType?> OnInventoryUpdateSlotRequested;
//    public static Action<int, PartType?> OnCraftingUpdateSlotRequested;

//    private void OnEnable()
//    {
//        InventorySlot.OnSwapRequested += OnSwapRequested;
//    }

//    private void OnDisable()
//    {
//        InventorySlot.OnSwapRequested -= OnSwapRequested;

//    }

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }




//    private void OnSwapRequested(InventorySlot from, InventorySlot to)
//    {

//        ISlotContainer<PartType> fromOwner = from.GetSlotOwner(); 
//        ISlotContainer<PartType> toOwner = to.GetSlotOwner();

//        PartType? fromPart = fromOwner.GetPart(from.GetSlotId()); 
//        PartType? toPart = toOwner.GetPart(to.GetSlotId());

//        fromOwner.SetPart(from.GetSlotId(), toPart);
//        toOwner.SetPart(to.GetSlotId(), fromPart); 
//    }


//    //private void OnSwapRequested(InventorySlot fromSlot, InventorySlot toSlot)
//    //{
//    //    SLOTTYPE fromSlotType = fromSlot.GetSlotType();
//    //    SLOTTYPE toSlotType = toSlot.GetSlotType();
//    //    //PartType fromPartType = fromSlot.Get

//    //    if (fromSlotType == SLOTTYPE.INVENTORY && toSlotType == SLOTTYPE.INVENTORY)
//    //    {
//    //        OnInventorySwapRequeted?.Invoke(fromSlot.GetSlotId(), toSlot.GetSlotId());      
//    //    }
//    //    else if (fromSlotType == SLOTTYPE.INVENTORY && toSlotType == SLOTTYPE.CRAFTING)
//    //    {

//    //        OnInventoryUpdateSlotRequested?.Invoke(fromSlot.GetSlotId(), null, );
//    //        OnInventoryUpdateSlotRequested?.Invoke(fromSlot.GetSlotId(), null);
//    //    }

//    //}

//}
