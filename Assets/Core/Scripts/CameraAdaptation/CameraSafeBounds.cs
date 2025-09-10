using UnityEngine;

public class CameraSafeBoundsFOV : MonoBehaviour
{
    [SerializeField] private Renderer targetBounds;
    [SerializeField] private float padding = 1.2f;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        FitToBounds();
    }

    private void FitToBounds()
    {
        if (targetBounds == null || cam.orthographic) return;

        Bounds b = targetBounds.bounds;

        float distance = Vector3.Distance(transform.position, b.center);

        float requiredHeight = b.size.y * padding;

        float verticalFOV = 2f * Mathf.Atan(requiredHeight * 0.5f / distance) * Mathf.Rad2Deg;

        float requiredWidth = b.size.x * padding;
        float horizontalFOV = 2f * Mathf.Atan(requiredWidth * 0.5f / distance) * Mathf.Rad2Deg;

        float horizontalAsVertical = Mathf.Atan(Mathf.Tan(horizontalFOV * Mathf.Deg2Rad / 2f) / cam.aspect) * 2f * Mathf.Rad2Deg;

        cam.fieldOfView = Mathf.Max(verticalFOV, horizontalAsVertical);
    }
}
