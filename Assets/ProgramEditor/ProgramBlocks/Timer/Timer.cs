using UnityEngine;

public class Timer : ProgramBlock
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        functions.Add(outputs[0], func);
    }

    private float func()
    {
        return Time.time;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
