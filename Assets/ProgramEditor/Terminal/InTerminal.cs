using UnityEngine;
using UnityEngine.EventSystems;

public class InTerminal : Terminal, IPointerClickHandler
{
    public OutTerminal connectedTerminal;
    public UISpline attachedLink;

    public override float evaluate()
    {
        return connectedTerminal == null ? 0 : connectedTerminal.evaluate();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right && attachedLink != null)
        {
            connectedTerminal = null;
            Destroy(attachedLink);
        }
    }
}
