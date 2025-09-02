

using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class ElectricSimulator : MonoBehaviour
{
    private List<Pin> pins = new();

    private List<int> nodes = new();
    private List<ElectricComponent> components = new();

    private List<VoltageSource> voltageSources = new();
    private List<CurrentSource> currentSources = new();
    private List<Resistor> resistors = new();

    private int n;
    private Matrix<float> Matrix;
    private Matrix<float> inv;
    private Vector<float> vector;
    private Vector<float> solution;
    private Vector<float> finalSolution;
    private static int time;
    public float D_coeff;

    public Vector<float> Solution { get => solution; set => solution = value; }

    public void AddRobotComponent(GameObject part)
    {

        RobotElectricComponent iec = part.GetComponent<RobotElectricComponent>();
        if (iec == null) return;
        iec.ComposePart(this);
        foreach (var component in iec.Components)
        {
            components.Add(component);
            addNode(component.terminal1);
            addNode(component.terminal2);
            components.Add(new Resistor(iec, 10000000, component.terminal1, 0));
            components.Add(new Resistor(iec, 10000000, component.terminal2, 0));
        }


        foreach (var pin in iec.GetPins())
        {
            pins.Add(pin.Value);
        }

        composeMatrix();

        Solve();
    }

    public void RemoveRobotComponent(GameObject part)
    {
        RobotElectricComponent iec = part.GetComponent<RobotElectricComponent>();
        if (iec == null) return;

        foreach (var component in iec.Components)
        {
            components.Remove(component);
        }

        foreach (var pin in iec.GetPins())
        {
            pins.Remove(pin.Value);
        }

        composeMatrix();

        Solve();
    }


    private void addNode(int node)
    {
        if (!nodes.Contains(node))
        {
            nodes.Add(node);
        }
    }

    public void composeMatrix()
    {
        voltageSources = components.OfType<VoltageSource>().ToList();
        currentSources = components.OfType<CurrentSource>().ToList();
        resistors = components.OfType<Resistor>().ToList();

        n = nodes.Count + voltageSources.Count + 1;
        Matrix = Matrix<float>.Build.Dense(n, n);

        solution = Vector<float>.Build.Dense(n);

        foreach (Resistor r in resistors)
        {
            float conductivity = 1 / r.resistance;
            Matrix[r.terminal1, r.terminal1] += -conductivity;
            Matrix[r.terminal1, r.terminal2] += conductivity;
            Matrix[r.terminal2, r.terminal1] += conductivity;
            Matrix[r.terminal2, r.terminal2] += -conductivity;
        }
        int t = nodes.Count;
        Matrix[t, 0] = 1;
        Matrix[0, t] = 1;
        t++;
        foreach (VoltageSource vs in voltageSources)
        {
            Matrix[t, vs.terminal1] = -1;
            Matrix[t, vs.terminal2] = 1;
            Matrix[vs.terminal1, t] = -1;
            Matrix[vs.terminal2, t] = 1;

            t++;
        }
        //foreach (CurrentSource cs in currentSources)
        //{
        //    voltages[cs.terminal1] = cs.current;
        //    voltages[cs.terminal2] = -cs.current;
        //}
        try
        {
            inv = Matrix.Inverse();
        }
        catch
        {
            Debug.Log("Singular Matrix");
        }
    }

    public void composeVector(bool first_time)
    {
        vector = Vector<float>.Build.Dense(n);

        int t = nodes.Count + 1;
        foreach (VoltageSource vs in voltageSources)
        {
            vector[t++] = vs.voltage;
        }
        if (first_time) return;
        foreach (CurrentSource cs in currentSources)
        {
            vector[cs.terminal1] = cs.current;
            vector[cs.terminal2] = -cs.current;
        }
        ;
    }
    public int NodesCount()
    {
        return nodes.Count;
    }

    public void Solve()
    {
        //int i;
        Vector<float> diff = solution;
        for (int i = 0; i < 10; i++)
        {
            foreach (var pin in pins)
            {
                pin.UpdateVoltage(this);
            }
            int t = 1;
            foreach (var vs in voltageSources)
            {
                vs.current = solution[NodesCount() + t++];// * (1 - math.exp(-time*0.1f));
                vs.robotComponent.UpdateCurrents();
            }
            composeVector(false);
            Vector<float> new_solution = inv * vector;
            diff = new_solution - solution;
            solution = new_solution + D_coeff * diff;
            //if (diff.Norm(2) < 0.0001)
            //{
                
            //    break;
            //}
        }
        //Debug.Log(diff.Norm(2).ToString("e3"));

        foreach (var pin in pins)
        {
            pin.UpdateVoltage(this);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        addNode(0);
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        try
        {
            Solve();
        }
        catch { }
    }

    private void OnDrawGizmos()
    {
        foreach (var pin in pins)
        {
            string label = (math.abs(pin.Voltage) < 10e-5 ? 0 : pin.Voltage).ToString("f3");
            //string label = (false? 0 : pin.Voltage).ToString();
            if (float.IsNaN(pin.Voltage))
            {
                label = "NaN";
            }
            Handles.Label(pin.transform.position, label);
        }
    }
}
