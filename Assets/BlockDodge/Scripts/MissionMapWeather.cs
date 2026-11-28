using UnityEngine;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed class MissionMapWeather : MaskableGraphic
    {
        private const int ParticleCount = 27;
        private const int GlowSides = 8;
        private readonly Vector3[] seeds = new Vector3[ParticleCount];
        private int world;
        private float nextFrame;
        private float time;

        public void Configure(int section)
        {
            world = section;
            var random = new System.Random(487 + section * 99);
            for (int i = 0; i < seeds.Length; i++)
                seeds[i] = new Vector3((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
            SetVerticesDirty();
        }

        private void Update()
        {
            if (canvasRenderer.cull || Time.unscaledTime < nextFrame) return;
            time = Time.unscaledTime;
            nextFrame = time + 1f / 24f;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            for (int i = 0; i < seeds.Length; i++)
            {
                Vector3 seed = seeds[i];
                switch (world)
                {
                    case 0: JungleMote(mesh, rect, seed, i); break;
                    case 1: IceMote(mesh, rect, seed, i); break;
                    case 2: DesertMote(mesh, rect, seed, i); break;
                    case 3: VolcanoMote(mesh, rect, seed, i); break;
                }
            }
        }

        private void JungleMote(VertexHelper mesh, Rect rect, Vector3 s, int index)
        {
            float phase = time * (0.65f + s.z) + s.y * 12f;
            if (index % 3 == 0)
            {
                float y = Mathf.Repeat(s.y - time * (0.017f + s.z * 0.018f), 1f);
                float x = s.x + Mathf.Sin(phase) * 0.045f;
                Vector2 center = Point(rect, x, y);
                float size = 8f + s.z * 7f;
                Vector2 axis = new Vector2(Mathf.Cos(phase), Mathf.Sin(phase));
                AddDiamond(mesh, center, axis * size, size * 0.34f,
                    new Color(0.63f, 0.84f, 0.28f, 0.58f * EdgeFade(y)));
                return;
            }

            float pulse = 0.5f + 0.5f * Mathf.Sin(phase);
            var glow = Point(rect, s.x + Mathf.Sin(phase) * 0.035f, s.y + Mathf.Cos(phase * 0.8f) * 0.025f);
            float radius = 7f + pulse * 8f;
            AddGlow(mesh, glow, Vector2.one * radius, new Color(0.96f, 1f, 0.49f, 0.23f + pulse * 0.29f));
            AddGlow(mesh, glow, Vector2.one * 3.1f, new Color(1f, 1f, 0.72f, 0.62f + pulse * 0.31f));
        }

        private void IceMote(VertexHelper mesh, Rect rect, Vector3 s, int index)
        {
            float y = Mathf.Repeat(s.y - time * (0.030f + s.z * 0.040f), 1f);
            float x = s.x + Mathf.Sin(time * 1.4f + s.y * 12f) * 0.033f;
            Vector2 center = Point(rect, x, y);
            float size = 3f + s.z * 6f;
            float fade = EdgeFade(y);
            AddGlow(mesh, center, Vector2.one * (size + 2f), new Color(0.87f, 0.98f, 1f, 0.78f * fade));
            if (index % 4 == 0)
            {
                var frost = new Color(0.79f, 0.94f, 1f, 0.66f * fade);
                AddDiamond(mesh, center, Vector2.up * (size + 5f), 1.7f, frost);
                AddDiamond(mesh, center, Vector2.right * (size + 4f), 1.7f, frost);
            }
        }

        private void DesertMote(VertexHelper mesh, Rect rect, Vector3 s, int index)
        {
            float x = Mathf.Repeat(s.x + time * (0.09f + s.z * 0.08f), 1f);
            float y = s.y + Mathf.Sin(time + s.z * 14f) * 0.023f;
            float fade = EdgeFade(x);
            Vector2 center = Point(rect, x, y);
            if (index % 6 == 0)
                AddGlow(mesh, center, new Vector2(82f + s.z * 58f, 20f), new Color(1f, 0.77f, 0.46f, 0.19f * fade));
            else
                AddDiamond(mesh, center, new Vector2(7f + s.z * 22f, 1.4f), 1.8f, new Color(1f, 0.81f, 0.52f, 0.50f * fade));
        }

        private void VolcanoMote(VertexHelper mesh, Rect rect, Vector3 s, int index)
        {
            if (index < 7)
            {
                // Hot surface currents run down the lava falls on both sides of the trail.
                float flow = Mathf.Repeat(time * 0.75f + s.x, 1f);
                float x = index < 4 ? 0.85f + s.z * 0.095f : 0.075f + s.z * 0.075f;
                float y = (index % 2 == 0 ? 0.075f : 0.68f) + (1f - flow) * 0.14f;
                AddGlow(mesh, Point(rect, x, y), new Vector2(14f, 32f), new Color(1f, 0.35f, 0.06f, 0.66f * EdgeFade(flow)));
                return;
            }

            float yUp = Mathf.Repeat(s.y + time * (0.032f + s.z * 0.025f), 1f);
            float wind = Mathf.Sin(time * 0.9f + s.x * 11f);
            Vector2 center = Point(rect, s.x + wind * 0.035f, yUp);
            float fade = EdgeFade(yUp);
            if (index % 4 == 0)
                AddGlow(mesh, center, new Vector2(41f + s.z * 45f, 36f + s.z * 32f), new Color(0.49f, 0.34f, 0.52f, 0.28f * fade));
            else
            {
                float radius = 3f + s.z * 5f;
                AddGlow(mesh, center, Vector2.one * (radius + 4f), new Color(1f, 0.31f, 0.07f, 0.47f * fade));
                AddDiamond(mesh, center, Vector2.up * radius, radius * 0.44f, new Color(1f, 0.73f, 0.22f, 0.95f * fade));
            }
        }

        private static float EdgeFade(float value) => Mathf.Clamp01(Mathf.Min(value, 1f - value) * 9f);

        private static Vector2 Point(Rect area, float x, float y) => new Vector2(area.xMin + area.width * x, area.yMin + area.height * y);

        internal static void AddGlow(VertexHelper mesh, Vector2 center, Vector2 radius, Color tint)
        {
            int first = mesh.currentVertCount;
            mesh.AddVert(center, tint, new Vector2(0.5f, 0.5f));
            tint.a = 0f;
            for (int i = 0; i < GlowSides; i++)
            {
                float angle = i * (Mathf.PI * 2f / GlowSides);
                var edge = new Vector2(Mathf.Cos(angle) * radius.x, Mathf.Sin(angle) * radius.y);
                mesh.AddVert(center + edge, tint, Vector2.zero);
                mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % GlowSides);
            }
        }

        private static void AddDiamond(VertexHelper mesh, Vector2 center, Vector2 axis, float radius, Color32 tint)
        {
            Vector2 normal = new Vector2(-axis.y, axis.x).normalized * radius;
            int first = mesh.currentVertCount;
            mesh.AddVert(center - axis, tint, Vector2.zero);
            mesh.AddVert(center + normal, tint, Vector2.zero);
            mesh.AddVert(center + axis, tint, Vector2.zero);
            mesh.AddVert(center - normal, tint, Vector2.zero);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }
    }
}
