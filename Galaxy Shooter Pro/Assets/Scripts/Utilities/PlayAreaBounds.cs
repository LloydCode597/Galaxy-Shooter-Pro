
using UnityEngine;

public static class PlayAreaBounds
{
    public const float OffscreenMargin = 1f;

    public static bool TryGetBounds(out Rect bounds)
    {
        Camera camera = Camera.main;

        if (camera == null)
        {
            bounds = default;
            return false;
        }

        // Gameplay takes place on the Z = 0 plane.
        float distance = -camera.transform.position.z;

        if (distance <= 0f)
        {
            bounds = default;
            return false;
        }

        Vector3 bottomLeft = camera.ViewportToWorldPoint(
            new Vector3(0f, 0f, distance)
        );

        Vector3 topRight = camera.ViewportToWorldPoint(
            new Vector3(1f, 1f, distance)
        );

        bounds = Rect.MinMaxRect(
            bottomLeft.x,
            bottomLeft.y,
            topRight.x,
            topRight.y
        );

        return true;
    }
}
