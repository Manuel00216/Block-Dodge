using UnityEngine;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed class MissionMapPadlock : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = GetPixelAdjustedRect();
            float size = Mathf.Min(area.width, area.height);
            Vector2 origin = area.center - Vector2.one * (size * 0.5f);
            Color32 ink = color;
            Rectangle(mesh, origin, size, new Vector2(0.13f, 0.08f), new Vector2(0.87f, 0.58f), ink);
            Rectangle(mesh, origin, size, new Vector2(0.23f, 0.55f), new Vector2(0.35f, 0.68f), ink);
            Rectangle(mesh, origin, size, new Vector2(0.65f, 0.55f), new Vector2(0.77f, 0.68f), ink);

            const int arcSegments = 12;
            var center = new Vector2(0.5f, 0.68f);
            for (int i = 0; i <= arcSegments; i++)
            {
                float angle = i * Mathf.PI / arcSegments;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                int vertex = mesh.currentVertCount;
                mesh.AddVert(origin + size * (center + direction * 0.27f), ink, Vector2.zero);
                mesh.AddVert(origin + size * (center + direction * 0.15f), ink, Vector2.zero);
                if (i == 0) continue;
                mesh.AddTriangle(vertex - 2, vertex, vertex - 1);
                mesh.AddTriangle(vertex - 1, vertex, vertex + 1);
            }

            Rectangle(mesh, origin, size, new Vector2(0.46f, 0.22f), new Vector2(0.54f, 0.43f),
                new Color32(32, 40, 52, 255));
        }

        private static void Rectangle(VertexHelper mesh, Vector2 origin, float size, Vector2 min, Vector2 max, Color32 tint)
        {
            int vertex = mesh.currentVertCount;
            mesh.AddVert(origin + min * size, tint, Vector2.zero);
            mesh.AddVert(origin + new Vector2(min.x, max.y) * size, tint, Vector2.zero);
            mesh.AddVert(origin + max * size, tint, Vector2.zero);
            mesh.AddVert(origin + new Vector2(max.x, min.y) * size, tint, Vector2.zero);
            mesh.AddTriangle(vertex, vertex + 1, vertex + 2);
            mesh.AddTriangle(vertex, vertex + 2, vertex + 3);
        }
    }
}
