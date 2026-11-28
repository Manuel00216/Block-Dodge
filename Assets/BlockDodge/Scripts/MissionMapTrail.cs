using UnityEngine;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed class MissionMapTrail : MaskableGraphic
    {
        private const int Segments = 96;
        private int world;
        private Color32 startColor;
        private Color32 endColor;
        private float availableThrough;
        private bool isCrossing;

        public void Configure(int region, Color32 trailColor, float unlockedEnd)
        {
            world = region;
            startColor = endColor = trailColor;
            availableThrough = unlockedEnd;
            isCrossing = false;
            SetVerticesDirty();
        }

        public void ConfigureCrossing(int lowerWorld, Color32 lowerColor, Color32 upperColor, bool open)
        {
            world = lowerWorld;
            startColor = lowerColor;
            endColor = upperColor;
            availableThrough = open ? 1f : -1f;
            isCrossing = true;
            SetVerticesDirty();
        }

        public static float TrailX(int region, float height)
        {
            float flattenEnds = Mathf.SmoothStep(0f, 1f, 6f * Mathf.Min(height, 1f - height));
            float curve = Mathf.Sin(height * Mathf.PI * 2.65f) * Mathf.Sin(height * Mathf.PI) * flattenEnds;
            return 0.5f + (region % 2 == 0 ? 0.24f : -0.24f) * curve;
        }

        private static float CrossingX(int region, float height)
        {
            float ease = Mathf.Sin(height * Mathf.PI);
            float curve = Mathf.Sin(height * Mathf.PI * 2f) * ease * ease;
            return 0.5f + (region % 2 == 0 ? -0.33f : 0.33f) * curve;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = GetPixelAdjustedRect();
            var shadow = new Color32(9, 20, 28, 212);
            AddRibbon(mesh, area, 20f, shadow, true);
            AddRibbon(mesh, area, 12f, shadow, false);
        }

        private void AddRibbon(VertexHelper mesh, Rect area, float radius, Color32 shadow, bool isOutline)
        {
            for (int i = 0; i <= Segments; i++)
            {
                float y = i / (float)Segments;
                float x = isCrossing ? CrossingX(world, y) : TrailX(world, y);
                Vector2 center = new Vector2(area.xMin + area.width * x, area.yMin + area.height * y);
                Color32 route = Color32.Lerp(startColor, endColor, y);
                Color32 tint = isOutline ? shadow : y <= availableThrough ? route : Color32.Lerp(route, shadow, 0.62f);
                int vertex = mesh.currentVertCount;
                mesh.AddVert(center - Vector2.right * radius, tint, Vector2.zero);
                mesh.AddVert(center + Vector2.right * radius, tint, Vector2.zero);
                if (i == 0) continue;
                mesh.AddTriangle(vertex - 2, vertex, vertex - 1);
                mesh.AddTriangle(vertex - 1, vertex, vertex + 1);
            }
        }
    }
}
