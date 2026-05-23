using UnityEngine;

public class MouseUtil
{
    private static Camera camera = Camera.main;

    public static Vector3 GetMousePositionInWorldSpace(float  zValue = 0f)
    {
        if(camera == null) camera = Camera.main;

        Plane dragPlane = new(camera.transform.forward, new Vector3(0f, 0f, zValue));
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        if(dragPlane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }

        return Vector3.zero;
    }
}
