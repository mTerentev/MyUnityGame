using UnityEngine;
using System.Collections.Generic;

public class BSplineCurve : MonoBehaviour
{
    public List<Transform> controlPoints = new List<Transform>();
    [Range(0.01f, 1f)] public float resolution = 0.05f;

    public Vector3 GetPoint(float t)
    {
        if (controlPoints.Count < 2) return Vector3.zero;

        // Make a copy of the control points list
        List<Vector3> points = new List<Vector3>();
        foreach (Transform t1 in controlPoints) points.Add(t1.position);

        // De Casteljau's algorithm
        while (points.Count > 1)
        {
            List<Vector3> newPoints = new List<Vector3>();
            for (int i = 0; i < points.Count - 1; i++)
            {
                newPoints.Add(Vector3.Lerp(points[i], points[i + 1], t));
            }
            points = newPoints;
        }

        return points[0];
    }

    public List<Vector3> GetPoints()
    {
        List<Vector3> points = new List<Vector3>();

        if (controlPoints.Count < 2) return points;

        for (float t = 0; t <= 1f; t += resolution)
        {
            points.Add(GetPoint(t));
        }

        // Ensure we always include the end point
        if (points.Count == 0 || points[points.Count - 1] != controlPoints[controlPoints.Count - 1].position)
        {
            points.Add(controlPoints[controlPoints.Count - 1].position);
        }

        return points;
    }

    void OnDrawGizmos()
    {
        if (controlPoints.Count < 2) return;

        Gizmos.color = Color.white;
        List<Vector3> points = GetPoints();
        for (int i = 0; i < points.Count - 1; i++)
        {
            Gizmos.DrawLine(points[i], points[i + 1]);
        }

        // Draw control points
        Gizmos.color = Color.red;
        foreach (Transform point in controlPoints)
        {
            Gizmos.DrawSphere(point.position, 10);
        }
    }
}