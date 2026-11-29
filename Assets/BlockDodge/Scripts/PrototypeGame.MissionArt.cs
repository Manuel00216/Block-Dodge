using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private const string MissionResources = "BlockDodge/MissionGameplay/";
        private static readonly Rect[] MissionObjectRegions =
        {
            new Rect(46, 717, 290, 297), new Rect(400, 717, 292, 297),
            new Rect(756, 716, 297, 297), new Rect(1114, 716, 297, 298),
            new Rect(13, 478, 342, 111), new Rect(374, 477, 340, 117),
            new Rect(735, 480, 339, 108), new Rect(1094, 481, 343, 106),
            new Rect(45, 63, 301, 283), new Rect(428, 90, 230, 240),
            new Rect(737, 119, 320, 170), new Rect(1103, 55, 319, 312)
        };

        private Sprite[] missionArenas;
        private Sprite[] missionObjects;
        private Sprite missionMist;
        private Sprite missionLeaf;
        private Sprite missionChevron;
        private Sprite missionCraterPlume;
        private SpriteRenderer missionBackground;
        private SpriteRenderer missionDistantEruption;
        private SpriteRenderer missionPickup;
        private readonly SpriteRenderer[] missionFloor = new SpriteRenderer[5];
        private readonly SpriteRenderer[] missionMotes = new SpriteRenderer[24];
        private int missionArenaWorld = -1;
        private float missionArenaAspect;
        private Vector2 missionBackgroundSize;
        private float missionAtmosphereTime;
        private float missionPickupAge;
        private Vector3 missionPickupPosition;

        private Sprite MissionGemArt => missionObjects[9];
        private Sprite MissionCheckpointArt => missionObjects[10];
        private Sprite MissionEruptionArt => missionObjects[11];

        private void SetupMissionArt()
        {
            var background = Resources.Load<Texture2D>(MissionResources + "Arenas");
            var objects = Resources.Load<Texture2D>(MissionResources + "Sprites");
            missionArenas = new Sprite[WorldNames.Length];
            missionObjects = new Sprite[MissionObjectRegions.Length];
            if (objects != null)
            {
                for (int i = 0; i < missionObjects.Length; i++)
                {
                    Rect source = MissionObjectRegions[i];
                    var rect = new Rect(source.x * objects.width / 1448f, source.y * objects.height / 1086f,
                        source.width * objects.width / 1448f, source.height * objects.height / 1086f);
                    missionObjects[i] = Sprite.Create(objects, rect, Vector2.one * 0.5f, Mathf.Max(rect.width, rect.height),
                        0, SpriteMeshType.FullRect);
                }
            }
            if (MissionEruptionArt != null)
            {
                Rect vent = MissionEruptionArt.rect;
                var plume = new Rect(vent.x + vent.width * 0.15f, vent.y + vent.height * 0.28f,
                    vent.width * 0.70f, vent.height * 0.72f);
                missionCraterPlume = Sprite.Create(objects, plume, Vector2.one * 0.5f, plume.height, 0, SpriteMeshType.FullRect);
            }
            if (background != null)
            {
                float w = background.width * 0.5f;
                float h = background.height * 0.5f;
                for (int i = 0; i < missionArenas.Length; i++)
                {
                    var rect = new Rect(i % 2 * w + 1f, (i < 2 ? h : 0f) + 1f, w - 2f, h - 2f);
                    missionArenas[i] = Sprite.Create(background, rect, Vector2.one * 0.5f, w, 0, SpriteMeshType.FullRect);
                }
            }

            missionMist = CreateMissionMark("Ambient glow", 0);
            missionLeaf = CreateMissionMark("Leaf", 1);
            missionChevron = CreateMissionMark("Warning chevron", 2);
            missionBackground = MakeMissionRenderer("Mission Scenery", -8);
            missionDistantEruption = MakeMissionRenderer("Distant Volcanic Eruption", -7);
            missionPickup = MakeMissionRenderer("Mission Pickup Flash", 5);
            for (int i = 0; i < missionFloor.Length; i++) missionFloor[i] = MakeMissionRenderer("Mission Terrain " + i, 0);
            for (int i = 0; i < missionMotes.Length; i++) missionMotes[i] = MakeMissionRenderer("Mission Ambient " + i, -6);
        }

        private SpriteRenderer MakeMissionRenderer(string title, int order)
        {
            var go = new GameObject(title, typeof(SpriteRenderer));
            go.transform.SetParent(transform, false);
            var renderer = go.GetComponent<SpriteRenderer>();
            renderer.sortingOrder = order;
            renderer.enabled = false;
            return renderer;
        }

        private static Sprite CreateMissionMark(string title, int shape)
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = title, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) * 2f / size - 1f;
                float ny = (y + 0.5f) * 2f / size - 1f;
                if (shape == 0)
                {
                    float opacity = Mathf.Clamp01(1f - nx * nx - ny * ny);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, opacity * opacity);
                }
                else if (shape == 1)
                {
                    float outline = Mathf.Abs(nx) + Mathf.Abs(ny) * 1.6f;
                    if (outline < 0.92f)
                        pixels[y * size + x] = Mathf.Abs(ny) < 0.07f ? new Color32(213, 231, 114, 255) : new Color32(140, 201, 79, 255);
                }
                else
                {
                    float v = Mathf.Abs(ny - (Mathf.Abs(nx) * 1.12f - 0.53f));
                    if (Mathf.Abs(nx) < 0.89f && v < 0.25f)
                        pixels[y * size + x] = v < 0.14f && Mathf.Abs(nx) < 0.80f ? new Color32(255, 249, 234, 255) : new Color32(42, 25, 35, 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
        }

        private bool MissionStageVisible => !endlessMode && (state == State.Ready || state == State.Playing ||
            state == State.Paused || state == State.BonusChoice || state == State.Complete || state == State.GameOver);

        private static void FitMissionSprite(SpriteRenderer renderer, Vector2 size)
        {
            Vector3 bounds = renderer.sprite.bounds.size;
            renderer.transform.localScale = new Vector3(size.x / bounds.x, size.y / bounds.y, 1f);
        }

        private void UpdateMissionArt()
        {
            int world = MissionStageVisible ? levelIndex / LevelsPerWorld : -1;
            bool changed = world != missionArenaWorld;
            if (changed)
            {
                missionArenaWorld = world;
                missionAtmosphereTime = 0f;
                missionPickup.enabled = false;
                missionBackground.sprite = world >= 0 ? missionArenas[world] : null;
                missionBackground.enabled = missionBackground.sprite != null;
                missionBackground.color = new Color32(208, 221, 231, 255);
                Sprite tile = world >= 0 ? missionObjects[4 + world] : null;
                groundRenderer.enabled = tile == null;
                for (int i = 0; i < missionFloor.Length; i++)
                {
                    var renderer = missionFloor[i];
                    renderer.sprite = tile;
                    renderer.enabled = tile != null;
                    renderer.transform.position = new Vector2(-2.4f + i * 1.2f, -4.225f);
                    if (tile != null) FitMissionSprite(renderer, new Vector2(1.225f, 0.48f));
                }
                missionDistantEruption.sprite = missionCraterPlume;
                missionDistantEruption.enabled = false;
                for (int i = 0; i < missionMotes.Length; i++)
                {
                    missionMotes[i].enabled = world >= 0;
                    missionMotes[i].sprite = world == 0 && i > 6 && i % 3 == 0 ? missionLeaf : missionMist;
                }
            }
            if (world < 0) return;
            float aspect = gameCamera.aspect;
            if (changed || !Mathf.Approximately(missionArenaAspect, aspect))
            {
                missionArenaAspect = aspect;
                float height = gameCamera.orthographicSize * 2f;
                Vector3 original = missionBackground.sprite != null ? missionBackground.sprite.bounds.size : Vector3.one;
                float scale = Mathf.Max(height * aspect / original.x, height / original.y);
                missionBackgroundSize = original * scale;
                if (missionBackground.enabled) FitMissionSprite(missionBackground, missionBackgroundSize);
            }
            if (!changed && state != State.Playing && state != State.Ready && state != State.Complete) return;
            missionAtmosphereTime += Time.unscaledDeltaTime;
            AnimateMissionAtmosphere(world);
            if (missionPickup.enabled && state == State.Playing)
            {
                missionPickupAge += Time.deltaTime;
                float phase = missionPickupAge / 0.38f;
                missionPickup.enabled = phase < 1f;
                missionPickup.transform.position = missionPickupPosition + Vector3.up * phase * 0.45f;
                missionPickup.transform.localScale = Vector3.one * Mathf.Lerp(0.40f, 0.68f, phase);
                missionPickup.color = new Color(1f, 1f, 1f, 0.94f * (1f - Mathf.Clamp01(phase)));
            }
        }

        private Vector2 MissionSceneryPoint(float x, float y) => new Vector2((x - 0.5f) * missionBackgroundSize.x,
            (y - 0.5f) * missionBackgroundSize.y);

        private void AnimateMissionAtmosphere(int world)
        {
            float time = missionAtmosphereTime;
            float edge = Mathf.Clamp(0.5f - gameCamera.aspect * gameCamera.orthographicSize / missionBackgroundSize.x, 0f, 0.35f);
            float visibleSpan = 1f - 2f * edge;
            float eruptionCycle = Mathf.Repeat(time + 2.4f, 8.5f);
            float eruption = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2.1f, 2.65f, eruptionCycle)) *
                (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3.3f, 5.5f, eruptionCycle)));
            Vector2 crater = MissionSceneryPoint(0.718f, 0.782f);
            missionDistantEruption.enabled = world == 3 && missionDistantEruption.sprite != null && eruption > 0.01f;
            if (missionDistantEruption.enabled)
            {
                float height = Mathf.Lerp(0.24f, 1.05f, eruption);
                missionDistantEruption.transform.position = crater + Vector2.up * (height * 0.46f);
                FitMissionSprite(missionDistantEruption, new Vector2(0.49f, height));
                missionDistantEruption.color = new Color(1f, 0.75f, 0.63f, 0.70f * eruption);
            }

            for (int i = 0; i < missionMotes.Length; i++)
            {
                var mote = missionMotes[i];
                float seed = Mathf.Repeat(i * 0.618034f + 0.21f, 1f);
                float lane = edge + visibleSpan * Mathf.Lerp(0.045f, 0.18f, seed);
                float x = i % 2 == 0 ? lane : 1f - lane;
                float y;
                float angle = 0f;
                Color color;
                Vector2 size;
                if (world == 0)
                {
                    if (i < 7)
                    {
                        x = 0.81f + seed * 0.056f;
                        y = Mathf.Lerp(0.53f, 0.70f, Mathf.Repeat(seed - time * 0.8f, 1f));
                        color = new Color(0.56f, 0.91f, 1f, 0.32f);
                        size = new Vector2(0.045f, 0.44f);
                    }
                    else
                    {
                        x += Mathf.Sin(time * 1.05f + i) * 0.04f;
                        y = Mathf.Repeat(seed - time * 0.035f, 1f);
                        angle = Mathf.Sin(time + i) * 65f;
                        color = new Color(0.88f, 1f, 0.55f, 0.36f);
                        size = new Vector2(0.11f, 0.065f);
                    }
                }
                else if (world == 1)
                {
                    x += Mathf.Sin(time * 0.8f + i) * 0.032f;
                    y = Mathf.Repeat(seed - time * (0.045f + seed * 0.04f), 1f);
                    color = new Color(0.82f, 0.95f, 1f, 0.56f);
                    size = Vector2.one * Mathf.Lerp(0.035f, 0.095f, seed);
                    if (i < 4)
                    {
                        x = Mathf.Lerp(0.30f, 0.70f, seed);
                        y = 0.79f + Mathf.Sin(time * 0.48f + i) * 0.016f;
                        color = new Color(0.31f, 0.97f, 0.77f, 0.13f);
                        size = new Vector2(1.4f, 0.24f);
                    }
                }
                else if (world == 2)
                {
                    float drift = Mathf.Repeat(seed + time * 0.24f, 1f);
                    x += (drift - 0.5f) * 0.15f;
                    y = 0.10f + seed * 0.58f;
                    color = new Color(1f, 0.78f, 0.50f, 0.28f * Mathf.Sin(drift * Mathf.PI));
                    size = new Vector2(Mathf.Lerp(0.17f, 0.75f, seed), 0.055f);
                }
                else
                {
                    y = Mathf.Repeat(seed + time * (0.045f + seed * 0.026f), 1f);
                    x += Mathf.Sin(time + i) * 0.029f;
                    color = new Color(1f, 0.42f, 0.19f, 0.52f);
                    size = Vector2.one * Mathf.Lerp(0.05f, 0.10f, seed);
                    if (i < 7)
                    {
                        float lift = Mathf.Repeat(seed + time * 0.22f, 1f);
                        x = 0.718f + (seed - 0.36f) * lift * 0.30f;
                        y = 0.785f + lift * 0.22f;
                        color = new Color(0.52f, 0.37f, 0.59f, (1f - lift) * (0.16f + 0.53f * eruption));
                        size = Vector2.one * (0.19f + lift * 0.60f);
                    }
                }
                mote.transform.position = MissionSceneryPoint(x, y);
                mote.transform.localScale = new Vector3(size.x, size.y, 1f);
                mote.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                mote.color = color;
            }
        }

        private void ShowMissionPickup(Sprite sprite, Vector3 position)
        {
            if (endlessMode || sprite == null) return;
            missionPickup.sprite = sprite;
            missionPickup.color = Color.white;
            missionPickupPosition = missionPickup.transform.position = position;
            missionPickup.transform.localScale = Vector3.one * 0.40f;
            missionPickupAge = 0f;
            missionPickup.enabled = true;
        }

        private void ApplyMissionSprite(GameObject target, Sprite sprite)
        {
            if (endlessMode || sprite == null) return;
            var renderer = target.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.white;
        }

        private void ReleaseMissionArt()
        {
            if (missionArenas != null)
                foreach (Sprite sprite in missionArenas) if (sprite != null) Destroy(sprite);
            if (missionObjects != null)
                foreach (Sprite sprite in missionObjects) if (sprite != null) Destroy(sprite);
            if (missionCraterPlume != null) Destroy(missionCraterPlume);
            foreach (Sprite sprite in new[] { missionMist, missionLeaf, missionChevron })
            {
                if (sprite == null) continue;
                Destroy(sprite.texture);
                Destroy(sprite);
            }
        }
    }
}
