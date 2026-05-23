using UnityEngine;
using UnityEngine.UI;

public class UILine : MaskableGraphic
{
    public Vector2 startPoint;
    public Vector2 endPoint;
    public float lineWidth = 2f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Vector2 direction = (endPoint - startPoint).normalized;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x) * lineWidth * 0.5f;

        Vector3[] verts = new Vector3[4]
        {
            startPoint + perpendicular,
            startPoint - perpendicular,
            endPoint + perpendicular,
            endPoint - perpendicular
        };

        for (int i = 0; i < 4; i++)
            vh.AddVert(verts[i], color, Vector2.zero);

        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 1, 3);
    }
}