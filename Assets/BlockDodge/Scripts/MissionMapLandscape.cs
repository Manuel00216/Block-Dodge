using UnityEngine;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed class MissionMapLandscape : MaskableGraphic
    {
        private const int Columns = 12;
        private const int Rows = 24;
        private static readonly Color32 SceneryTint = new Color32(192, 204, 210, 255);
        private int animatedWorld = -1;
        private Texture2D atlas;
        private Rect region;
        private float lowerBlend;
        private float upperBlend;
        private float nextFrame;
        private float time;

        public override Texture mainTexture => atlas != null ? atlas : base.mainTexture;

        private static Rect WorldRegion(int world, Texture2D texture)
        {
            if (texture == null) return Rect.zero;
            float u = 0.5f / texture.width;
            float v = 0.5f / texture.height;
            return new Rect(world % 2 * 0.5f + u, world < 2 ? 0.5f + v : v, 0.5f - 2f * u, 0.5f - 2f * v);
        }

        public void Configure(int world, Texture2D texture, Color32 fallback)
        {
            animatedWorld = world == 0 || world == 2 ? world : -1;
            ConfigureSlice(texture, WorldRegion(world, texture), fallback);
        }

        public void ConfigureSlice(Texture2D texture, Rect uv, Color32 fallback, float fadeIn = 0f, float fadeOut = 0f)
        {
            atlas = texture;
            region = uv;
            color = atlas == null ? fallback : SceneryTint;
            lowerBlend = fadeIn;
            upperBlend = fadeOut;
            SetMaterialDirty();
            SetVerticesDirty();
        }

        private void Update()
        {
            if (atlas == null || animatedWorld < 0 || canvasRenderer.cull) return;
            if (Time.unscaledTime < nextFrame) return;
            time = Time.unscaledTime;
            nextFrame = time + 1f / 24f;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = GetPixelAdjustedRect();
            bool warp = atlas != null && animatedWorld >= 0;
            bool blend = lowerBlend > 0f || upperBlend > 0f;
            int columns = warp || blend ? Columns : 1;
            int rows = warp || blend ? Rows : 1;
            for (int row = 0; row <= rows; row++)
            {
                for (int column = 0; column <= columns; column++)
                {
                    float x = column / (float)columns;
                    float y = row / (float)rows;
                    float sway = warp && column > 0 && column < columns && row > 0 && row < rows ? Warp(x, y) : 0f;
                    var point = new Vector2(area.xMin + (x + sway) * area.width, area.yMin + y * area.height);
                    var uv = new Vector2(region.x + x * region.width, region.y + y * region.height);
                    int vertex = mesh.currentVertCount;
                    Color tint = color;
                    if (blend)
                    {
                        // Vary the blend length across the route so the artwork meets along a natural contour.
                        float contour = 0.17f * Mathf.Sin(x * 8f + 0.8f) + 0.10f * Mathf.Sin(x * 17f);
                        if (lowerBlend > 0f) tint.a *= BlendOpacity(y / lowerBlend, contour);
                        if (upperBlend > 0f) tint.a *= BlendOpacity((1f - y) / upperBlend, contour);
                    }
                    mesh.AddVert(point, tint, uv);
                    if (row == 0 || column == 0) continue;
                    int above = vertex - columns - 1;
                    mesh.AddTriangle(above - 1, vertex - 1, above);
                    mesh.AddTriangle(above, vertex - 1, vertex);
                }
            }
        }

        private static float BlendOpacity(float fraction, float contour)
        {
            float t = Mathf.Clamp01(fraction);
            return Mathf.SmoothStep(0f, 1f, t + contour * Mathf.Sin(t * Mathf.PI));
        }

        private float Warp(float x, float y)
        {
            if (animatedWorld == 0)
            {
                // Sway the trees and canopy at the edges while keeping the trail area still.
                float trees = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.19f, 0.46f, Mathf.Abs(x - 0.5f)));
                return trees * 0.027f * Mathf.Sin(time * 1.6f + y * 7.4f + x * 3.1f);
            }

            // Light ripples across the hot desert floor.
            float heat = Mathf.Sin(x * Mathf.PI) * Mathf.Sin(y * Mathf.PI);
            return heat * 0.009f * Mathf.Sin(time * 2.6f + y * 85f);
        }
    }
}
