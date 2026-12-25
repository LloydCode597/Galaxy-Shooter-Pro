
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFitter : MonoBehaviour
{
    [SerializeField, Min(1f)]
    private float _coverage = 1.02f;

    private Camera _mainCamera;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }

        if (_mainCamera == null ||
            _spriteRenderer.sprite == null)
        {
            return;
        }

        FitBackground();
    }

    private void FitBackground()
    {
        float distance = Vector3.Dot(
            transform.position -
            _mainCamera.transform.position,
            _mainCamera.transform.forward
        );

        if (distance <= 0f)
        {
            return;
        }

        Vector3 bottomLeft =
            _mainCamera.ViewportToWorldPoint(
                new Vector3(0f, 0f, distance)
            );

        Vector3 topRight =
            _mainCamera.ViewportToWorldPoint(
                new Vector3(1f, 1f, distance)
            );

        float cameraWidth = topRight.x - bottomLeft.x;
        float cameraHeight = topRight.y - bottomLeft.y;

        Bounds spriteBounds = _spriteRenderer.bounds;

        if (spriteBounds.size.x <= 0f ||
            spriteBounds.size.y <= 0f)
        {
            return;
        }

        float widthScale =
            cameraWidth / spriteBounds.size.x;

        float heightScale =
            cameraHeight / spriteBounds.size.y;

        float scaleFactor =
            Mathf.Max(widthScale, heightScale) *
            _coverage;

        Vector3 scale = transform.localScale;

        transform.localScale = new Vector3(
            scale.x * scaleFactor,
            scale.y * scaleFactor,
            scale.z
        );

        // Center the background on the camera.
        Vector3 cameraCenter = (bottomLeft + topRight) / 2f;

        Vector3 offset = cameraCenter -
            _spriteRenderer.bounds.center;

        transform.position += new Vector3(
            offset.x,
            offset.y,
            0f
        );
    }
}
