#if UNITY_EDITOR
using _Scripts.Agent.Enemies.HuntingCap;
using _Scripts.Agent.Enemies.WhiteCap;
using UnityEditor;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    internal static class EnemyRangeGizmos
    {
        private static readonly Color DetectionColor = new(0.24f, 0.78f, 1f);
        private static readonly Color ChaseReleaseColor = new(0.76f, 0.55f, 1f);
        private static readonly Color AttackColor = new(1f, 0.66f, 0.19f);
        private static readonly Color RetreatColor = new(0.39f, 1f, 0.52f);

        [DrawGizmo(GizmoType.Selected | GizmoType.InSelectionHierarchy)]
        private static void DrawWhiteCap(WhiteCapFsm enemy, GizmoType selection) => enemy.DrawRanges();

        [DrawGizmo(GizmoType.Selected | GizmoType.InSelectionHierarchy)]
        private static void DrawHuntingCap(HuntingCapFsm enemy, GizmoType selection) => enemy.DrawRanges();

        internal static void DrawTargetRanges(Vector3 center, float detection, float release)
        {
            DrawRadius(center, detection, DetectionColor, "Detect", Vector3.up);
            DrawRadius(center, release, ChaseReleaseColor, "Chase release", Vector3.right);
        }

        internal static void DrawRetreat(Vector3 center, float distance)
        {
            DrawRadius(center, distance, RetreatColor, "Retreat", Vector3.down);
        }

        internal static void DrawAttackBox(Vector3 center, float halfWidth, float halfHeight)
        {
            Vector3 offset = new Vector3(halfWidth, halfHeight);
            using (new Handles.DrawingScope(AttackColor))
            {
                Handles.DrawWireCube(center, offset * 2f);
                DrawLabel(center + offset, "Attack", halfWidth);
            }
        }

        internal static void DrawThrowRange(Vector3 origin, float facing, float distance, float radius)
        {
            Vector3 end = origin + Vector3.right * (facing * distance);
            Vector3 halfHeight = Vector3.up * radius;
            using (new Handles.DrawingScope(AttackColor))
            {
                Handles.DrawAAPolyLine(2f, origin - halfHeight, end - halfHeight, end + halfHeight,
                    origin + halfHeight, origin - halfHeight);
                DrawLabel(end + halfHeight, "Attack", distance);
            }
        }

        private static void DrawRadius(Vector3 center, float radius, Color color, string label, Vector3 labelDirection)
        {
            if (radius <= 0f) return;

            using (new Handles.DrawingScope(color))
            {
                Handles.DrawWireDisc(center, Vector3.forward, radius, 2f);
                DrawLabel(center + labelDirection * radius, label, radius);
            }
        }

        private static void DrawLabel(Vector3 position, string label, float distance)
        {
            var style = new GUIStyle(EditorStyles.whiteMiniLabel);
            style.normal.textColor = Handles.color;
            Handles.Label(position, $"{label} {distance:0.##}", style);
        }
    }
}
#endif
