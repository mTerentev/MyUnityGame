using UnityEngine;
using UnityEngine.EventSystems;

public class WireButton : ComponentButtonUI, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    public new void OnBeginDrag(PointerEventData eventData)
    {
        editor.OnWireBeginDrag(eventData, this);
    }

    public new void OnDrag(PointerEventData eventData)
    {
        editor.OnWireDrag(eventData);
    }

    public new void OnEndDrag(PointerEventData eventData)
    {
        editor.OnWireEndDrag(eventData);
    }
}