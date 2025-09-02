using TMPro;
using UnityEngine;

public class Constant : ProgramBlock
{
    private float value;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        functions.Add(outputs[0], func);
    }

    public void OnChangeValue ()
    {
        try
        {
            value = float.Parse(GetComponentInChildren<TMP_InputField>().text);
        }
        catch {
            value = 0f;
        }
    }

    private float func()
    {
        return value;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
