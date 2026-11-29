using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private const string EndlessGameplayResources = "BlockDodge/Endless/Gameplay/";
        private const float EmpPulseDuration = 0.38f;
        // Contact points on the top edge of the painted Skyrail track, in backdrop coordinates.
        private static readonly Vector2[] SkyrailTrack =
        {
            new Vector2(0.627f, 0.760f), new Vector2(0.640f, 0.768f), new Vector2(0.659f, 0.773f),
            new Vector2(0.696f, 0.780f), new Vector2(0.733f, 0.785f), new Vector2(0.770f, 0.791f),
            new Vector2(0.807f, 0.796f), new Vector2(0.844f, 0.800f), new Vector2(0.919f, 0.808f),
            new Vector2(0.998f, 0.817f), new Vector2(1.17f, 0.836f)
        };

        private readonly Sprite[] endlessArenas = new Sprite[EndlessSectorNames.Length];
        private readonly SpriteRenderer[] endlessHaze = new SpriteRenderer[6];
        private SpriteRenderer endlessBackground;
        private SpriteRenderer endlessPreviousBackground;
        private SpriteRenderer skyrailLeadCar;
        private SpriteRenderer skyrailRearCar;
        private SpriteRenderer endlessMoon;
        private SpriteRenderer endlessFloor;
        private SpriteRenderer endlessPulse;
        private Sprite endlessCrate;
        private int endlessArenaSector = -1;
        private float endlessArenaTime;
        private float endlessArenaFade;
        private float endlessArtAspect;
        private Vector2 empPulsePosition;
        private float empPulseRemaining;

        private bool EndlessStageVisible =>
            endlessMode && (state == State.Playing || state == State.Paused || state == State.GameOver);

        private void SetupEndlessArt()
        {
            var arenas = Resources.Load<Texture2D>(EndlessGameplayResources + "Arenas");
            var sprites = Resources.Load<Texture2D>(EndlessGameplayResources + "Sprites");
            if (arenas != null)
            {
                int halfWidth = arenas.width / 2;
                for (int i = 0; i < FluxFactorySector; i++)
                {
                    var rect = new Rect(i * halfWidth + 2, 2, halfWidth - 4, arenas.height - 4);
                    endlessArenas[i] = Sprite.Create(arenas, rect, Vector2.one * 0.5f, halfWidth, 0, SpriteMeshType.FullRect);
                }
            }
            endlessPreviousBackground = MakeMissionRenderer("Neon Void Previous Scenery", -9);
            endlessBackground = MakeMissionRenderer("Neon Void Scenery", -8);
            skyrailLeadCar = MakeMissionRenderer("Skyrail Lead Car", -5);
            skyrailRearCar = MakeMissionRenderer("Skyrail Rear Car", -6);
            endlessMoon = MakeMissionRenderer("Skyrail Moon", -7);
            endlessFloor = MakeMissionRenderer("Neon Void Track", 0);
            endlessPulse = MakeMissionRenderer("EMP Pulse", 5);
            endlessPulse.sprite = checkpointSprite;
            for (int i = 0; i < endlessHaze.Length; i++)
            {
                endlessHaze[i] = MakeMissionRenderer("Neon Void Haze " + i, -5);
                endlessHaze[i].sprite = missionMist;
            }

            SetupEndlessEnvironments();
            if (sprites == null) return;
            var wheelPivot = new Vector2(0.5f, 0.043f);
            skyrailLeadCar.sprite = EndlessSpriteRegion(sprites, 62, 218, 384, 366, wheelPivot);
            skyrailRearCar.sprite = EndlessSpriteRegion(sprites, 384, 218, 706, 366, wheelPivot);
            endlessMoon.sprite = EndlessSpriteRegion(sprites, 840, 34, 1328, 530);
            endlessCrate = EndlessSpriteRegion(sprites, 175, 613, 557, 1001);
            endlessFloor.sprite = EndlessSpriteRegion(sprites, 725, 746, 1416, 870);
        }

        private static Sprite EndlessSpriteRegion(Texture2D texture, int left, int top, int right, int bottom, Vector2? pivot = null)
        {
            var rect = new Rect(left, texture.height - bottom, right - left, bottom - top);
            return Sprite.Create(texture, rect, pivot ?? Vector2.one * 0.5f, Mathf.Max(rect.width, rect.height), 0, SpriteMeshType.FullRect);
        }

        private void UpdateEndlessArt()
        {
            int sector = EndlessStageVisible ? EndlessSectorIndex : -1;
            bool sectorChanged = endlessArenaSector != sector;
            if (sectorChanged) SetEndlessSectorArt(sector);
            if (sector < 0) return;

            Vector2 viewport = new Vector2(gameCamera.aspect, 1f) * gameCamera.orthographicSize * 2f;
            if (sectorChanged || !Mathf.Approximately(endlessArtAspect, gameCamera.aspect))
            {
                endlessArtAspect = gameCamera.aspect;
                if (endlessBackground.enabled) FitMissionSprite(endlessBackground, viewport);
                if (endlessPreviousBackground.enabled) FitMissionSprite(endlessPreviousBackground, viewport);
            }

            if (state == State.Playing) endlessArenaTime += Time.unscaledDeltaTime;
            UpdateEndlessScenery(viewport, sector);
            UpdateEmpPulseArt();
        }

        private void SetEndlessSectorArt(int sector)
        {
            int previousSector = endlessArenaSector;
            endlessArenaSector = sector;
            endlessArenaTime = 0f;
            bool custom = sector >= 0 && sector < endlessArenas.Length && endlessArenas[sector] != null;
            bool blend = previousSector >= 0 && sector >= 0 && endlessBackground.enabled;
            endlessPreviousBackground.enabled = blend;
            if (blend)
            {
                endlessPreviousBackground.sprite = endlessBackground.sprite;
                Color previous = endlessBackground.color;
                previous.a = 1f;
                endlessPreviousBackground.color = previous;
            }
            endlessArenaFade = blend || previousSector >= 0 && custom ? 0f : 1f;
            endlessBackground.sprite = custom ? endlessArenas[sector] : null;
            endlessBackground.enabled = custom;
            Color tint = sector < FluxFactorySector ? new Color(0.82f, 0.89f, 1f) : Color.white;
            tint.a = endlessArenaFade;
            endlessBackground.color = tint;
            SetEndlessEnvironment(custom ? sector : -1);
            bool skyrail = sector == 1 && custom;
            skyrailLeadCar.enabled = skyrail && skyrailLeadCar.sprite != null;
            skyrailRearCar.enabled = skyrail && skyrailRearCar.sprite != null;
            endlessMoon.enabled = skyrail && endlessMoon.sprite != null;
            endlessFloor.enabled = sector >= 0 && endlessFloor.sprite != null;
            if (!MissionStageVisible) groundRenderer.enabled = !endlessFloor.enabled;
            if (endlessFloor.enabled)
            {
                endlessFloor.transform.position = new Vector2(0f, -4.2f);
                FitMissionSprite(endlessFloor, new Vector2(6.24f, 0.80f));
                endlessFloor.color = sector switch
                {
                    0 => new Color32(202, 165, 242, 255),
                    1 => new Color32(163, 220, 255, 255),
                    FluxFactorySector => new Color32(246, 157, 118, 255),
                    PrismHarborSector => new Color32(128, 249, 177, 255),
                    ReactorCoreSector => new Color32(225, 153, 255, 255),
                    StardustTunnelSector => new Color32(163, 198, 255, 255),
                    _ => Color.white
                };
            }
            foreach (var mote in endlessHaze) mote.enabled = sector >= 0 && sector < FluxFactorySector;
            if (sector < 0) endlessPulse.enabled = false;
        }

        private void UpdateEndlessScenery(Vector2 viewport, int sector)
        {
            if (endlessArenaFade < 1f)
            {
                endlessArenaFade = Mathf.Clamp01(endlessArenaTime / 0.85f);
                float blend = Mathf.SmoothStep(0f, 1f, endlessArenaFade);
                Color currentTint = endlessBackground.color;
                currentTint.a = blend;
                endlessBackground.color = currentTint;
                if (!endlessBackground.enabled)
                {
                    Color previousTint = endlessPreviousBackground.color;
                    previousTint.a = 1f - blend;
                    endlessPreviousBackground.color = previousTint;
                }
                if (endlessArenaFade >= 1f) endlessPreviousBackground.enabled = false;
            }

            if (endlessMoon.enabled)
            {
                float drift = Mathf.Sin(endlessArenaTime * 0.24f);
                endlessMoon.transform.position = viewport * new Vector2(-0.10f + drift * 0.017f, 0.254f + drift * 0.012f);
                float diameter = Mathf.Min(viewport.x * 0.22f, 1.40f);
                FitMissionSprite(endlessMoon, Vector2.one * diameter);
                endlessMoon.color = new Color(0.68f, 0.82f, 1f, endlessArenaFade * (0.77f + drift * 0.045f));
            }
            if (skyrailLeadCar.enabled)
            {
                float trip = Mathf.Repeat(endlessArenaTime + 0.92f, 10f);
                float leadX = 1.095f - trip * 0.092f;
                float rearX = leadX + 0.108f * SkyrailPerspective(leadX);
                PositionSkyrailCar(skyrailLeadCar, viewport, leadX);
                PositionSkyrailCar(skyrailRearCar, viewport, rearX);
            }
            if (sector >= FluxFactorySector)
            {
                AnimateEndlessEnvironment(viewport, sector);
                return;
            }

            for (int i = 0; i < endlessHaze.Length; i++)
            {
                var mote = endlessHaze[i];
                float phase = Mathf.Repeat(endlessArenaTime * (0.025f + i * 0.002f) + i * 0.173f, 1f);
                float side = i % 2 == 0 ? -1f : 1f;
                float x = side * (0.39f + Mathf.Sin(phase * 6.28f + i) * 0.085f);
                float y = Mathf.Lerp(-0.34f, 0.23f, phase);
                mote.transform.position = viewport * new Vector2(x, y);
                mote.transform.localScale = new Vector3(1.25f + i * 0.15f, 0.45f + i * 0.05f, 1f);
                float alpha = Mathf.Sin(phase * Mathf.PI) * 0.10f;
                Color haze = sector == 0 ? new Color(0.72f, 0.46f, 1f) : Color.Lerp(EndlessCyan, groundRenderer.color, 0.35f);
                haze.a = alpha;
                mote.color = haze;
            }
        }

        private static float SkyrailPerspective(float x) =>
            Mathf.Lerp(0.74f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.645f, 0.96f, x)));

        private void PositionSkyrailCar(SpriteRenderer car, Vector2 viewport, float x)
        {
            float fade = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.653f, 0.724f, x));
            if (fade <= 0f || car.sprite == null)
            {
                car.color = Color.clear;
                return;
            }

            float width = 0.114f * SkyrailPerspective(x);
            // Sample both wheel contacts so the carriage pitches smoothly into the bend.
            float axle = width * 0.27f;
            Vector2 front = ViewportToScenery(viewport, x - axle, SkyrailTrackHeight(x - axle));
            Vector2 rear = ViewportToScenery(viewport, x + axle, SkyrailTrackHeight(x + axle));
            Vector2 tangent = rear - front;
            car.transform.position = (front + rear) * 0.5f;
            car.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg);
            car.transform.localScale = Vector3.one * (tangent.magnitude / 0.54f / car.sprite.bounds.size.x);
            car.color = new Color(0.77f, 0.90f, 1f, fade * endlessArenaFade);
        }

        private static Vector2 ViewportToScenery(Vector2 viewport, float x, float y) =>
            viewport * new Vector2(x - 0.5f, y - 0.5f);

        private static float SkyrailTrackHeight(float x)
        {
            int segment = 1;
            while (segment < SkyrailTrack.Length - 1 && x > SkyrailTrack[segment].x) segment++;
            Vector2 from = SkyrailTrack[segment - 1];
            Vector2 to = SkyrailTrack[segment];
            return Mathf.LerpUnclamped(from.y, to.y, (x - from.x) / (to.x - from.x));
        }

        private void UpdateEmpPulseArt()
        {
            if (state == State.Playing) empPulseRemaining = Mathf.Max(0f, empPulseRemaining - Time.unscaledDeltaTime);
            endlessPulse.enabled = empPulseRemaining > 0f;
            if (!endlessPulse.enabled) return;
            float age = 1f - empPulseRemaining / EmpPulseDuration;
            endlessPulse.transform.position = empPulsePosition;
            endlessPulse.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 2.1f, age);
            Color tint = PowerupColors[(int)Powerup.Emp];
            tint.a = (1f - age) * 0.8f;
            endlessPulse.color = tint;
        }

        private void ReleaseEndlessArt()
        {
            ReleaseEndlessEnvironments();
            foreach (var sprite in endlessArenas) if (sprite != null) Destroy(sprite);
            if (skyrailLeadCar.sprite != null) Destroy(skyrailLeadCar.sprite);
            if (skyrailRearCar.sprite != null) Destroy(skyrailRearCar.sprite);
            if (endlessMoon.sprite != null) Destroy(endlessMoon.sprite);
            if (endlessCrate != null) Destroy(endlessCrate);
            if (endlessFloor.sprite != null) Destroy(endlessFloor.sprite);
        }
    }
}
