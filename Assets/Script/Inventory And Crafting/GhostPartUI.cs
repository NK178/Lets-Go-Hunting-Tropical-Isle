using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GhostPartUI : MonoBehaviour
{
    [SerializeField] Image ghostImage;

    void Awake()
    {
        ghostImage.raycastTarget = false;
        ghostImage.enabled = false;
    }

    void OnEnable()
    {
        UISlotBase.OnDragStarted += Begin;
        UISlotBase.OnDragging += Move;
        UISlotBase.OnDragEnded += End;
    }

    void OnDisable()
    {
        UISlotBase.OnDragStarted -= Begin;
        UISlotBase.OnDragging -= Move;
        UISlotBase.OnDragEnded -= End;
    }


    private int previousId = 0;

    void Begin(UISlotBase slot, PointerEventData e)
    {
        ghostImage.sprite = slot.GetVisual();
        ghostImage.enabled = true;
        previousId = slot.GetSlotId();
        Move(e);
    }

    void Move(PointerEventData e)
    {
        ghostImage.transform.position = e.position;
    }

    void End()
    {
        ghostImage.enabled = false;
    }

    public int GetPreviousOwnerId()
    {
        return previousId;
    }
}








//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;

//public class GhostPartUI : MonoBehaviour
//{
//    [SerializeField] Image ghostImage;   
//    //Canvas canvas;

//    void Awake()
//    {
//        //canvas = GetComponentInParent<Canvas>().rootCanvas;
//        ghostImage.raycastTarget = false;
//        ghostImage.enabled = false;
//    }

//    void OnEnable()
//    {
//        InventorySlot.OnDragStarted += Begin;
//        InventorySlot.OnDragging += Move;
//        InventorySlot.OnDragEnded += End;
//    }
//    void OnDisable()
//    {
//        InventorySlot.OnDragStarted -= Begin;
//        InventorySlot.OnDragging -= Move;
//        InventorySlot.OnDragEnded -= End;
//    }


//    private int previousId = 0; 

//    void Begin(InventorySlot slot, PointerEventData e)
//    {
//        ghostImage.sprite = slot.GetVisual();
//        ghostImage.enabled = true;
//        previousId = slot.GetSlotId();
//        Move(e);
//    }

//    void Move(PointerEventData e)
//    {
//        ghostImage.transform.position = e.position;
//    }

//    void End()
//    {
//        ghostImage.enabled = false;
//    }

//    public int GetPreviousOwnerId()
//    {
//        return previousId; 
//    }
//}