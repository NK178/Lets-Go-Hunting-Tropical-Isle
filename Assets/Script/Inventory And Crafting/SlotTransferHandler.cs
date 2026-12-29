using System;
using UnityEngine;

public class SlotTransferHandler : MonoBehaviour
{
    public static Action<int, int> OnInventorySwapRequeted;
    public static Action<int, PartType?> OnInventoryUpdateSlotRequested;
    public static Action<int, PartType?> OnCraftingUpdateSlotRequested;

    private void OnEnable()
    {
        InventorySlot.OnSwapRequested += OnSwapRequested;
    }

    private void OnDisable()
    {
        InventorySlot.OnSwapRequested -= OnSwapRequested;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }




    private void OnSwapRequested(InventorySlot from, InventorySlot to)
    {

        ISlotContainer<PartType> fromOwner = from.GetSlotOwner(); 
        ISlotContainer<PartType> toOwner = to.GetSlotOwner();

        PartType? fromPart = fromOwner.GetPart(from.GetSlotId()); 
        PartType? toPart = toOwner.GetPart(to.GetSlotId());

        fromOwner.SetPart(from.GetSlotId(), toPart);
        toOwner.SetPart(to.GetSlotId(), fromPart); 
    }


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
