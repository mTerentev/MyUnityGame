using System.Collections.Generic;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

public class Controller : RobotElectricComponent
{
    public ProgramEditor program;

    private VoltageSource D0, D1, D2, D3, D4, D5;
    private Resistor A0, A1, A2;
    private Dictionary<Pin, Terminal> inpdict;
    private Dictionary<Pin, Terminal> oupdict;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        base.Start();
        List<Pin> ops = new(new[] { pins["D0"], pins["D1"], pins["D2"], pins["D3"], pins["D4"], pins["D5"] });
        oupdict = program.InstantiateTerminals(ops, true, pins["GND"]);
        List<Pin> inps = new(new[] { pins["A0"], pins["A1"], pins["A2"]});
        inpdict = program.InstantiateTerminals(inps, false, pins["GND"]);

    }

    public override void ComposePart(ElectricSimulator esim)
    {
        base.ComposePart(esim);

        D0 = new(this, 0, pins["GND"].Node, pins["D0"].Node);
        D1 = new(this, 0, pins["GND"].Node, pins["D1"].Node);
        D2 = new(this, 0, pins["GND"].Node, pins["D2"].Node);
        D3 = new(this, 0, pins["GND"].Node, pins["D3"].Node);
        D4 = new(this, 0, pins["GND"].Node, pins["D4"].Node);
        D5 = new(this, 0, pins["GND"].Node, pins["D5"].Node);

        A0 = new(this, 10000, pins["GND"].Node, pins["A0"].Node);
        A1 = new(this, 10000, pins["GND"].Node, pins["A1"].Node);
        A2 = new(this, 10000, pins["GND"].Node, pins["A2"].Node);

        components.Add(new Resistor(this, 5e3f, pins["GND"].Node, pins["Vin"].Node));

        components.Add(D0);
        components.Add(D1); 
        components.Add(D2);
        components.Add(D3);
        components.Add(D4);
        components.Add(D5);

        components.Add(A0);
        components.Add(A1);
        components.Add(A2);
    }

    public override void UpdateCurrents()
    {
        D0.voltage = 0;
        D1.voltage = 0;
        D2.voltage = 0;
        D3.voltage = 0;
        D4.voltage = 0;
        D5.voltage = 0;

        float power_voltage = pins["Vin"].Voltage - pins["GND"].Voltage;
        if (power_voltage < -0.1f)
        {
            //Debug.Log("Controller burned");
            return;
        }
        else if (power_voltage < 3.5)
        {
            //Debug.Log("Controller undervoltage");
            return;
        }

        D0.voltage = oupdict[pins["D0"]].evaluate();
        D1.voltage = oupdict[pins["D1"]].evaluate();
        D2.voltage = oupdict[pins["D2"]].evaluate();
        D3.voltage = oupdict[pins["D3"]].evaluate();
        D4.voltage = oupdict[pins["D4"]].evaluate();
        D5.voltage = oupdict[pins["D5"]].evaluate();

        //D0.voltage = math.clamp(5 * math.abs(math.sin(Time.time * 0.5f)), 0, power_voltage);
        //D1.voltage = math.sin(Time.time * 0.5f) > 0 ? power_voltage : 0;
        //D2.voltage = power_voltage - D1.voltage;


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
