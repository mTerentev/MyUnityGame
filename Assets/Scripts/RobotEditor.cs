using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Collections;
using Dreamteck.Utilities;

public class RobotEditor : MonoBehaviour
{
    [Header("UI References")]
    public Transform componentsContent; // Assign the Content object in Inspector
    public GameObject componentButtonPrefab;
    public GameObject wireButtonPrefab;

    public GameObject load;

    [Header("Components Database")] 
    public List<RobotComponent> allComponents = new List<RobotComponent>();
    public List<RobotComponent> wires = new List<RobotComponent>();

    [Header("Settings")]
    [SerializeField] private float previewAlpha = 0.6f;
    [SerializeField] private LayerMask placementLayer; // Initial placement layer
    [SerializeField] private float placementOffset = 0.1f; // Distance above surface

    [Header("Rotation Settings")]
    [SerializeField] private float rotationStep = 90f; // Degrees to rotate per keypress
    [SerializeField] private float rotationDuration = 0.3f; // Time (seconds) to complete rotation

    [SerializeField] private ElectricSimulator esim;

    private List<GameObject> robot = new List<GameObject>();
    public GameObject RobotBase;

    private GameObject newPart;
    private GameObject parentPart;
    private Vector3 dragOffset;
    private bool isValidPlacement;
    private Material[] originalMaterials;
    private Material[] previewMaterials;
    private static bool firstPartPlaced = false; // Track if first part is placed

    private Vector3 normal;
    private Quaternion rotationTarget;
    private bool isRotating = false;

    [SerializeField] private GameObject wirePlacer;
    [SerializeField] private Material wireMaterial;

    public List<GameObject> Robot { get => robot; set => robot = value; }

    private List<Pin> pins = new List<Pin>();

