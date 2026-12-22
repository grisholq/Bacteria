using System.Collections.Generic;
using UnityEngine;

/// <summary>Single owner of map geometry: bounds, spawn area, background visuals and physics walls.</summary>
public sealed class SimulationMap
{
    public const float DefaultSize = 12.5f;
    public const float SpawnFraction = 0.4f;
    public const int BoundsLayer = 10;
    public const float BoundsWallThickness = 2f;

    public Rect Bounds { get; private set; }
    public Rect SpawnArea { get; private set; }

    /// <summary>Area bacteria actually stay in: same inset the physics walls use. Visual borders draw here.</summary>
    public Rect PlayableBounds => physicsConfigured ? InsetBounds(boundaryMargin) : Bounds;
    public float Size => Bounds.width;

    private SimulationWorldFactory visuals;
    private Transform parent;
    private float boundaryMargin;
    private float cellRadius;
    private bool physicsConfigured;
    private readonly List<GameObject> walls = new List<GameObject>();

    public SimulationMap()
    {
        SetSize(DefaultSize);
    }

    public SimulationMap(float size)
    {
        SetSize(size);
    }

    public void BindVisuals(SimulationWorldFactory factory, Transform parentTransform)
    {
        visuals = factory;
        parent = parentTransform;
        visuals?.SetWorldRect(Bounds, PlayableBounds);
    }

    public void ConfigurePhysics(float margin, float radius, Transform parentTransform)
    {
        boundaryMargin = margin;
        cellRadius = radius;
        parent = parentTransform;
        physicsConfigured = true;
        RebuildWalls();
        visuals?.SetWorldRect(Bounds, PlayableBounds); // border follows the playable inset once margin is known
    }

    /// <summary>Recomputes geometry and rebuilds visuals + walls. No-op when size unchanged.</summary>
    public void Apply(float size)
    {
        if (Mathf.Approximately(size, Size)) return;
        SetSize(size);
        visuals?.SetWorldRect(Bounds, PlayableBounds);
        RebuildWalls();
    }

    /// <summary>Bounds inset by margin, capped at quarter size so tiny maps never invert the rect.</summary>
    public Rect InsetBounds(float margin) => Inset(Bounds, margin);

    private static Rect Inset(Rect rect, float margin)
    {
        float m = Mathf.Min(margin, rect.width * 0.25f);
        return new Rect(rect.xMin + m, rect.yMin + m, rect.width - m * 2f, rect.height - m * 2f);
    }

    public Vector2 ClampInsideBounds(Vector2 pos, float margin)
    {
        Rect inset = InsetBounds(margin);
        return new Vector2(Mathf.Clamp(pos.x, inset.xMin, inset.xMax), Mathf.Clamp(pos.y, inset.yMin, inset.yMax));
    }

    public void ClearWalls()
    {
        for (int i = 0; i < walls.Count; i++)
            if (walls[i] != null) Object.Destroy(walls[i]);
        walls.Clear();
    }

    private void SetSize(float size)
    {
        Bounds = new Rect(-size * 0.5f, -size * 0.5f, size, size);
        float spawnSize = size * SpawnFraction;
        SpawnArea = new Rect(-spawnSize * 0.5f, -spawnSize * 0.5f, spawnSize, spawnSize);
    }

    private void RebuildWalls()
    {
        ClearWalls(); // stale walls would cap bacteria to a previous map size
        if (!physicsConfigured || parent == null) return;

        Rect effective = InsetBounds(boundaryMargin);
        float innerLeft = effective.xMin - cellRadius;
        float innerRight = effective.xMax + cellRadius;
        float innerBottom = effective.yMin - cellRadius;
        float innerTop = effective.yMax + cellRadius;
        float half = BoundsWallThickness * 0.5f;
        float horizontalSpan = effective.width + cellRadius * 2f + BoundsWallThickness * 2f;
        float verticalSpan = effective.height + cellRadius * 2f + BoundsWallThickness * 2f;

        CreateWall("WorldBounds_Left", new Vector2(innerLeft - half, effective.center.y),
            new Vector2(BoundsWallThickness, verticalSpan));
        CreateWall("WorldBounds_Right", new Vector2(innerRight + half, effective.center.y),
            new Vector2(BoundsWallThickness, verticalSpan));
        CreateWall("WorldBounds_Bottom", new Vector2(effective.center.x, innerBottom - half),
            new Vector2(horizontalSpan, BoundsWallThickness));
        CreateWall("WorldBounds_Top", new Vector2(effective.center.x, innerTop + half),
            new Vector2(horizontalSpan, BoundsWallThickness));
    }

    private void CreateWall(string name, Vector2 center, Vector2 size)
    {
        GameObject go = new GameObject(name);
        walls.Add(go);
        go.layer = BoundsLayer;
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(center.x, center.y, 0f);
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = size;
    }
}
