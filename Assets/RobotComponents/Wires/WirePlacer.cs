
using System.Collections.Generic;
using Dreamteck.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

public class WirePlacer : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RobotEditor redit;
    [SerializeField] private ElectricSimulator esim;
    [SerializeField] private GameObject wgen;
    [SerializeField] private float offset1;
    [SerializeField] private float offset2;
    private WireGenerator wire;
    private List<Pin> pins;
    private float radius;
    private GameObject endPoint1;
    private GameObject endPoint2;

    public List<Pin> Pins { get => pins; set => pins = value; }
    public float Radius { get => radius; set => radius = value; }

    public void OnPointerClick(PointerEventData eventData)
    {
        Ray ray = Camera.main.ScreenPointToRay(eventData.position);
        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity)) return;

        Pin pin = hit.collider.gameObject.transform.parent.gameObject.GetComponent<Pin>();

        if (pin == null) return;

        

        //wire.AddPinPoint(pin, false);

        foreach (Pin p in pins)
        {
            p.Highlight(false);
        }

        wire.gameObject.GetComponent<Wire>().AddPin("end", pin);
        //wire.gameObject.GetComponent<Wire>().Pins.Add(pin);

        esim.AddRobotComponent(wire.gameObject);
        redit.Robot.Add(wire.gameObject);

        gameObject.SetActive(false);
    }

    public void Run(PointerEventData eventData, GameObject wireModel, float wireDiameter, Material material)
    {
        
        Ray ray = Camera.main.ScreenPointToRay(eventData.position);
        Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity);
        
        Pin pin = null;
        try
        {
            pin = hit.collider.gameObject.transform.parent.gameObject.GetComponent<Pin>();
        }
        catch
        { }
        if (pin == null)
        {
            Destroy(wireModel);
            gameObject.SetActive(false);
            return;
        }
        //makingWire = true;

        wire = Instantiate(wgen).GetComponent<WireGenerator>();
        //wire.gameObject.AddComponent<Renderer>().material = material;

        wire.wireRadius = wireDiameter / 2.0f;

        wire.AddPinPoint(pin, true, offset1, offset2);

        foreach (Pin p in pins)
        {
            p.Highlight(true);
        }

        endPoint1 = new GameObject();
        endPoint2 = new GameObject();
        wire.curve.controlPoints.Add(endPoint1.transform);
        wire.curve.controlPoints.Add(endPoint2.transform);

        wire.gameObject.GetComponent<Wire>().AddPin("begin", pin);

        wire.gameObject.transform.parent = redit.RobotBase.transform;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        redit.gameObject.GetComponentInChildren<CameraOrbitController>().active = true;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity)) return;

        Pin pin = null;
        try {
            pin = hit.collider.gameObject.transform.parent.gameObject.GetComponent<Pin>();
        }catch { }

        Destroy(wire.curve.controlPoints.PopLast().gameObject);
        Destroy(wire.curve.controlPoints.PopLast().gameObject);

        if (pin != null)
        {
            wire.AddPinPoint(pin, false, offset1, offset2);
            return;
        }

        endPoint1 = new GameObject();
        endPoint2 = new GameObject();
        endPoint1.transform.SetPositionAndRotation(hit.point + hit.normal * offset1, new Quaternion());
        endPoint2.transform.SetPositionAndRotation(endPoint1.transform.position + hit.normal * offset2, new Quaternion());
        wire.curve.controlPoints.Add(endPoint2.transform);
        wire.curve.controlPoints.Add(endPoint1.transform);
    }
}
