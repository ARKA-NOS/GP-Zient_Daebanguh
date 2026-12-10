#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    internal sealed class EnemyDamageGizmos
    {
        private const int ArcSegments = 8;
        private const float ImpactDuration = 0.45f;
        private static readonly Color CheckColor = new(1f, 0.72f, 0.12f);
        private static readonly Color HitColor = new(0.35f, 1f, 0.38f);
        private static readonly Color BlockedColor = new(1f, 0.32f, 0.27f);

        private readonly List<CircleCastCheck> _circleCasts = new();
        private Matrix4x4 _boxMatrix;
        private Vector2 _boxCenter;
        private Vector2 _boxSize;
        private Color _boxColor;
        private float _boxExpiresAt;

        private struct CircleCastCheck
        {
            public Object Source;
            public Vector3 Origin;
            public Vector3 Direction;
            public float Distance;
            public float Radius;
            public Color Color;
            public float ExpiresAt;
        }

        internal void RecordBox(BoxCollider2D collider, bool hit)
        {
            _boxMatrix = collider.transform.localToWorldMatrix;
            _boxCenter = collider.offset;
            _boxSize = collider.size;
            _boxColor = hit ? HitColor : CheckColor;
            _boxExpiresAt = Time.time + ImpactDuration;
        }

        internal void RecordCircleCast(Object source, Vector3 origin, Vector3 direction, float distance, float radius,
            bool hit, bool blocked)
        {
            Color color = CheckColor;
            if (hit)
                color = HitColor;
            else if (blocked)
                color = BlockedColor;

            float time = Time.time;
            var check = new CircleCastCheck
            {
                Source = source,
                Origin = origin,
                Direction = direction,
                Distance = distance,
                Radius = radius,
                Color = color,
                ExpiresAt = time + (hit || blocked ? ImpactDuration : Time.fixedDeltaTime * 2f)
            };

            for (int i = _circleCasts.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_circleCasts[i].Source, source))
                {
                    _circleCasts[i] = check;
                    return;
                }

                if (_circleCasts[i].ExpiresAt <= time)
                    _circleCasts.RemoveAt(i);
            }

            _circleCasts.Add(check);
        }

        internal void Draw()
        {
            Color previousColor = Gizmos.color;
            Matrix4x4 previousMatrix = Gizmos.matrix;
            float time = Time.time;
            if (_boxExpiresAt > time)
            {
                Gizmos.color = _boxColor;
                Gizmos.matrix = _boxMatrix;
                Gizmos.DrawWireCube(_boxCenter, _boxSize);
            }

            Gizmos.matrix = Matrix4x4.identity;
            foreach (CircleCastCheck cast in _circleCasts)
                if (cast.ExpiresAt > time)
                    DrawCircleCast(cast);

            Gizmos.color = previousColor;
            Gizmos.matrix = previousMatrix;
        }

        private static void DrawCircleCast(CircleCastCheck cast)
        {
            Gizmos.color = cast.Color;
            Vector3 origin = cast.Origin;
            Vector3 end = origin + cast.Direction * cast.Distance;
            Vector3 radial = cast.Direction * cast.Radius;
            Vector3 up = Vector3.up * cast.Radius;
            Gizmos.DrawLine(origin + up, end + up);
            Gizmos.DrawLine(origin - up, end - up);

            Vector3 previousStart = origin + up;
            Vector3 previousEnd = end + up;
            for (int i = 1; i <= ArcSegments; i++)
            {
                float angle = i * (Mathf.PI / ArcSegments);
                Vector3 height = up * Mathf.Cos(angle);
                Vector3 side = radial * Mathf.Sin(angle);
                Vector3 startPoint = origin + height - side;
                Vector3 endPoint = end + height + side;

                Gizmos.DrawLine(previousStart, startPoint);
                Gizmos.DrawLine(previousEnd, endPoint);
                previousStart = startPoint;
                previousEnd = endPoint;
            }
        }
    }
}
#endif
