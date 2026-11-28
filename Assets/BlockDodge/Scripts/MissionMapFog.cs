using UnityEngine;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed class MissionMapFog : MaskableGraphic
    {
        private const int FogRows = 16;
        private const int CloudCount = 18;
        private readonly Vector3[] clouds = new Vector3[CloudCount];
        private float bottomDensity;
        private float topDensity;
        private float time;
        private float nextFrame;

        public void Configure(int region, bool fogAtBottom, bool fogAtTop)
        {
            bottomDensity = fogAtBottom ? 1f : 0f;
            topDensity = fogAtTop ? 1f : 0f;
            var seeds = new System.Random(3169 + region * 179);
            for (int i = 0; i < CloudCount; i++)
                clouds[i] = new Vector3((float)seeds.NextDouble(), (float)seeds.NextDouble(), (float)seeds.NextDouble());
            SetVerticesDirty();
        }

        private void Update()
        {
            if (canvasRenderer.cull || Time.unscaledTime < nextFrame) return;
            time = Time.unscaledTime;
            nextFrame = time + 1f / 20f;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = GetPixelAdjustedRect();
            for (int row = 0; row <= FogRows; row++)
            {
                float y = row / (float)FogRows;
                Color ink = new Color(0.045f, 0.065f, 0.11f, Density(y));
                float line = area.yMin + y * area.height;
                int vertex = mesh.currentVertCount;
                mesh.AddVert(new Vector2(area.xMin, line), ink, Vector2.zero);
                mesh.AddVert(new Vector2(area.xMax, line), ink, Vector2.zero);
                if (row == 0) continue;
                mesh.AddTriangle(vertex - 2, vertex, vertex - 1);
                mesh.AddTriangle(vertex - 1, vertex, vertex + 1);
            }

            for (int i = 0; i < clouds.Length; i++)
            {
                Vector3 seed = clouds[i];
                float phase = time * (0.14f + seed.z * 0.1f) + seed.x * 14f;
                float x = seed.x + Mathf.Sin(phase) * 0.13f;
                float y = Mathf.Clamp01(seed.y + Mathf.Cos(phase * 0.75f) * 0.035f);
                float radius = area.width * Mathf.Lerp(0.19f, 0.40f, seed.z);
                float edge = Mathf.Clamp01(Mathf.Min(y, 1f - y) * area.height / 140f);
                float opacity = Density(y) * Mathf.SmoothStep(0f, 1f, edge);
                if (opacity <= 0f) continue;
                var center = new Vector2(area.xMin + x * area.width, area.yMin + y * area.height);
                var haze = new Color(0.24f, 0.30f, 0.42f, opacity * (0.14f + seed.z * 0.18f));
                MissionMapWeather.AddGlow(mesh, center, new Vector2(radius, 32f + seed.z * 95f), haze);
                MissionMapWeather.AddGlow(mesh, center + new Vector2(radius * 0.38f, 16f),
                    new Vector2(radius * 0.76f, 32f + seed.z * 60f), haze * new Color(0.84f, 0.9f, 1f, 0.65f));
            }
        }

        private float Density(float y)
        {
            float climb = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.08f, 0.85f, y));
            return Mathf.Lerp(bottomDensity, topDensity, climb);
        }
    }
}
