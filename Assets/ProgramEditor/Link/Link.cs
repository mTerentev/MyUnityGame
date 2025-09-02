using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.EventSystems;

public class Link : MonoBehaviour
{
    public UISpline Curve;

    private UISpline newCurve;
    private Vector2[] controlPoints;

    private Terminal fromTerminal;
    private bool isOutTerminal;
    private Vector3 offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void createLink(Canvas canvas, Terminal fromTerminal)
    {
        this.fromTerminal = fromTerminal;
        isOutTerminal = fromTerminal is OutTerminal;
        offset = new Vector3(200, 0, 0) * (isOutTerminal ? 1 : -1);

        newCurve = Instantiate(Curve);
        newCurve.gameObject.transform.SetParent(canvas.gameObject.transform.GetChild(1));
        newCurve.gameObject.transform.SetSiblingIndex(1);

        var p1 = fromTerminal.handle.position;
        var p2 = fromTerminal.handle.position + offset;
        controlPoints = new Vector2[] { p1, p2, p1, p2 };

        newCurve.controlPoints = controlPoints;
    }

    public void linkTo(Terminal terminal)
    {
        InTerminal inp = (InTerminal)(isOutTerminal ? terminal : fromTerminal);
        OutTerminal outp = (OutTerminal)(!isOutTerminal ? terminal : fromTerminal);

        if (inp.attachedLink != null)
        {
            Destroy(inp.attachedLink);
        }

        inp.connectedTerminal = outp;
        inp.attachedLink = this.newCurve;

        controlPoints[3] = terminal.handle.position;
        controlPoints[2] = terminal.handle.position - offset;
        newCurve.UpdateSpline();
        Destroy(this.gameObject);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Destroy(newCurve);
            Destroy(this.gameObject);
        }

        controlPoints[3] = Input.mousePosition;
        controlPoints[2] = Input.mousePosition - offset;
        newCurve.UpdateSpline();
    }

    public bool isValid(Terminal toTerminal)
    {
        return ! (toTerminal is InTerminal ^ isOutTerminal);
    }
}
