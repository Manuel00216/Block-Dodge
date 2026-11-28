using TMPro;
using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private enum Powerup { Shield, Clock, Magnet }
        private enum CollectibleMotion { Falling, Caught, Missed }

        private static readonly (float Delay, float OpeningInterval, float FastInterval, float OpeningSpeed,
            float FastSpeed, float RampSeconds, float OpeningWarning, float FastWarning,
            int PairsAt, int SlidesAt, int RollersAt, int VentsAt)[] EndlessPace =
        {
            (1.5f, 1.70f, 0.85f, 2.9f, 6.7f, 150f, 0.95f, 0.65f, 24, 30, 70, 120),
            (1.0f, 1.28f, 0.68f, 3.8f, 8.2f, 125f, 0.80f, 0.60f,  6,  8, 50,  90),
            (0.6f, 1.00f, 0.54f, 4.8f, 9.3f, 115f, 0.70f, 0.56f,  0,  4, 35,  65)
        };
        private static readonly Color[] PowerupColors =
        {
            new Color(0.25f, 0.76f, 1f), new Color(0.83f, 0.49f, 1f), new Color(1f, 0.77f, 0.28f)
        };
        private const float SlowTimeScale = 0.66f;
        private const int ReviveGemStep = 5;
        private const string SeenPowerupHintsKey = "BlockDodge.Endless.SeenPowerupHints";

        private LevelDefinition endlessWave;
        private float endlessRunSeconds;
        private float endlessWarningSeconds;
        private int revivesUsed;

        private readonly Sprite[] powerupSprites = new Sprite[PowerupColors.Length];
        private GameObject powerup;
        private Powerup powerupKind;
        private int lastPowerup = -1;
        private float powerupSpawnRemaining;
        private bool shieldCharged;
        private float shieldGraceRemaining;
        private float slowTimeRemaining;
        private float gemMagnetRemaining;
        private SpriteRenderer shieldVisual;
        private TextMeshProUGUI powerupText;
        private int seenPowerupHints;
        private float powerupHintRemaining;

        private GameObject FallingCollectible => gem != null ? gem : powerup;
        private int ReviveCost => ReviveGemStep * (revivesUsed + 1);

        private void StartEndlessPace()
        {
            endlessRunSeconds = 0f;
            revivesUsed = 0;
            lastPowerup = -1;
            spawnTimer = EndlessPace[endlessDifficulty].Delay;
            PlanEndlessWave();
        }

        private void PlanEndlessWave()
        {
            var preset = EndlessPace[endlessDifficulty];
            float ramp = Mathf.Clamp01(endlessRunSeconds / preset.RampSeconds);
            float interval = Mathf.Lerp(preset.OpeningInterval, preset.FastInterval, ramp);
            float speed = Mathf.Lerp(preset.OpeningSpeed, preset.FastSpeed, ramp);
            endlessWarningSeconds = Mathf.Lerp(preset.OpeningWarning, preset.FastWarning, ramp);

            int sector = EndlessSectorIndex;
            int slideEvery = score >= preset.SlidesAt ? Mathf.Max(4, 9 - score / 30) : 0;
            float slideSpeed = slideEvery > 0 ? Mathf.Lerp(0.95f, 1.8f, ramp) : 0f;
            int rollEvery = score >= preset.RollersAt ? (score >= preset.RollersAt + 50 ? 6 : 8) : 0;
            int ventEvery = score >= preset.VentsAt ? (score >= preset.VentsAt + 75 ? 7 : 9) : 0;
            if (slideEvery > 0 && (sector == 1 || sector == 5))
            {
                slideEvery = Mathf.Max(4, slideEvery - (sector == 1 ? 2 : 1));
                if (sector == 1) slideSpeed += 0.15f;
            }
            if (rollEvery > 0 && (sector == 4 || sector == 5))
                rollEvery = Mathf.Max(5, rollEvery - (sector == 4 ? 2 : 1));
            if (ventEvery > 0 && (sector == 2 || sector == 5))
                ventEvery = Mathf.Max(6, ventEvery - (sector == 2 ? 2 : 1));

            endlessWave = new LevelDefinition(0, interval, speed, 2.1f, slideEvery, slideSpeed, rollEvery, ventEvery);
        }

        private float WarningDuration(bool rolling)
        {
            if (rolling) return TumbleweedWarningSeconds;
            return endlessMode ? endlessWarningSeconds : 0.65f;
        }

        private bool IsEndlessPairWave()
        {
            if (endlessDifficulty == 2 && waveNumber == 1) return true;
            if (score < EndlessPace[endlessDifficulty].PairsAt) return false;
            int interval = 7 - endlessDifficulty;
            if (EndlessSectorIndex == 3 || EndlessSectorIndex == 5) interval--;
            return waveNumber % interval == 0;
        }

        private void TickEndless(float seconds)
        {
            endlessRunSeconds += seconds;
            powerupSpawnRemaining -= seconds;
            shieldGraceRemaining = Mathf.Max(0f, shieldGraceRemaining - seconds);
            if (powerupHintRemaining > 0f)
            {
                powerupHintRemaining = Mathf.Max(0f, powerupHintRemaining - seconds);
                if (powerupHintRemaining == 0f) RefreshPowerupHud();
            }
            if (slowTimeRemaining > 0f)
            {
                slowTimeRemaining = Mathf.Max(0f, slowTimeRemaining - seconds);
                if (slowTimeRemaining == 0f)
                {
                    Time.timeScale = 1f;
                    RefreshPowerupHud();
                }
            }
            if (gemMagnetRemaining > 0f)
            {
                gemMagnetRemaining = Mathf.Max(0f, gemMagnetRemaining - seconds);
                if (gemMagnetRemaining == 0f) RefreshPowerupHud();
            }
        }

        private void TrySpawnPowerup()
        {
            if (powerupSpawnRemaining > 0f || collectibleSpawnCooldown > 0f || FallingCollectible != null ||
                firstIncomingWarning != null || ventWarning != null || activeVent != null) return;
            if (!TryFindCollectibleLane(out float x))
            {
                powerupSpawnRemaining = 0.5f;
                return;
            }

            int choice = lastPowerup < 0 ? (int)Powerup.Shield : Random.Range(0, powerupSprites.Length);
            while (choice == lastPowerup || (shieldCharged && choice == (int)Powerup.Shield))
                choice = (choice + 1) % powerupSprites.Length;
            lastPowerup = choice;
            powerupKind = (Powerup)choice;
            powerup = MakeSprite("Powerup " + powerupKind, new Vector2(x, 6.6f), new Vector2(0.75f, 0.75f), PowerupColors[choice], 3);
            powerup.GetComponent<SpriteRenderer>().sprite = powerupSprites[choice];
            powerupSpawnRemaining = Random.Range(19f, 25f);
        }

        private void MovePowerup(float playerX)
        {
            if (powerup == null) return;
            CollectibleMotion result = MoveFallingCollectible(powerup, playerX, false);
            if (result == CollectibleMotion.Falling)
            {
                ShowFirstPowerupHint();
                return;
            }
            Destroy(powerup);
            powerup = null;
            collectibleSpawnCooldown = 1f;
            if (result == CollectibleMotion.Missed) return;
            PlayGameplaySound(GameplaySound.Powerup);

            switch (powerupKind)
            {
                case Powerup.Shield:
                    shieldCharged = true;
                    break;
                case Powerup.Clock:
                    slowTimeRemaining = 5f;
                    Time.timeScale = SlowTimeScale;
                    break;
                case Powerup.Magnet:
                    gemMagnetRemaining = 8f;
                    gemSpawnTimer = Mathf.Min(gemSpawnTimer, 1f);
                    break;
            }
            RefreshPowerupHud();
        }

        private void ShowFirstPowerupHint()
        {
            int hintFlag = 1 << (int)powerupKind;
            if ((seenPowerupHints & hintFlag) != 0 || gameCamera == null) return;
            if (gameCamera.WorldToViewportPoint(powerup.transform.position).y > 0.94f) return;

            seenPowerupHints |= hintFlag;
            PlayerPrefs.SetInt(SeenPowerupHintsKey, seenPowerupHints);
            powerupHintRemaining = 3.5f;
            RefreshPowerupHud();
        }

        private static CollectibleMotion MoveFallingCollectible(GameObject item, float playerX, bool attracted)
        {
            Vector3 position = item.transform.position;
            float nextY = position.y - GemFallSpeed * Time.fixedDeltaTime;
            if (attracted && position.y <= PlayerY + 4f)
                position.x = Mathf.MoveTowards(position.x, playerX, 8f * Time.fixedDeltaTime);
            item.transform.position = new Vector3(position.x, nextY, position.z);
            if (nextY <= PlayerY + 0.68f && position.y >= PlayerY - 0.68f && Mathf.Abs(playerX - position.x) <= 0.68f)
                return CollectibleMotion.Caught;
            return nextY < PlayerY - 0.68f ? CollectibleMotion.Missed : CollectibleMotion.Falling;
        }

        private bool TryAbsorbEndlessHit(Collider2D hazard)
        {
            if (!shieldCharged && shieldGraceRemaining <= 0f) return false;
            if (shieldCharged)
            {
                shieldCharged = false;
                shieldGraceRemaining = 0.35f;
                RefreshPowerupHud();
                PlayGameplaySound(GameplaySound.Impact);
            }
            if (hazard != null)
            {
                hazard.enabled = false;
                if (hazard.TryGetComponent(out FallingBlock block))
                {
                    block.enabled = false;
                    RemoveBlock(block);
                }
                else if (hazard.gameObject == activeVent) ClearWorldHazards();
            }
            return true;
        }

        private void ResetEndlessPowerups()
        {
            if (powerup != null) Destroy(powerup);
            powerup = null;
            shieldCharged = false;
            shieldGraceRemaining = 0f;
            slowTimeRemaining = 0f;
            gemMagnetRemaining = 0f;
            powerupSpawnRemaining = 12f;
            powerupHintRemaining = 0f;
            RefreshPowerupHud();
        }

        private void CreateShieldVisual(Transform player)
        {
            var shield = new GameObject("Shield aura", typeof(SpriteRenderer));
            shield.transform.SetParent(player, false);
            shield.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
            shieldVisual = shield.GetComponent<SpriteRenderer>();
            shieldVisual.sprite = checkpointSprite;
            shieldVisual.color = new Color(0.25f, 0.76f, 1f, 0.65f);
            shieldVisual.sortingOrder = 3;
            shieldVisual.enabled = false;
        }

        private void RefreshPowerupHud()
        {
            if (shieldVisual != null) shieldVisual.enabled = shieldCharged;
            if (powerupText == null) return;
            string status = shieldCharged ? "SHIELD READY" : "";
            if (slowTimeRemaining > 0f) status += status.Length == 0 ? "SLOW TIME" : "  •  SLOW TIME";
            if (gemMagnetRemaining > 0f) status += status.Length == 0 ? "GEM MAGNET" : "  •  GEM MAGNET";
            if (powerupHintRemaining > 0f)
            {
                status = powerupKind switch
                {
                    Powerup.Shield => "Shield blocks one hit",
                    Powerup.Clock => "Slow Time slows falling hazards",
                    Powerup.Magnet => "Magnet pulls gems toward you",
                    _ => status
                };
            }
            powerupText.color = new Color(0.74f, 0.94f, 1f);
            powerupText.text = status;
            powerupText.gameObject.SetActive(status.Length != 0);
        }

        private void LoadPowerupSprites()
        {
            const int size = 64;
            for (int i = 0; i < powerupSprites.Length; i++)
            {
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                    float radius = p.magnitude;
                    if (radius > 0.94f) continue;
                    bool glyph = (Powerup)i switch
                    {
                        Powerup.Shield => p.y <= 0.50f && p.y >= -0.58f &&
                            Mathf.Abs(p.x) <= Mathf.Min(0.42f, (p.y + 0.58f) * 0.80f),
                        Powerup.Clock => (radius >= 0.43f && radius <= 0.58f) ||
                            (Mathf.Abs(p.x) < 0.07f && p.y >= 0f && p.y < 0.32f) ||
                            (p.x >= 0f && p.x < 0.28f && Mathf.Abs(p.y) < 0.07f),
                        _ => (p.y > 0f && p.y < 0.48f && Mathf.Abs(p.x) >= 0.31f && Mathf.Abs(p.x) <= 0.57f) ||
                            (p.y <= 0f && radius >= 0.31f && radius <= 0.57f)
                    };
                    pixels[y * size + x] = radius > 0.80f || glyph ? Color.white : new Color(0.12f, 0.14f, 0.21f);
                }
                texture.SetPixels32(pixels);
                texture.Apply();
                powerupSprites[i] = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }
        }

        private void DestroyPowerupSprites()
        {
            foreach (Sprite sprite in powerupSprites)
            {
                if (sprite == null) continue;
                Destroy(sprite.texture);
                Destroy(sprite);
            }
        }

        private void ShowEndlessResults()
        {
            string detail = "Dodged " + score + " hazards.   Best: " + EndlessBest +
                "\nGems collected: " + runGemsCollected + "\nBalance: " + cosmeticGems + " gems";
            ShowOverlay("RUN OVER", detail, "REVIVE FOR " + ReviveCost + " GEMS", ReviveEndlessRun,
                "RUN AGAIN", StartRun, "MAIN MENU", ShowMainMenu, primaryInteractable: cosmeticGems >= ReviveCost);
        }

        private void ReviveEndlessRun()
        {
            if (!endlessMode || state != State.GameOver || !TrySpendCosmeticGems(ReviveCost)) return;
            PlayerPrefs.Save();
            revivesUsed++;
            ClearRunObjects();
            Time.timeScale = 1f;
            playerBody.position = new Vector2(0f, PlayerY);
            spawnTimer = 1.35f;
            gemSpawnTimer = 1.5f;
            collectibleSpawnCooldown = 0f;
            state = State.Playing;
            UpdateScore();
            scoreText.gameObject.SetActive(true);
            bonusText.gameObject.SetActive(true);
            overlay.SetActive(false);
            pauseButton.SetActive(true);
            PlayGameplaySound(GameplaySound.Revive);
        }
    }
}
