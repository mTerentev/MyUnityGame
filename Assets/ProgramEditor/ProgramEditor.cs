using System.Collections.Generic;
using System.Security.Cryptography;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ProgramEditor : MonoBehaviour
{
    public GameObject buttonPrefab;

    public GameObject content;
    public List<GameObject> blocks;

    public GameObject editorPanel;
    public GameObject outTerminal;
    public GameObject inTerminal;



    private Canvas canvas;

    private Dictionary<Pin, Terminal> oupdict;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        editorPanel.transform.localPosition = new Vector3(10000, 10000, 0);
        canvas = GetComponentInChildren<Canvas>();
        populateBlocks();



        //List<Pin> inps = new(new[] { pins["A0"], pins["A1"], pins["A2"] });
        //inpdict = program.InstantiateTerminals(inps, false);
    }

    private void populateBlocks()
    {
        foreach (var block in blocks)
        {
            var btn = Instantiate(buttonPrefab);
            var blk = Instantiate(block);
            btn.GetComponent<ProgramBlockButton>().programBlock = block;
            btn.GetComponent<ProgramBlockButton>().editor = this;
            blk.transform.SetParent(btn.transform, false);
            blk.transform.SetSiblingIndex(0);
            btn.transform.SetParent(content.transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenEditor()
    {
        //editorPanel.SetActive(true);
        editorPanel.transform.localPosition = new Vector3(0, 0, 0);
    }

    public void CloseEditor()
    {
        //editorPanel.SetActive(false);
        editorPanel.transform.localPosition = new Vector3 (10000, 10000, 0);
    }

    public Dictionary<Pin, Terminal> InstantiateTerminals(List<Pin> pins, bool output, Pin gnd)
    {
        foreach (GameObject t in editorPanel.transform.GetChild(output ? 2 : 3))
        {
            Destroy(t);
        }
        var dict = new Dictionary<Pin, Terminal>();
        foreach (Pin pin in pins)
        {
            var new_terminal = output ? Instantiate(inTerminal) : Instantiate(outTerminal);
            new_terminal.transform.SetParent(editorPanel.transform.GetChild(output ? 2 : 3).transform, false);
            new_terminal.name = pin.name;
            new_terminal.GetComponentInChildren<TMP_Text>().text = pin.name;

            dict.Add(pin, new_terminal.GetComponent<Terminal>());

            oupdict = dict;

            if (!output)
            {
                OutTerminal terminal = new_terminal.GetComponent<OutTerminal>();
                terminal.hardwarePin = pin;
                terminal.gndPin = gnd;
            }
        }
        return dict;
    }

    

}
