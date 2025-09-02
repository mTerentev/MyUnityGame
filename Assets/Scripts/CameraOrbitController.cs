using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class CameraOrbitController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Settings")]
    new public GameObject camera;
    public Transform target;
    public float min_distance = 0.5f;
    public float max_distance = 10f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 80f;
    public float rotationSpeed = 5f;
    public float zoomSpeed = 2f;
    public float panSpeed = 0.5f; // Added for pan control

    [Header("Current Values")]
    [SerializeField] private float currentX = 0f;
    [SerializeField] private float currentY = 30f;

    private float distance;
    private Vector3 panOffset = Vector3.zero; // Added for pan offset storage

    public bool active;

    private void Start()
    {
        active = true;
        distance = (min_distance + max_distance) / 2;
    }

    void LateUpdate()
    {
        if (!active) return;

        if (target == null) return;

        HandleMouseInput();
        UpdateCameraPosition();
    }

    void HandleMouseInput()
    {
        // Rotation with right mouse drag
        if (Input.GetMouseButton(1)) // Right mouse button
        {
            currentX += Input.GetAxis("Mouse X") * rotationSpeed;
            currentY -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);
        }

        // Pan with middle mouse drag (NEW)
        if (Input.GetMouseButton(2)) // Middle mouse button
        {
            panOffset -= camera.transform.right * Input.GetAxis("Mouse X") * panSpeed;
            panOffset -= camera.transform.up * Input.GetAxis("Mouse Y") * panSpeed;
        }

        // Zoom with scroll wheel
        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, min_distance, max_distance);
    }

    void UpdateCameraPosition()
    {
        Vector3 direction = new Vector3(0, 0, -distance);
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 position = rotation * direction + target.position + panOffset; // Added panOffset

        camera.transform.position = position;
        camera.transform.LookAt(target.position + panOffset); // Look at panned position
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        active = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        active = false;
    }
}