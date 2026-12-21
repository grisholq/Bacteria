using System.Collections.Generic;
using UnityEngine;

/// <summary>Editor-only debug overlays for simulation bounds and detection radii.</summary>
public static class BacteriaDebugGizmos
{
    public static void Draw(bool showWorldBounds, bool showFoodSpawnBounds, bool showDetectionRanges,
        Rect bounds, float boundaryMargin, IList<Bacterium> bacteria, Bacterium inspected)
    {
        if (showWorldBounds)
        {
            // Effective movement boundary: physics wall inner faces stop body centers here.
            Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 0.45f);
            Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0f),
                new Vector3(bounds.width - boundaryMargin * 2f, bounds.height - boundaryMargin * 2f, 1f));

            // Hard world edge; food and cells are contained by colliders.
            Gizmos.color = new Color(0.2f, 0.7f, 0.9f, 0.2f);
            Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0f),
                new Vector3(bounds.width, bounds.height, 1f));
        }

        if (showFoodSpawnBounds)
        {
            // Food spawns inside the reachable inset; collision walls keep it there.
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.35f);
            Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0f),
                new Vector3(bounds.width - boundaryMargin * 2f, bounds.height - boundaryMargin * 2f, 1f));
        }

        if (!showDetectionRanges && inspected == null) return;

        Gizmos.color = new Color(0.8f, 0.5f, 0.2f, 0.4f);
        if (showDetectionRanges && bacteria != null)
            foreach (Bacterium cell in bacteria)
                DrawDetectionRadius(cell);
        if (inspected != null)
            DrawDetectionRadius(inspected);
    }

    private static void DrawDetectionRadius(Bacterium cell)
    {
        if (cell == null || cell.detectionRadius <= 0f) return;
        Gizmos.DrawWireSphere(new Vector3(cell.pos.x, cell.pos.y, 0f), cell.detectionRadius);
    }
}
