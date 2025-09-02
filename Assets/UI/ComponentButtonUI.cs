using UnityEngine;
using UnityEngine.EventSystems;

public class ComponentButtonUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RobotComponent component;
    protected RobotEditor editor;

    public RobotComponent Component { get => component; set => component = value; }

    public void Initialize(RobotComponent comp, RobotEditor edt)
    {
        Component = comp;
        editor = edt;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        editor.OnComponentBeginDrag(eventData, this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        editor.OnComponentDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        editor.OnComponentEndDrag(eventData);
    }
}