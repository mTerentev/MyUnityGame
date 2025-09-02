using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Kinematics : ProgramBlock
{
    private float wheel_radius;
    private float base_width;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        functions.Add(outputs[0], L_vel);
        functions.Add(outputs[1], R_vel);
        wheel_radius = 0.025f;
        base_width = 0.050f;
    }

    private float L_vel()
    {
        var lin_vel = inputs[0].evaluate();
        var ang_vel = inputs[1].evaluate();

        var result = (lin_vel - base_width / 2f * ang_vel) / (wheel_radius);

        //Debug.Log("L: " + result.ToString());

        return result;

    }

    private float R_vel()
    {
        var lin_vel = inputs[0].evaluate();
        var ang_vel = inputs[1].evaluate();

        //return (lin_vel + base_width / 2f * ang_vel) / (wheel_radius);

        var result = (lin_vel + base_width / 2f * ang_vel) / (wheel_radius);

        //Debug.Log("R: " + result.ToString());

        return result;
    }

    public void SetWheelRadius()
    {
        try
        {
            wheel_radius = float.Parse(GetComponentsInChildren<TMP_InputField>()[0].text);
        }
        catch
        {
            wheel_radius = 0.025f;
        }
    }

    public void SetBaseWidth()
    {
        try
        {
            base_width = float.Parse(GetComponentsInChildren<TMP_InputField>()[1].text);
        }
        catch
        {
            base_width = 0.050f;
        }
    }
    void Update()
    {

    }
}
