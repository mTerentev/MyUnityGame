using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Wire : RobotElectricComponent
{
    private float resistance = 1;

    public List<Pin> Pins;

    override public void ComposePart(ElectricSimulator esim)
    {
        components.Add(new Resistor(this, resistance, pins["begin"].Node, pins["end"].Node));
    }

    public override Dictionary<string, Pin> GetPins()
    {
        return new Dictionary<string, Pin>();
    }

    public void AddPin(string name, Pin pin)
    {
        pins.Add(name, pin);
        Pins.Add(pin);
    }

    override
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        if (Pins.Count < 2) return;
        pins.Add("begin", Pins[0]);
        pins.Add("end", Pins[1]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        try
        {
            var b = pins["begin"];
            var e = pins["end"];
            Handles.Label((b.transform.position + e.transform.position) / 2.0f, ((b.Voltage - e.Voltage) / resistance).ToString("f3"));
        }
        catch { }
        
    }

}
