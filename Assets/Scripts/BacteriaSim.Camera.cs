using UnityEngine;

/// <summary>Owns map camera navigation and world-bound clamping.</summary>
public sealed class BacteriaCameraController
{
    private readonly Camera camera;
    private readonly SimulationMap map;
    private readonly float mapViewportWidth;
    private bool draggingMap;
    private Vector2 lastPanPosition;

    public BacteriaCameraController(Camera camera, SimulationMap map, float mapViewportWidth)
    {
        this.camera = camera;
        this.map = map;
        this.mapViewportWidth = mapViewportWidth;
    }

    public void UpdateNavigation(bool selectionScreenIsOpen)
    {
        if (camera == null || selectionScreenIsOpen) return;

        float mapPixelWidth = Screen.width * mapViewportWidth;
        bool overMap = Input.mousePosition.x <= mapPixelWidth;
        if (overMap && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f)
        {
            camera.orthographicSize = Mathf.Clamp(camera.orthographicSize - Input.mouseScrollDelta.y * 0.7f, 5f, 15f);
            ClampToWorld();
        }

        if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(2)) && overMap)
        {
            draggingMap = true;
            lastPanPosition = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(2)) draggingMap = false;
        if (draggingMap && (Input.GetMouseButton(0) || Input.GetMouseButton(2)))
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastPanPosition;
            float worldPerPixel = (2f * camera.orthographicSize) / Mathf.Max(1f, camera.pixelHeight);
            camera.transform.position += new Vector3(-delta.x * worldPerPixel, -delta.y * worldPerPixel, 0f);
            lastPanPosition = Input.mousePosition;
            ClampToWorld();
        }

        Vector2 keyboard = Vector2.zero;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) keyboard.x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) keyboard.x += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) keyboard.y -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) keyboard.y += 1f;
        if (keyboard.sqrMagnitude > 0f)
        {
            float panSpeed = camera.orthographicSize * 0.9f * Time.unscaledDeltaTime;
            camera.transform.position += (Vector3)(keyboard.normalized * panSpeed);
            ClampToWorld();
        }
    }

    public void ClampToWorld()
    {
        if (camera == null) return;

        Rect worldBounds = map != null ? map.Bounds : default(Rect);
        float halfHeight = camera.orthographicSize;
        float halfWidth = halfHeight * camera.aspect;
        float minX = worldBounds.xMin + halfWidth;
        float maxX = worldBounds.xMax - halfWidth;
        float minY = worldBounds.yMin + halfHeight;
        float maxY = worldBounds.yMax - halfHeight;
        Vector3 position = camera.transform.position;
        position.x = minX > maxX ? worldBounds.center.x : Mathf.Clamp(position.x, minX, maxX);
        position.y = minY > maxY ? worldBounds.center.y : Mathf.Clamp(position.y, minY, maxY);
        camera.transform.position = position;
    }

    public void ResetToCenter()
    {
        if (camera == null) return;
        Rect worldBounds = map != null ? map.Bounds : default(Rect);
        camera.transform.position = new Vector3(worldBounds.center.x, worldBounds.center.y, -10f);
        camera.orthographicSize = 12f;
        ClampToWorld();
    }
}
