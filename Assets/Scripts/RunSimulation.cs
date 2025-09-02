using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class RunSimulation : MonoBehaviour
{
    [SerializeField]
    private RobotEditor m_Editor;

    [Header("Settings")]
    public Button runButton;              // Assign in Inspector
    public float delayBeforeRun = 1f;     // Countdown before physics starts
    public bool disableKinematic = true;  // Whether to disable kinematic state

    [Header("Visual Feedback")]
    public Text countdownText;           // Optional UI text
    public Color readyColor = Color.green;
    public Color countingColor = Color.yellow;

    private bool simulationRunning = false;

    void Start()
    {
        if (runButton != null)
        {
            runButton.onClick.AddListener(StartSimulation);
            
        }
    }

    public void StartSimulation()
    {
        if (simulationRunning) return;
        
        simulationRunning = true;
        //StartCoroutine(RunSimulationRoutine());

        List<GameObject> robotParts = m_Editor.Robot;
        foreach (GameObject part in robotParts)
        {
            EnablePhysics(part, true);
        }
        runButton.interactable = false;
    }

    private System.Collections.IEnumerator RunSimulationRoutine()
    {
        // Optional countdown
        if (countdownText != null)
        {
            float timer = delayBeforeRun;
            while (timer > 0)
            {
                countdownText.text = Mathf.CeilToInt(timer).ToString();
                countdownText.color = countingColor;
                timer -= Time.deltaTime;
                yield return null;
            }
            countdownText.text = "RUNNING";
            countdownText.color = readyColor;
        }
        else
        {
            yield return new WaitForSeconds(delayBeforeRun);
        }

        // Enable physics for all robot components
        GameObject[] robotParts = GameObject.FindGameObjectsWithTag("RobotComponent");
        foreach (GameObject part in robotParts)
        {
            EnablePhysics(part, true);
        }

        // Disable the button after use if desired
        runButton.interactable = false;
    }

    private void EnablePhysics(GameObject obj, bool enable)
    {
        //Collider[] colliders = obj.GetComponentsInChildren<Collider>(true);
        //foreach (Collider col in colliders)
        //{
        //    col.enabled = enable;
        //}

        //Rigidbody rb = obj.GetComponent<Rigidbody>();
        Rigidbody[] rbs = obj.GetComponentsInChildren<Rigidbody>(true);
        foreach (Rigidbody rb in rbs)
        {
            if (rb != null)
            {
                rb.isKinematic = !enable;
            }
            if (enable)
            {
                rb.WakeUp(); // Ensure rigidbody is active
            }
        }

        //// Enable all colliders
        //Collider[] colliders = obj.GetComponentsInChildren<Collider>();
        //foreach (Collider col in colliders)
        //{
        //    col.enabled = enable;
        //}

        //// Optional: Add force to start movement
        //if (enable && rb != null)
        //{
        //    rb.AddForce(Random.insideUnitSphere * 0.1f, ForceMode.Impulse);
        //}
    }

    // Call this to reset the simulation
    public void ResetSimulation()
    {
        simulationRunning = false;
        runButton.interactable = true;
        
        if (countdownText != null)
        {
            countdownText.text = "READY";
        }
    }
}