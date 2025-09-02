using Unity.Mathematics;
using UnityEngine;


public class H_Bridge : RobotElectricComponent
{
    public float cur_amp = 0;

    VoltageSource A1 = new(null, 0, 0, 0);
    VoltageSource A2 = new(null, 0, 0, 0);
    VoltageSource B1 = new(null, 0, 0, 0);
    VoltageSource B2 = new(null, 0, 0, 0);

    CurrentSource pwr = new(null, 0, 0, 0);

    ElectricSimulator esim;
    public override void ComposePart(ElectricSimulator esim)
    {
        base.ComposePart(esim);

        A1 = new VoltageSource(this, 0, pins["GND"].Node, pins["A1"].Node);
        A2 = new VoltageSource(this, 0, pins["GND"].Node, pins["A2"].Node);
        B1 = new VoltageSource(this, 0, pins["GND"].Node, pins["B1"].Node);
        B2 = new VoltageSource(this, 0, pins["GND"].Node, pins["B2"].Node);

        pwr = new CurrentSource(this, 0, pins["+12V"].Node, pins["GND"].Node);
        

        components.Add(A1);
        components.Add(A2);
        components.Add(B1);
        components.Add(B2);
        components.Add(pwr);
        components.Add(new Resistor(this, 10000, pins["+12V"].Node, pins["GND"].Node));

        components.Add(new Resistor(this, 1e6f, pins["GND"].Node, pins["EN1"].Node));
        components.Add(new Resistor(this, 1e6f, pins["GND"].Node, pins["EN2"].Node));

        components.Add(new Resistor(this, 1e6f, pins["GND"].Node, pins["DIRA1"].Node));
        components.Add(new Resistor(this, 1e6f, pins["GND"].Node, pins["DIRA2"].Node));
        components.Add(new Resistor(this, 1e6f, pins["GND"].Node, pins["DIRB1"].Node));
        components.Add(new Resistor(this, 1e6f, pins["GND"].Node, pins["DIRB2"].Node));



        this.esim = esim;
        //pins[]
        //components.Add(new VoltageSource())
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override
    public void Start()
    {
        base.Start();
    }

    override
    public void UpdateCurrents()
    {
        

        float power_voltage = pins["+12V"].Voltage - pins["GND"].Voltage;
        if (power_voltage < -0.1f)
        {
            Debug.Log("H_bridge burned");
            return;
        }

        float DIRA1_voltage = pins["DIRA1"].Voltage - pins["GND"].Voltage;
        float DIRB1_voltage = pins["DIRB1"].Voltage - pins["GND"].Voltage;
        float DIRA2_voltage = pins["DIRA2"].Voltage - pins["GND"].Voltage;
        float DIRB2_voltage = pins["DIRB2"].Voltage - pins["GND"].Voltage;
        float EN1_voltage = pins["EN1"].Voltage - pins["GND"].Voltage;
        float EN2_voltage = pins["EN2"].Voltage - pins["GND"].Voltage;

        A1.voltage = DIRA1_voltage > 2.5f ? math.clamp(EN1_voltage, 0, power_voltage) : 0;
        B1.voltage = DIRB1_voltage > 2.5f ? math.clamp(EN1_voltage, 0, power_voltage) : 0;

        A2.voltage = DIRA2_voltage > 2.5f ? math.clamp(EN2_voltage, 0, power_voltage) : 0;
        B2.voltage = DIRB2_voltage > 2.5f ? math.clamp(EN2_voltage, 0, power_voltage) : 0;

        //Debug.Log(power_voltage);
        //Debug.Log(A1.voltage);
        //Debug.Log(B1.voltage);
        //Debug.Log(A2.voltage);
        //Debug.Log(B2.voltage);


        float current = math.max(A1.current, 0) + math.max(A2.current, 0) + math.max(B1.current, 0) + math.max(B2.current, 0);
        pwr.current = current * cur_amp;
    }

    // Update is called once per frame
    void Update()
    {
        //pwr.current = 0;
        
        //esim.Solve();
        //esim.composeMatrix();
        //esim.Solve();
        //float current = math.abs(esim.Solution[esim.NodesCount()+1]);
        //pwr.current = current;
        //esim.composeMatrix();
        //esim.Solve();
    }

    
}
