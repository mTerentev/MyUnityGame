using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public interface iElectricComponent
{
    public void ComposePart(ElectricSimulator esim);

    public Dictionary<string, Pin> GetPins();
}

public class ElectricComponent
{
    public RobotElectricComponent robotComponent;
    public int terminal1;
    public int terminal2;
    public ElectricComponent(RobotElectricComponent robotComponent, int terminal1, int terminal2)
    {
        this.robotComponent = robotComponent;
        this.terminal1 = terminal1;
        this.terminal2 = terminal2;
    }
}

public class VoltageSource : ElectricComponent
{
    public float voltage;
    public float current;
    public VoltageSource(RobotElectricComponent robotComponent, float voltage, int terminal1, int terminal2):
        base(robotComponent, terminal1, terminal2)
    {
        this.voltage = voltage;
    }
}

public class CurrentSource : ElectricComponent
{
    public float current;
    public CurrentSource(RobotElectricComponent robotComponent, float current, int terminal1, int terminal2):
        base(robotComponent, terminal1, terminal2)
    {
        this.current = current;
    }
}

public class Resistor : ElectricComponent
{
    public float resistance;
    public Resistor(RobotElectricComponent robotComponent, float resistance, int terminal1, int terminal2) :
        base(robotComponent, terminal1, terminal2)
    {
        this.resistance = resistance;
    }
}

//public class electricComponents
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }
//}
