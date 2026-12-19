using UnityEngine;
using UnityEngine.EventSystems;


public class InventorySlot : MonoBehaviour, IDropHandler
{

    public void OnDrop(PointerEventData e)
    {
        var dragged = e.pointerDrag.GetComponent<DraggableItem>();
        if (dragged == null) return;

        if (transform.childCount > 0)
        {
            var existing = transform.GetChild(0);
            existing.SetParent(dragged.homeSlot);
            existing.localPosition = Vector3.zero;
        }

        dragged.transform.SetParent(transform);
        dragged.transform.localPosition = Vector3.zero;
    }
}