    void Update()
    {
        if (newPart != null && Input.GetKeyDown(KeyCode.R))
        {
            rotationTarget = rotationTarget * Quaternion.AngleAxis(rotationStep, Vector3.up);
            if (!isRotating)
            {
                StartCoroutine(SmoothRotatePreview());
            }
        }

        if (Input.GetKey(KeyCode.Z) && Input.GetKeyDown(KeyCode.X)) {
            RemovePart(Robot.PopLast());
        }
    }
    IEnumerator SmoothRotatePreview()
    {
        isRotating = true;
        Quaternion startRotation = newPart.transform.rotation;

        float elapsed = 0f;
        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / rotationDuration);
            newPart.transform.rotation = Quaternion.Slerp(startRotation, rotationTarget, t);
            yield return null;
        }

        // Ensure final rotation is exact
        newPart.transform.rotation = rotationTarget;
        isRotating = false;
        // Update validity check
        //isValidPlacement = CheckValidPlacement(hit);
        //SetPreviewColor(isValidPlacement);
    }

    void Start()
    {
        PopulateComponentsList();

        if (load == null)
        {
            RobotBase = Instantiate(new GameObject());
            RobotBase.name = "Robot";
            return;
        }

        RobotBase = load;
        firstPartPlaced = true;

        foreach ( var c in load.GetComponentsInChildren<RobotComponent>())
        {
            Robot.Add(c.gameObject);

            //part.transform.parent = RobotBase.transform;


            RobotElectricComponent electricComponent = c.gameObject.GetComponent<RobotElectricComponent>();
            if (electricComponent == null) continue;

            foreach (KeyValuePair<string, Pin> pin in electricComponent.GetPins())
            {
                pins.Add(pin.Value);
            }
            //pins.AddRange(electricComponent.GetPins());

            esim.AddRobotComponent(c.gameObject);
        }

    }

    public void PopulateComponentsList()
    {
        // Clear existing buttons
        foreach (Transform child in componentsContent)
        {
            Destroy(child.gameObject);
        }

        // Create buttons for each component
        foreach (RobotComponent component in allComponents)
        {
            if(component == null || component.gameObject == null) continue;
            
            CreateComponentButton(component, componentButtonPrefab);
        }
        // Create buttons for each wire
        foreach (RobotComponent wire in wires)
        {
            if (wire == null || wire.gameObject == null) continue;
            
            CreateComponentButton(wire, wireButtonPrefab);
        }
    }

    void CreateComponentButton(RobotComponent component, GameObject buttonPrefab)
    {
        GameObject button = Instantiate(buttonPrefab, componentsContent);
        
        // Set button visuals
        Image icon = button.GetComponent<Image>();
        if (icon != null && component.icon != null)
        {
            icon.sprite = component.icon;
        }

        // Set button functionality
        ComponentButtonUI buttonUI = button.GetComponent<ComponentButtonUI>();
        if(buttonUI != null)
        {
            buttonUI.Initialize(component, this);
        }
        else
        {
            Debug.LogError("ComponentButtonUI script missing on button prefab!");
        }
    }

    private void InstantiateComponent(PointerEventData eventData, ComponentButtonUI btn)
    {
        isRotating = false;

        ComponentButtonUI button = btn;

        if (button.Component.gameObject == null) return;

        // Instantiate the actual prefab as preview
        newPart = Instantiate(button.Component.gameObject);
        newPart.name = button.Component.name;

        RobotElectricComponent electricComponent = newPart.GetComponent<RobotElectricComponent>();
        if (electricComponent == null) return;

        //pins.AddRange(electricComponent.GetPins());
        


        //// Calculate initial offset
        //UpdateDragPosition(eventData.position);
    }

    public void OnComponentBeginDrag(PointerEventData eventData, ComponentButtonUI btn)
    {
        InstantiateComponent(eventData, btn);

        // Disable physics during drag
        DisablePhysics(newPart);

        // Store original materials and create transparent copies
        //CacheAndModifyMaterials(newPart);
    }
    public void OnWireBeginDrag(PointerEventData eventData, WireButton btn)
    {
        InstantiateComponent(eventData, btn);
        foreach (Pin pin in pins)
        {
            pin.Highlight(true);
        }
    }

    public void OnComponentDrag(PointerEventData eventData)
    {
        if (newPart == null) return;

        UpdateDragPosition(eventData.position);
    }
    public void OnWireDrag(PointerEventData eventData)
    {
        if (newPart == null) return;

        //UpdateDragPosition(eventData.position);
        newPart.transform.position = Camera.main.transform.position + Camera.main.ScreenPointToRay(eventData.position + new Vector2(100f, -100f)).direction*0.2f;

        Ray ray = Camera.main.ScreenPointToRay(eventData.position);
        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, placementLayer)) return;

        Pin pin = null;
        try
        {
            pin = hit.collider.gameObject.transform.parent.gameObject.GetComponent<Pin>();
        }
        catch {
            return;
        }

        foreach (Pin p in pins)
        {
            p.Highlight(pin == null);
        }
        if (pin != null)
        {
            pin.Highlight(true);
        }
    }
    
    public void OnComponentEndDrag(PointerEventData eventData)
    {

        if (newPart == null) return;

        if (isValidPlacement)
        {
            
            // Restore original materials
            //RestoreMaterials(newPart);

            // Enable physics
            EnableCollider(newPart);
            if (firstPartPlaced)
            {
                EnablePhysics(newPart);
            }

            // Add component to the robot
            AddNewPart(newPart);

            // Fix part
            if (parentPart != null && firstPartPlaced)
            {
                Rigidbody newrb = newPart.GetComponentInChildren<Rigidbody>();
                FixedJoint joint = newrb.gameObject.AddComponent<FixedJoint>();
                joint.connectedBody = parentPart.GetComponent<Rigidbody>();

            }

            // Make kinematic so it stays in place
            Rigidbody rb = newPart.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            // Clear reference
            newPart = null;

            // Mark first placement
            firstPartPlaced = true; 
        }
        else
        {
            Destroy(newPart);
        }
    }
    public void OnWireEndDrag(PointerEventData eventData)
    {
        wirePlacer.SetActive(true);
        WirePlacer placer = wirePlacer.GetComponent<WirePlacer>();
        placer.Pins = pins;
        placer.Run(eventData, newPart, 0.001f, wireMaterial);
        Destroy(newPart);
    }

    void UpdateDragPosition(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, placementLayer))
        {
            parentPart = hit.collider.gameObject;

            var snapPoint = parentPart.GetComponent<SnapPoint>();
            // Position with slight offset above surface
            newPart.transform.position = snapPoint == null ? hit.point + hit.normal * (firstPartPlaced ? placementOffset : 0.1f) : snapPoint.snapTransform.position;
            if (snapPoint != null)
            {
                newPart.transform.rotation = snapPoint.snapTransform.rotation;
            }
            if (!isRotating && hit.normal != normal && snapPoint == null)
            {
                normal = hit.normal;
                rotationTarget = Quaternion.FromToRotation(Vector3.up, hit.normal);
                StartCoroutine(SmoothRotatePreview());
            }
            

            // Align with surface normal (optional)
            // dragPreview.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            // Check placement validity
            isValidPlacement = CheckValidPlacement(hit);
            //SetPreviewColor(isValidPlacement);
        }
    }

    void CacheAndModifyMaterials(GameObject preview)
    {
        Renderer[] renderers = preview.GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[renderers.Length];
        previewMaterials = new Material[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].material;
            previewMaterials[i] = new Material(originalMaterials[i])
            {
                color = new Color(originalMaterials[i].color.r,
                                originalMaterials[i].color.g,
                                originalMaterials[i].color.b,
                                previewAlpha)
            };
            renderers[i].material = previewMaterials[i];
        }
    }

    void RestoreMaterials(GameObject preview)
    {
        Renderer[] renderers = preview.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            if (i < originalMaterials.Length)
            {
                renderers[i].material = originalMaterials[i];
            }
        }
    }

    void SetPreviewColor(bool valid)
    {
        Color highlightColor = valid ? Color.green : Color.red;
        highlightColor.a = previewAlpha;

        foreach (Material mat in previewMaterials)
        {
            if (mat != null)
            {
                mat.color = highlightColor;
            }
        }
    }

    void DisablePhysics(GameObject obj)
    {
        Collider[] colliders = obj.GetComponentsInChildren<Collider>(true);
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        Rigidbody[] rbs = obj.GetComponentsInChildren<Rigidbody>(true);
        foreach (Rigidbody rb in rbs)
        {
            if (rb != null)
            {
                rb.isKinematic = true;
            }
        }
    }

    void EnablePhysics(GameObject obj)
    {
        Collider[] colliders = obj.GetComponentsInChildren<Collider>(true);
        foreach (Collider col in colliders)
        {
            col.enabled = true;
        }

        Rigidbody[] rbs = obj.GetComponentsInChildren<Rigidbody>(true);
        foreach (Rigidbody rb in rbs)
        {
            if (rb != null)
            {
                rb.isKinematic = false;
            }
        }
    }

    void EnableCollider(GameObject obj)
    {
        Collider[] colliders = obj.GetComponentsInChildren<Collider>(true);
        foreach (Collider col in colliders)
        {
            col.enabled = true;
        }
    }

    bool CheckValidPlacement(RaycastHit hit)
    {
        // 1. Check if surface is valid
        //if (hit.collider == null) return false;

        //// 2. Check for overlaps with other objects
        //Collider[] colliders = Physics.OverlapBox(
        //    dragPreview.transform.position,
        //    dragPreview.GetComponentInChildren<Collider>().bounds.extents * 0.9f,
        //    dragPreview.transform.rotation);

        //foreach (Collider col in colliders)
        //{
        //    if (col != null && col.gameObject != dragPreview && !col.isTrigger)
        //    {
        //        return false;
        //    }
        //}

        // 3. Check surface angle (optional)
        // float maxAngle = 45f;
        // if (Vector3.Angle(hit.normal, Vector3.up) > maxAngle)
        // {
        //     return false;
        // }

        return true;
    }

    private void AddNewPart(GameObject part)
    {
        Robot.Add(part);

        part.transform.parent = RobotBase.transform;
        

        RobotElectricComponent electricComponent = part.GetComponent<RobotElectricComponent>();
        if (electricComponent == null) return;

        foreach (KeyValuePair<string, Pin> pin in electricComponent.GetPins())
        {
            pins.Add(pin.Value);
        }
        //pins.AddRange(electricComponent.GetPins());

        esim.AddRobotComponent(part);
    }

    private void RemovePart(GameObject part)
    {
        try
        {
            Robot.Remove(part);
            Destroy(part);
        }
        catch { }

        esim.RemoveRobotComponent(part);

        RobotElectricComponent electricComponent = part.GetComponent<RobotElectricComponent>();
        if (electricComponent == null) return;

        foreach (KeyValuePair<string, Pin> pin in electricComponent.GetPins())
        {
            pins.Remove(pin.Value);
        }

        
        
    }
    void OnDestroy()
    {
        // Clean up material instances
        if (previewMaterials != null)
        {
            foreach (Material mat in previewMaterials)
            {
                if (mat != null) Destroy(mat);
            }
        }
    }

}

