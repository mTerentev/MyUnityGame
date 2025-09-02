using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SplineDrawer : MonoBehaviour
{
    public List<Vector3> controlPoints = new List<Vector3>();
    public int segmentsPerCurve = 20;
    public float lineWidth = 0.1f;
    public Material lineMaterial;
    
    private Mesh mesh;
    List<Vector3> splinePoints = new List<Vector3>();

    public List<Vector3> SplinePoints { get => splinePoints; set => splinePoints = value; }

    void Start()
    {
        Debug.Log(gameObject.tag);
        GenerateSpline();
        CreateLineMesh();
    }

    void GenerateSpline()
    {
        SplinePoints.Clear();
        
        if (controlPoints.Count < 2) return;
        
        for (int i = 0; i < controlPoints.Count - 1; i++)
        {
            Vector3 p0 = i > 0 ? controlPoints[i - 1] : controlPoints[i];
            Vector3 p1 = controlPoints[i];
            Vector3 p2 = controlPoints[i + 1];
            Vector3 p3 = (i + 2) < controlPoints.Count ? controlPoints[i + 2] : p2;

            for (int j = 0; j <= segmentsPerCurve; j++)
            {
                float t = j / (float)segmentsPerCurve;
                Vector3 point = CalculateCatmullRomPoint(t, p0, p1, p2, p3);
                SplinePoints.Add(point);
            }
        }
    }

    Vector3 CalculateCatmullRomPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        
        return 0.5f * ((2 * p1) + 
                      (-p0 + p2) * t + 
                      (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2 + 
                      (-p0 + 3 * p1 - 3 * p2 + p3) * t3);
    }

    void CreateLineMesh()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().material = lineMaterial;

        if (SplinePoints.Count < 2) return;

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        for (int i = 0; i < SplinePoints.Count; i++)
        {
            Vector3 forward = Vector3.zero;
            
            if (i < SplinePoints.Count - 1)
                forward += SplinePoints[i + 1] - SplinePoints[i];
            if (i > 0)
                forward += SplinePoints[i] - SplinePoints[i - 1];
            
            forward.Normalize();
            Vector3 left = new Vector3(-forward.z, forward.y, forward.x);
            
            vertices.Add(SplinePoints[i] - left * lineWidth * 0.5f);
            vertices.Add(SplinePoints[i] + left * lineWidth * 0.5f);
            
            float uvValue = i / (float)SplinePoints.Count;
            uvs.Add(new Vector2(0, uvValue));
            uvs.Add(new Vector2(1, uvValue));
            
            if (i > 0)
            {
                int startIndex = i * 2;
                triangles.Add(startIndex - 2);
                triangles.Add(startIndex - 1);
                triangles.Add(startIndex);
                
                triangles.Add(startIndex - 1);
                triangles.Add(startIndex + 1);
                triangles.Add(startIndex);
            }
        }
        
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
    }

    public float DistanceToSpline(Vector3 point)
    {
        if (SplinePoints.Count == 0) return float.MaxValue;
        if (SplinePoints.Count == 1) return Vector3.Distance(point, SplinePoints[0]);
        
        float minDistance = float.MaxValue;
        
        for (int i = 0; i < SplinePoints.Count - 1; i++)
        {
            float distance = DistanceToLineSegment(SplinePoints[i], SplinePoints[i + 1], point);
            if (distance < minDistance)
            {
                minDistance = distance;
            }
        }
        
        return minDistance;
    }

    float DistanceToLineSegment(Vector3 a, Vector3 b, Vector3 point)
    {
        Vector3 ab = b - a;
        Vector3 ap = point - a;
        
        float magnitudeAB = ab.sqrMagnitude;
        float abapProduct = Vector3.Dot(ap, ab);
        float distance;
        
        if (magnitudeAB == 0)
        {
            distance = Vector3.Distance(point, a);
        }
        else
        {
            float t = Mathf.Clamp01(abapProduct / magnitudeAB);
            Vector3 closestPoint = a + ab * t;
            distance = Vector3.Distance(new Vector3(point.x, 0, point.z), closestPoint);
        }
        
        return distance;
    }

    void OnDrawGizmos()
    {
        if (controlPoints == null) return;
        
        Gizmos.color = Color.red;
        foreach (var point in controlPoints)
        {
            Gizmos.DrawSphere(point, 0.1f);
        }
        
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < SplinePoints.Count - 1; i++)
            {
                Gizmos.DrawLine(SplinePoints[i], SplinePoints[i + 1]);
            }
        }
    }
}