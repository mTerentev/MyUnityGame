using UnityEngine;

public class H_Bridge_driver : ProgramBlock
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        functions.Add(outputs[0], EN1);
        functions.Add(outputs[1], DIRA1);
        functions.Add(outputs[2], DIRB1);
        functions.Add(outputs[3], EN2);
        functions.Add(outputs[4], DIRA2);
        functions.Add(outputs[5], DIRB2);
    }

    private float EN1()
    {
        var x = inputs[0].evaluate();
        return Mathf.Clamp(Mathf.Abs(x), 0, 5);
    }
    private float EN2()
    {
        var x = inputs[1].evaluate();
        return Mathf.Clamp(Mathf.Abs(x), 0, 5);
    }
    private float DIRA1()
    {
        var x = inputs[0].evaluate();
        return x >= 0 ? 5 : 0;
    }
    private float DIRA2()
    {
        var x = inputs[1].evaluate();
        return x >= 0 ? 5 : 0;
    }
    private float DIRB1()
    {
        var x = inputs[0].evaluate();
        return x < 0 ? 5 : 0;
    }
    private float DIRB2()
    {
        var x = inputs[1].evaluate();
        return x < 0 ? 5 : 0;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
