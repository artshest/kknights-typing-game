using KK.Story.Interaction;
using KK.Story.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace KK.Story.Editor
{
    internal static class LocationGizmos
    {
        private static readonly Vector3 Frame = new(20, 11.25f, 0);
        private const GizmoType Visible = GizmoType.Selected | GizmoType.NonSelected;

        [DrawGizmo(Visible)]
        private static void DrawLocation(Location map, GizmoType _)
        {
            if (Application.isPlaying || Camera.current?.cameraType != CameraType.SceneView) return;
            var old = Gizmos.color;
            var bounds = map.Bounds as BoxCollider2D;
            if (bounds)
            {
                Gizmos.color = new Color(.8f, .35f, 1);
                Gizmos.DrawWireCube(bounds.bounds.center, bounds.bounds.size);
            }

            var points = new SerializedObject(map).FindProperty("_spawns");
            for (int i = 0; i < points.arraySize; i++)
            {
                var point = points.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                if (!point) continue;
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(point.position, .25f);
                Handles.Label(point.position + Vector3.up * .3f, point.name);
            }

            var selected = Selection.activeTransform;
            if (selected && selected.IsChildOf(map.transform))
            {
                var center = selected.position;
                if (bounds)
                {
                    var limit = Vector3.Max(Vector3.zero, bounds.bounds.extents - Frame / 2);
                    var origin = bounds.bounds.center;
                    center = origin + Vector3.Min(limit, Vector3.Max(-limit, center - origin));
                }
                Gizmos.color = Color.white;
                Gizmos.DrawWireCube(center, Frame);
            }

            var collision = map.transform.Find("Grid/Collision");
            if (collision && collision.TryGetComponent<Tilemap>(out var tiles))
            {
                Gizmos.color = new Color(1, .1f, .1f, .5f);
                foreach (var cell in tiles.cellBounds.allPositionsWithin)
                    if (tiles.HasTile(cell)) Gizmos.DrawCube(tiles.GetCellCenterWorld(cell), tiles.cellSize);
            }
            Gizmos.color = old;
        }

        [DrawGizmo(Visible)]
        private static void DrawExit(LocationExit exit, GizmoType _)
        {
            if (Application.isPlaying || Camera.current?.cameraType != CameraType.SceneView) return;
            using (new Handles.DrawingScope(Color.cyan))
            {
                Handles.DrawWireDisc(exit.transform.position, Vector3.forward, 1.25f);
                Handles.Label(exit.PromptPosition, $"{exit.Destination} / {exit.Spawn}");
            }
        }

        [DrawGizmo(Visible)]
        private static void DrawInteraction(InteractableObject target, GizmoType _)
        {
            if (Application.isPlaying || Camera.current?.cameraType != CameraType.SceneView) return;
            using (new Handles.DrawingScope(Color.yellow))
                Handles.DrawWireDisc(target.transform.position, Vector3.forward, 1.25f);
        }
    }
}
