using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//[RequireComponent(typeof(Image))]
public class UISpline : Graphic, IPointerClickHandler
{
    public Vector2[] controlPoints = new Vector2[4];
    public int segments = 20;
    public float thickness = 20;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (controlPoints.Length != 4) return;

        Vector2 oldPoint = new();
        for (int i = 0; i <= segments+2; i++)
        {
            float t = i / (float)segments;
            Vector2 point = CalculateBezierPoint(t,
                controlPoints[0],
                controlPoints[1],
                controlPoints[2],
                controlPoints[3]);

            if (i == 0)
            {
                oldPoint = point;
                continue;
            }

            var v = new Vector3((point - oldPoint).x, (point - oldPoint).y, 0);

            var v1 = Vector3.Cross(v, Vector3.forward);

            var v2 = new Vector2(v1.x, v1.y).normalized;



            Vector2 point1 = oldPoint + v2 * thickness/2;
            Vector2 point2 = oldPoint - v2 * thickness/2;

            vh.AddVert(point1, color, Vector2.zero);
            vh.AddVert(point2, color, Vector2.zero);

            if (i > 1 && i < segments + 2)
            {
                int I = 2 * i;
                vh.AddTriangle(I - 4, I - 3, I - 2);
                vh.AddTriangle(I - 3, I - 2, I - 1);
            }
            oldPoint = point;
        }
    }

    Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector2 p = uuu * p0;
        p += 3 * uu * t * p1;
        p += 3 * u * tt * p2;
        p += ttt * p3;

        return p;
    }

    public void UpdateSpline()
    {
        SetVerticesDirty();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log(eventData.button);
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log(((Texture2D)this.mainTexture).GetPixel((int)eventData.position.x, (int)eventData.position.y));
        }
    }
}