using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WireGenerator : MonoBehaviour
{
    public BSplineCurve curve;
    public float wireRadius = 0.0005f;
    public int radialSegments = 8;

    private Mesh mesh;
    private List<Vector3> vertices = new List<Vector3>();
    private List<int> triangles = new List<int>();
    private List<Vector3> normals = new List<Vector3>();

    void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        GenerateWire();
    }

    void Update()
    {
        // Regenerate if in editor for live updates
//#if UNITY_EDITOR
        //if (!Application.isPlaying)
        //{
            GenerateWire();
        //}
        //#endif
    }

    public void AddPinPoint(Pin pin, bool start, float offset1, float offset2)
    {
        GameObject p1 = new GameObject();
        p1.transform.SetPositionAndRotation(pin.transform.position + pin.transform.up * offset1, pin.transform.rotation);
        p1.transform.SetParent(transform);
        GameObject p2 = new GameObject();
        p2.transform.SetPositionAndRotation(pin.transform.position + pin.transform.up * offset2, pin.transform.rotation);
        p2.transform.SetParent(transform);


        p1.transform.SetParent(pin.transform);
        p2.transform.SetParent(pin.transform);

        if (start)
        {
            curve.controlPoints.Add(p1.transform);
            curve.controlPoints.Add(p2.transform);
        }
        else
        {
            curve.controlPoints.Add(p2.transform);
            curve.controlPoints.Add(p1.transform);
        }

        //curve.degree = start ? 3 : 2;
    }

    void GenerateWire()
    {
        if (curve == null || curve.controlPoints.Count < 2) return;

        vertices.Clear();
        triangles.Clear();
        normals.Clear();

        List<Vector3> pathPoints = curve.GetPoints();
        if (pathPoints.Count < 2) return;

        // Generate vertices along the path
        for (int i = 0; i < pathPoints.Count; i++)
        {
            Vector3 forward = Vector3.forward;

            if (i < pathPoints.Count - 1)
            {
                forward = (pathPoints[i + 1] - pathPoints[i]).normalized;
            }
            else if (i > 0)
            {
                forward = (pathPoints[i] - pathPoints[i - 1]).normalized;
            }

            Vector3 up = Vector3.Cross(forward, Vector3.right);
            if (up.magnitude == 0) up = Vector3.Cross(forward, Vector3.up);
            up.Normalize();
            Vector3 right = Vector3.Cross(forward, up).normalized;

            for (int j = 0; j < radialSegments; j++)
            {
                float angle = j * Mathf.PI * 2f / radialSegments;
                Vector3 radialOffset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * wireRadius;
                vertices.Add(pathPoints[i] + radialOffset);
                normals.Add((vertices[vertices.Count - 1] - pathPoints[i]).normalized);
            }
        }

        // Generate triangles
        for (int i = 0; i < pathPoints.Count - 1; i++)
        {
            for (int j = 0; j < radialSegments; j++)
            {
                int current = i * radialSegments + j;
                int next = i * radialSegments + (j + 1) % radialSegments;
                int nextSegment = (i + 1) * radialSegments + j;
                int nextSegmentNext = (i + 1) * radialSegments + (j + 1) % radialSegments;

                triangles.Add(current);
                triangles.Add(nextSegment);
                triangles.Add(next);

                triangles.Add(next);
                triangles.Add(nextSegment);
                triangles.Add(nextSegmentNext);
            }
        }

        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.normals = normals.ToArray();
        mesh.RecalculateBounds();
    }
}