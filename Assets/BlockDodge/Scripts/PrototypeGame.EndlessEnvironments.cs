using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private const int FluxFactorySector = 2;
        private const int PrismHarborSector = 3;
        private const int ReactorCoreSector = 4;
        private const int StardustTunnelSector = 5;

        private static readonly Vector2[] TunnelLightPaths =
        {
            new Vector2(0.02f, 0.76f), new Vector2(0.05f, 0.50f), new Vector2(0.05f, 0.32f),
            new Vector2(0.98f, 0.85f), new Vector2(0.98f, 0.68f), new Vector2(0.98f, 0.35f)
        };

        private readonly SpriteRenderer[] sectorAtmosphere = new SpriteRenderer[7];
        private SpriteRenderer factoryArm;
        private SpriteRenderer factoryBase;
        private SpriteRenderer harborFerry;
        private SpriteRenderer harborReflection;
        private SpriteRenderer reactorOuterRing;
        private SpriteRenderer reactorInnerRing;
        private SpriteRenderer reactorOrb;

        private void SetupEndlessEnvironments()
        {
            var backdrop = Resources.Load<Texture2D>(EndlessGameplayResources + "SectorArenas");
            if (backdrop != null)
            {
                int width = backdrop.width / 2;
                int height = backdrop.height / 2;
                for (int sector = FluxFactorySector; sector <= StardustTunnelSector; sector++)
                {
                    int tile = sector - FluxFactorySector;
                    int left = tile % 2 * width;
                    int top = tile / 2 * height;
                    // Leave a texel border so texture filtering never reaches the next biome.
                    endlessArenas[sector] = EndlessSpriteRegion(backdrop, left + 2, top + 2, left + width - 2, top + height - 2);
                }
            }

            factoryArm = MakeMissionRenderer("Flux Factory Arm", -6);
            factoryBase = MakeMissionRenderer("Flux Factory Arm Base", -5);
            harborFerry = MakeMissionRenderer("Prism Harbor Ferry", -6);
            harborReflection = MakeMissionRenderer("Prism Harbor Ferry Reflection", -7);
            harborReflection.flipY = true;
            reactorOrb = MakeMissionRenderer("Reactor Plasma Core", -7);
            reactorInnerRing = MakeMissionRenderer("Reactor Inner Ring", -6);
            reactorOuterRing = MakeMissionRenderer("Reactor Outer Ring", -5);
            for (int i = 0; i < sectorAtmosphere.Length; i++)
            {
                sectorAtmosphere[i] = MakeMissionRenderer("Endless Environment Light " + i, -7);
                sectorAtmosphere[i].sprite = missionMist;
            }

            var props = Resources.Load<Texture2D>(EndlessGameplayResources + "SectorProps");
            if (props == null) return;
            factoryArm.sprite = EndlessSpriteRegion(props, 68, 116, 588, 409, new Vector2(0.235f, 0.225f));
            factoryBase.sprite = EndlessSpriteRegion(props, 24, 396, 347, 516, new Vector2(0.514f, 0.108f));
            harborFerry.sprite = EndlessSpriteRegion(props, 648, 194, 1257, 438, new Vector2(0.5f, 0.046f));
            harborReflection.sprite = harborFerry.sprite;
            reactorOuterRing.sprite = EndlessSpriteRegion(props, 42, 636, 591, 1182);
            reactorInnerRing.sprite = reactorOuterRing.sprite;
            reactorOrb.sprite = EndlessSpriteRegion(props, 692, 644, 1210, 1164);
        }

        private void SetEndlessEnvironment(int sector)
        {
            factoryBase.enabled = sector == FluxFactorySector && factoryBase.sprite != null;
            factoryArm.enabled = sector == FluxFactorySector && factoryArm.sprite != null;
            harborFerry.enabled = sector == PrismHarborSector && harborFerry.sprite != null;
            harborReflection.enabled = harborFerry.enabled;
            reactorOuterRing.enabled = sector == ReactorCoreSector && reactorOuterRing.sprite != null;
            reactorInnerRing.enabled = reactorOuterRing.enabled;
            reactorOrb.enabled = sector == ReactorCoreSector && reactorOrb.sprite != null;
            foreach (var effect in sectorAtmosphere) effect.enabled = sector >= FluxFactorySector;
        }

        private void AnimateEndlessEnvironment(Vector2 viewport, int sector)
        {
            switch (sector)
            {
                case FluxFactorySector: AnimateFluxFactory(viewport); break;
                case PrismHarborSector: AnimatePrismHarbor(viewport); break;
                case ReactorCoreSector: AnimateReactorCore(viewport); break;
                case StardustTunnelSector: AnimateStardustTunnel(viewport); break;
            }
        }

        private void AnimateFluxFactory(Vector2 viewport)
        {
            float time = endlessArenaTime;
            if (factoryArm.enabled && factoryBase.enabled)
            {
                float pixelsToWorld = viewport.x * 0.29f / 564f;
                Vector2 basePosition = ViewportToScenery(viewport, 0.80f, 0.552f);
                factoryBase.transform.position = basePosition;
                factoryBase.transform.localScale = Vector3.one * (factoryBase.sprite.rect.width * pixelsToWorld);
                factoryBase.color = new Color(0.86f, 0.70f, 0.62f, endlessArenaFade);
                factoryArm.transform.position = basePosition + Vector2.up * (160f * pixelsToWorld);
                factoryArm.transform.localScale = Vector3.one * (factoryArm.sprite.rect.width * pixelsToWorld);
                // Move the upper arm around its painted joint while the base stays bolted to the catwalk.
                float movement = Mathf.SmoothStep(0f, 1f, 0.5f + 0.5f * Mathf.Sin(time * 1.12f));
                factoryArm.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-7f, 13f, movement));
                factoryArm.color = factoryBase.color;
            }

            for (int i = 0; i < sectorAtmosphere.Length; i++)
            {
                float phase = Mathf.Repeat(time * (0.21f + i * 0.022f) + 0.19f * i, 1f);
                if (i < 4)
                {
                    float x = 0.09f + i * 0.027f + Mathf.Sin(phase * 3.1f) * 0.050f;
                    float y = Mathf.Lerp(0.41f - i * 0.019f, 0.67f, phase);
                    float scale = Mathf.Lerp(0.65f, 1.40f, phase);
                    SetSectorEffect(i, viewport, x, y, new Vector2(0.15f, 0.09f) * scale,
                        new Color(1f, 0.64f, 0.58f, 0.17f * Mathf.Sin(phase * Mathf.PI)));
                }
                else
                {
                    float x = 0.955f - (i - 4) * 0.022f - phase * 0.08f;
                    float y = 0.632f + phase * (0.07f - (i - 4) * 0.014f);
                    SetSectorEffect(i, viewport, x, y, new Vector2(0.011f, 0.019f),
                        new Color(1f, 0.59f, 0.24f, 0.45f * Mathf.Sin(phase * Mathf.PI)));
                }
            }
        }

        private void AnimatePrismHarbor(Vector2 viewport)
        {
            float time = endlessArenaTime;
            float x = Mathf.Lerp(-0.19f, 1.19f, Mathf.Repeat(time + 5.4f, 17f) / 17f);
            float waterline = 0.604f + Mathf.Sin(time * 1.58f) * 0.0038f;
            if (harborFerry.enabled)
            {
                Vector2 size = new Vector2(0.31f, 0.124f) * viewport.x;
                harborFerry.transform.position = ViewportToScenery(viewport, x, waterline);
                harborFerry.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 1.24f) * 1.2f);
                harborFerry.color = new Color(0.67f, 0.88f, 0.79f, endlessArenaFade);
                FitMissionSprite(harborFerry, size);
                harborReflection.transform.position = ViewportToScenery(viewport, x, waterline - 0.003f);
                FitMissionSprite(harborReflection, new Vector2(size.x * 1.02f, size.y * 0.42f));
                harborReflection.color = new Color(0.39f, 0.84f, 0.64f, (0.17f + Mathf.Sin(time * 2.5f) * 0.035f) * endlessArenaFade);
            }

            for (int i = 0; i < sectorAtmosphere.Length; i++)
            {
                float phase = Mathf.Repeat(time * 0.43f + i * 0.217f, 1f);
                float opacity = 0.23f * Mathf.Sin(phase * Mathf.PI);
                if (i < 4)
                {
                    SetSectorEffect(i, viewport, x - 0.064f - phase * 0.24f, waterline - 0.008f - i * 0.008f,
                        new Vector2(0.10f + phase * 0.15f, 0.008f), new Color(0.53f, 1f, 0.82f, opacity));
                }
                else
                {
                    float reflectionX = i == 4 ? 0.11f : 0.90f + (i - 5) * 0.066f;
                    SetSectorEffect(i, viewport, reflectionX + Mathf.Sin(phase * 6.28f) * 0.026f,
                        0.48f - (i - 4) * 0.08f, new Vector2(0.15f + phase * 0.06f, 0.021f),
                        new Color(0.40f, 1f, 0.67f, opacity * 0.74f));
                }
            }
        }

        private void AnimateReactorCore(Vector2 viewport)
        {
            float time = endlessArenaTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(time * 1.8f);
            Vector2 center = ViewportToScenery(viewport, 0.951f, 0.674f);
            float diameter = Mathf.Min(viewport.x * 0.50f, viewport.y * 0.277f);
            if (reactorOuterRing.enabled)
            {
                reactorOuterRing.transform.position = center;
                reactorOuterRing.transform.rotation = Quaternion.Euler(0f, 0f, time * 20f);
                reactorOuterRing.color = new Color(0.71f, 0.58f, 0.95f, endlessArenaFade);
                FitMissionSprite(reactorOuterRing, Vector2.one * diameter);

                reactorInnerRing.transform.position = center;
                reactorInnerRing.transform.rotation = Quaternion.Euler(0f, 0f, 34f - time * 33f);
                reactorInnerRing.color = new Color(0.75f, 0.62f, 1f, 0.86f * endlessArenaFade);
                FitMissionSprite(reactorInnerRing, Vector2.one * (diameter * 0.67f));
            }

            if (reactorOrb.enabled)
            {
                reactorOrb.transform.position = center;
                reactorOrb.transform.rotation = Quaternion.Euler(0f, 0f, time * 8f);
                reactorOrb.color = new Color(0.76f + 0.12f * pulse, 0.48f + 0.14f * pulse, 0.95f,
                    (0.84f + 0.12f * pulse) * endlessArenaFade);
                FitMissionSprite(reactorOrb, Vector2.one * (diameter * (0.44f + 0.037f * pulse)));
            }

            for (int i = 0; i < sectorAtmosphere.Length; i++)
            {
                float phase = Mathf.Repeat(time * 0.27f + i * 0.126f, 1f);
                bool left = i < 4;
                SetSectorEffect(i, viewport, left ? 0.10f : 0.93f, left ? Mathf.Lerp(0.24f, 0.87f, phase) : Mathf.Lerp(0.48f, 0.15f, phase),
                    new Vector2(left ? 0.035f : 0.075f, 0.078f),
                    new Color(0.77f, 0.38f, 1f, 0.30f * Mathf.Sin(phase * Mathf.PI)));
            }
        }

        private void AnimateStardustTunnel(Vector2 viewport)
        {
            float time = endlessArenaTime;
            var station = new Vector2(0.754f, 0.470f);
            for (int i = 0; i < TunnelLightPaths.Length; i++)
            {
                float phase = Mathf.Repeat(time * 0.29f + i * 0.161f, 1f);
                float depth = Mathf.Lerp(0.48f, 1f, phase * phase);
                Vector2 point = Vector2.Lerp(station, TunnelLightPaths[i], depth);
                float opacity = 0.34f * Mathf.Sin(phase * Mathf.PI);
                SetSectorEffect(i, viewport, point.x, point.y, new Vector2(0.040f, 0.12f) * depth,
                    new Color(0.40f, 0.71f, 1f, opacity));
                Vector2 tangent = (TunnelLightPaths[i] - station) * viewport;
                float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg - 90f;
                sectorAtmosphere[i].transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }

            SetSectorEffect(TunnelLightPaths.Length, viewport, station.x, station.y, new Vector2(0.26f, 0.13f),
                new Color(0.52f, 0.93f, 1f, 0.16f + 0.09f * Mathf.Sin(time * 1.2f)));
        }

        private void SetSectorEffect(int index, Vector2 viewport, float x, float y, Vector2 size, Color color)
        {
            var effect = sectorAtmosphere[index];
            effect.transform.position = ViewportToScenery(viewport, x, y);
            effect.transform.localScale = new Vector3(size.x * viewport.x, size.y * viewport.y, 1f);
            effect.transform.rotation = Quaternion.identity;
            color.a *= endlessArenaFade;
            effect.color = color;
        }

        private void ReleaseEndlessEnvironments()
        {
            if (factoryArm.sprite != null) Destroy(factoryArm.sprite);
            if (factoryBase.sprite != null) Destroy(factoryBase.sprite);
            if (harborFerry.sprite != null) Destroy(harborFerry.sprite);
            if (reactorOuterRing.sprite != null) Destroy(reactorOuterRing.sprite);
            if (reactorOrb.sprite != null) Destroy(reactorOrb.sprite);
        }
    }
}
