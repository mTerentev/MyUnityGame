using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Gain : ProgramBlock
{
    private float gain;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        functions.Add(outputs[0], func);
    }

    public void OnChangeValue()
    {
        try
        {
            gain = float.Parse(GetComponentInChildren<TMP_InputField>().text);
        }
        catch
        {
            gain = 1f;
        }
    }

    private float func()
    {
        var x = inputs[0].evaluate();
        return x * gain;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
