using UnityEngine;

public class Sine : ProgramBlock
{
    public float constant;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        functions.Add(outputs[0], func);
    }

    private float func()
    {
        var x = inputs[0].evaluate();
        return Mathf.Sin(x);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
