using System.Collections.Generic;
using UnityEngine;

public class Motor : RobotElectricComponent
{
    [SerializeField] private HingeJoint joint;
    [SerializeField] private float max_velocity = 10000f;
    [SerializeField] private float power_coefficient = 0.01f;

    private JointMotor motor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void ComposePart(ElectricSimulator esim)
    {
        base.ComposePart(esim);

        Resistor resistance = new(this, 200f, pins["A"].Node, pins["B"].Node);
        components.Add(resistance);
    }

    override
    public void Start()
    {
        base.Start();
        motor = new JointMotor();
        joint.motor = motor;
        joint.useMotor = true;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float voltage = pins["A"].Voltage - pins["B"].Voltage;
        
        //motor.targetVelocity = voltage > 0 ? max_velocity : -max_velocity;
        //motor.force = power_coefficient * Mathf.Abs(voltage);

        motor.targetVelocity = power_coefficient * voltage;
        motor.force = 1000000;

        joint.motor = motor;
    }
}
