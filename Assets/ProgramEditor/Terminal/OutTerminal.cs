using UnityEngine;

public class OutTerminal : Terminal
{
    public Pin hardwarePin;
    public Pin gndPin;

    public override float evaluate()
    {
        if (hardwarePin == null)
            return base.evaluate();

        return hardwarePin.Voltage - gndPin.Voltage;
    }
}
