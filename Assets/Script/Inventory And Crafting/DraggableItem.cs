using UnityEngine;
using UnityEngine.EventSystems;


/// <summary>
/// 21/12 BASED ON MY CURRENT METHOD, I WONT BE DOING IT LIKE THIIS SO GONNA DELETE THIS CLASS SOON 
/// </summary>
public class DraggableItem : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //[HideInInspector] public Transform homeSlot;
    //CanvasGroup cg;
    //Canvas rootCanvas;

    void Awake()
    {
        //cg = GetComponent<CanvasGroup>();
        //rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        //homeSlot = transform.parent;
        //transform.SetParent(rootCanvas.transform);
        //cg.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData e)
    {
        //transform.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        //if (transform.parent == rootCanvas.transform)
        //    transform.SetParent(homeSlot);

        //transform.localPosition = Vector3.zero;
        //cg.blocksRaycasts = true;
    }
}







//using UnityEngine;
//using UnityEngine.EventSystems;


//public class DraggableItem : MonoBehaviour,
//    IBeginDragHandler, IDragHandler, IEndDragHandler
//{
//    //[HideInInspector] public Transform homeSlot;
//    //CanvasGroup cg;
//    //Canvas rootCanvas;

//    void Awake()
//    {
//        cg = GetComponent<CanvasGroup>();
//        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
//    }

//    public void OnBeginDrag(PointerEventData e)
//    {
//        homeSlot = transform.parent;
//        transform.SetParent(rootCanvas.transform); 
//        cg.blocksRaycasts = false;                 
//    }

//    public void OnDrag(PointerEventData e)
//    {
//        transform.position = e.position;
//    }

//    public void OnEndDrag(PointerEventData e)
//    {
//        if (transform.parent == rootCanvas.transform)
//            transform.SetParent(homeSlot);

//        transform.localPosition = Vector3.zero;
//        cg.blocksRaycasts = true;
//    }
//}