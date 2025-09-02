using TMPro;
using UnityEngine;

public class PD_regulator : ProgramBlock
{
    private float P_coeff = 0;
    private float D_coeff = 0;

    private float prev_error = 0;
    private float prev_time = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    override public void Start()
    {
        base.Start();
        //functions.Add(outputs[0], control);
        prev_error = 0;
        prev_time = 0;
        P_coeff = 0;
        D_coeff = 0;
    }

    public override float evaluate(Terminal terminal)
    {
        return control();
    }

    private float control()
    {
        var value = inputs[0].evaluate();
        var target = inputs[1].evaluate();

        var error = value - target;

        //var current_time = Time.;

        //Debug.Log(current_time.ToString() + " " + prev_time.ToString());
        //Debug.Log(Time.deltaTime);

        float diff = (error - prev_error) / Time.deltaTime;

        prev_error = error;
        //prev_time = current_time;

        return error * P_coeff + diff * D_coeff;

    }

    public void SetPcoeff()
    {
        try
        {
            P_coeff = float.Parse(GetComponentsInChildren<TMP_InputField>()[0].text);
        }
        catch
        {
            P_coeff = 0;
        }
    }

    public void SetDcoeff()
    {
        try
        {
            D_coeff = float.Parse(GetComponentsInChildren<TMP_InputField>()[1].text);
        }
        catch
        {
            D_coeff = 0;
        }
    }
    void Update()
    {

    }
}
