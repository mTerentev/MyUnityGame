using System.Collections.Generic;
using UnityEngine;

public class Battery : RobotElectricComponent
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void ComposePart(ElectricSimulator esim)
    {
        base.ComposePart(esim);

        VoltageSource v = new(this, 4.5f, pins["-"].Node, esim.NodesCount() + 2);
        components.Add(v);
        components.Add(new Resistor(this, 20, esim.NodesCount() + 2, pins["+"].Node));
    }

    override
    public void Start()
    {
        base.Start();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
