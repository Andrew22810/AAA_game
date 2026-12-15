using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PickupMarkerManager : MonoBehaviour
{
    [SerializeField, Min(1f)]
    private float screenMargin = 55f;

    [SerializeField, Min(16f)]
    private float markerSize = 64f;

    [SerializeField, Min(1f)]
    private float iconSize = 30f;

    [SerializeField, Min(1f)]
    private float arrowSize = 18f;

    private Camera _camera;
    private Texture2D _arrowTexture;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _arrowTexture = CreateArrowTexture();
    }

    private void OnDestroy()
    {
        if (_arrowTexture != null)
        {
            Destroy(_arrowTexture);
        }
    }

    private void OnGUI()
    {
        if (_camera == null || _arrowTexture == null)
        {
            return;
        }

        for (int i = PickupDirectionMarker.ActiveMarkers.Count - 1; i >= 0; i--)
        {
            PickupDirectionMarker marker =
                PickupDirectionMarker.ActiveMarkers[i];

            if (marker == null || marker.MarkerIcon == null)
            {
                continue;
            }

            Vector3 screenPosition =
                _camera.WorldToScreenPoint(marker.transform.position);

            bool isVisible =
                screenPosition.z > 0f &&
                screenPosition.x >= 0f &&
                screenPosition.x <= Screen.width &&
                screenPosition.y >= 0f &&
                screenPosition.y <= Screen.height;

            if (!isVisible)
            {
                DrawMarker(marker.MarkerIcon, screenPosition);
            }
        }
    }

    private void DrawMarker(Sprite icon, Vector3 targetPosition)
    {
        Vector2 screenCenter =
            new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        Vector2 targetScreenPosition =
            new Vector2(targetPosition.x, Screen.height - targetPosition.y);

        Vector2 direction = targetScreenPosition - screenCenter;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        direction.Normalize();

        float halfMarker = markerSize * 0.5f;

        float horizontalLimit =
            Mathf.Max(0f, Screen.width * 0.5f - screenMargin - halfMarker);

        float verticalLimit =
            Mathf.Max(0f, Screen.height * 0.5f - screenMargin - halfMarker);

        float scaleX = Mathf.Abs(direction.x) > 0.001f
            ? horizontalLimit / Mathf.Abs(direction.x)
            : float.MaxValue;

        float scaleY = Mathf.Abs(direction.y) > 0.001f
            ? verticalLimit / Mathf.Abs(direction.y)
            : float.MaxValue;

        float scale = Mathf.Min(scaleX, scaleY);

        Vector2 markerCenter = screenCenter + direction * scale;

        Vector2 iconCenter =
            markerCenter - direction * (arrowSize * 0.35f);

        Vector2 arrowCenter =
            markerCenter + direction * (iconSize * 0.45f);

        Rect iconRect = new Rect(
            iconCenter.x - iconSize * 0.5f,
            iconCenter.y - iconSize * 0.5f,
            iconSize,
            iconSize
        );

        GUI.DrawTexture(
            iconRect,
            icon.texture,
            ScaleMode.ScaleToFit,
            true
        );

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;

        Matrix4x4 previousMatrix = GUI.matrix;

        GUIUtility.RotateAroundPivot(angle, arrowCenter);

        GUI.DrawTexture(
            new Rect(
                arrowCenter.x - arrowSize * 0.5f,
                arrowCenter.y - arrowSize * 0.5f,
                arrowSize,
                arrowSize
            ),
            _arrowTexture
        );

        GUI.matrix = previousMatrix;
    }

    private Texture2D CreateArrowTexture()
    {
        const int size = 16;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        Color clear = new Color(0f, 0f, 0f, 0f);
        Color white = Color.white;

        Color[] pixels = new Color[size * size];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = clear;
        }

        for (int y = 0; y < size; y++)
        {
            int halfWidth = (size - 1 - y) / 2;

            for (int x = size / 2 - halfWidth;
                 x <= size / 2 + halfWidth;
                 x++)
            {
                pixels[y * size + x] = white;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return texture;
    }
}
