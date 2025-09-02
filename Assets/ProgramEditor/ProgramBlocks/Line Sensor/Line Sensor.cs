using UnityEngine;

public class LineSensor : ProgramBlock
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
        //x = (distance.currentDistance + 0.5f) * 5f;
        return x/5f - 0.5f;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
