using System.Collections.Generic;
using System.Linq;
using Dreamteck;
using Unity.VisualScripting;
using UnityEngine;

public abstract class RobotElectricComponent : RobotComponent, iElectricComponent
{
    protected List<ElectricComponent> components = new List<ElectricComponent>();
    protected Dictionary<string, Pin> pins = new();

    protected int n;

    virtual
    public void Start()
    {
        var all_pins = gameObject.GetComponentsInChildrenRecusrively<Pin>();
        foreach (var pin in all_pins)
        {
            pins.Add(pin.name, pin);
        }
    }

    public List<ElectricComponent> Components { get => components; set => components = value; }

    virtual
    public void ComposePart(ElectricSimulator esim)
    {
        n = esim.NodesCount();
        foreach (var pin in pins)
        {
            pin.Value.Node = n++;
        }
    }

    virtual
    public void UpdateCurrents()
    { }

    virtual 
    public Dictionary<string, Pin> GetPins()
    {
        return pins;
    }
}
