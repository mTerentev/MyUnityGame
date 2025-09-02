
using System;
using System.Collections.Generic;
using Dreamteck;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class ProgramBlock : MonoBehaviour, IPointerClickHandler
{
    public List<InTerminal> inputs;
    public List<OutTerminal> outputs;

    public Dictionary<Terminal, Func<float>> functions;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    virtual public void Start()
    {
        inputs = new(gameObject.GetComponentsInChildrenRecusrively<InTerminal>());
        outputs = new(gameObject.GetComponentsInChildrenRecusrively<OutTerminal>());

        functions = new Dictionary<Terminal, Func<float>>();
    }

    virtual public float evaluate(Terminal terminal)
    {
        return functions[terminal].Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Destroy(gameObject);
        }
    }
}
