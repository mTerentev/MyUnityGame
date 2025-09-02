using UnityEngine;

public class DistanceToSpline : MonoBehaviour
{
    public float currentDistance;

    private SplineDrawer splineDrawer;

    void Start()
    {
        splineDrawer = GameObject.FindGameObjectWithTag("Line Spline").GetComponent<SplineDrawer>();
        
    }

    void Update()
    {
        //Debug.Log(GameObject.FindGameObjectWithTag("Line Spline").GetComponent<SplineDrawer>());
        //splineDrawer = GameObject.FindGameObjectWithTag("Line Spline").GetComponent<SplineDrawer>();
        //Debug.Log(splineDrawer);
        if (splineDrawer != null)
        {
            Vector3 p = FindClosestPointOnSpline();
            float sign = Mathf.Sign(Vector3.Dot(p-transform.position, transform.forward));

            currentDistance = splineDrawer.DistanceToSpline(transform.position) * sign;
            //Debug.Log("Distance to spline: " + currentDistance);
        }
    }

    void OnDrawGizmos()
    {
        if (splineDrawer != null && splineDrawer.SplinePoints != null && splineDrawer.SplinePoints.Count > 0)
        {
            Gizmos.color = Color.blue;
            Vector3 closestPoint = FindClosestPointOnSpline();
            Gizmos.DrawLine(transform.position, closestPoint);
        }
    }

    Vector3 FindClosestPointOnSpline()
    {
        if (splineDrawer.SplinePoints.Count == 0) return transform.position;
        if (splineDrawer.SplinePoints.Count == 1) return splineDrawer.SplinePoints[0];

        float minDistance = float.MaxValue;
        Vector3 closestPoint = splineDrawer.SplinePoints[0];

        for (int i = 0; i < splineDrawer.SplinePoints.Count - 1; i++)
        {
            Vector3 lineStart = splineDrawer.SplinePoints[i];
            Vector3 lineEnd = splineDrawer.SplinePoints[i + 1];

            Vector3 line = lineEnd - lineStart;
            Vector3 pointToStart = transform.position - lineStart;

            float magnitudeAB = line.sqrMagnitude;
            float abapProduct = Vector3.Dot(pointToStart, line);
            float t = Mathf.Clamp01(abapProduct / magnitudeAB);

            Vector3 pointOnLine = lineStart + line * t;
            float distance = Vector3.Distance(transform.position, pointOnLine);

            if (distance < minDistance)
            {
                minDistance = distance;
                closestPoint = pointOnLine;
            }
        }

        return closestPoint;
    }
}