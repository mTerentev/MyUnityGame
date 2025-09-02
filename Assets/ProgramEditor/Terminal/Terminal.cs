using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum DataType
{
    Real = 0,
    Voltage = 1,
    PWM = 2,
    Vector = 3,
}

public abstract class Terminal : MonoBehaviour
{
    public DataType dataType;
    public Link link;
    public Transform handle;

    private static Link currentLink;

    private Canvas canvas;
    private bool isEvaluated;
    private float value;

    public void OnPointerClick()
    {
        if (currentLink == null)
        {
            currentLink = Instantiate(link);
            currentLink.createLink(canvas, this);
            return;
        }
        if (currentLink.isValid(this))
        {
            currentLink.linkTo(this);
        }
        
    }

    virtual public float evaluate ()
    {
        if (isEvaluated)
        {
            return value;
        }
        ProgramBlock pb = GetComponentInParent<ProgramBlock>();
        value = pb.evaluate(this);
        isEvaluated = true;
        return value;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        handle = GetComponentInChildren<Button>().gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        isEvaluated = false;
    }
}
