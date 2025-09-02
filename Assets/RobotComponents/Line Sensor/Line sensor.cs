using UnityEngine;

public class Linesensor : RobotElectricComponent
{
    private VoltageSource v1;
    private DistanceToSpline distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    override public void ComposePart(ElectricSimulator esim)
    {
        base.ComposePart(esim);

        components.Add(new Resistor(this, 1000, pins["Power"].Node, pins["GND"].Node));

        v1 = new VoltageSource(this, 0, pins["GND"].Node, pins["Signal"].Node);
        components.Add(v1);
    }

    override public void Start()
    {
        base.Start();

        distance = gameObject.GetComponent<DistanceToSpline>();
    }



    // Update is called once per frame
    void Update()
    {
        float power_voltage = pins["Power"].Voltage - pins["GND"].Voltage;

        v1.voltage = (distance.currentDistance + 0.5f) * 5f;
        v1.voltage = Mathf.Clamp(v1.voltage, 0, power_voltage);
    }
}
