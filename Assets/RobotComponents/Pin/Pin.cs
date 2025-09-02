using UnityEngine;

public class Pin : MonoBehaviour
{
    [SerializeField]
    private float voltage;
    [SerializeField]
    private int node;

    public float Voltage { get => voltage; set => voltage = value; }
    public int Node { get => node; set => node = value; }

    private GameObject pinBody;
    private Material appearance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pinBody = this.gameObject.transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    public void UpdateVoltage(ElectricSimulator Esim)
    {
        float v = Esim.Solution[node];
        //Voltage = float.IsNaN(v) ? 0 : v;
        Voltage = v;
    }

    public void Highlight(bool highlight)
    {
        pinBody.SetActive(highlight);
    }
}
