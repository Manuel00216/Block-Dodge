using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private static readonly Color32 EndlessCyan = new Color32(83, 224, 229, 255);
        private static readonly Color32 EndlessInk = new Color32(10, 27, 49, 248);

        private sealed class PowerupBadge
        {
            public RectTransform Panel;
            public TextMeshProUGUI Timer;
            public RectTransform Fill;
            public int Seconds = -1;
        }

        private readonly PowerupBadge[] endlessPowerBadges = new PowerupBadge[3];
        private GameObject endlessHud;
        private TextMeshProUGUI endlessDodgeLabel;
        private TextMeshProUGUI endlessBestLabel;
        private RectTransform endlessNotice;
        private Image endlessNoticeIcon;
        private TextMeshProUGUI endlessNoticeText;
        private int endlessBestAtRunStart;
        private int endlessNoticeSector = -1;
        private float endlessSectorNoticeRemaining;
        private float endlessRecordNoticeRemaining;

        private void SetupEndlessHud(RectTransform root)
        {
            endlessHud = new GameObject("Endless HUD", typeof(RectTransform));
            var area = endlessHud.GetComponent<RectTransform>();
            area.SetParent(root, false);
            AnchorMenuElement(area, Vector2.zero, Vector2.one);

            var scorePanel = EndlessFrame(area, "Endless Score Panel",
                new Vector2(0.045f, 0.883f), new Vector2(0.765f, 0.972f));
            endlessDodgeLabel = MakeMenuLabel(scorePanel, "Dodge Count", "", 42, MenuCream,
                new Vector2(0.06f, 0.37f), new Vector2(0.94f, 0.94f));
            endlessDodgeLabel.alignment = TextAlignmentOptions.MidlineLeft;
            endlessBestLabel = MakeMenuLabel(scorePanel, "Difficulty and Best", "", 25, EndlessCyan,
                new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.40f));
            endlessBestLabel.alignment = TextAlignmentOptions.MidlineLeft;

            var pause = MakeButton(area, "Endless Pause", null, new Vector2(0.80f, 0.883f), new Vector2(0.955f, 0.972f), () =>
            {
                PlayGameplaySound(GameplaySound.MenuTap);
                Pause();
            });
            pause.GetComponent<Image>().color = Color.clear;
            var pauseFace = EndlessFrame(pause.GetComponent<RectTransform>(), "Pause Face", Vector2.zero, Vector2.one);
            pause.GetComponent<Button>().targetGraphic = pauseFace.GetComponent<Image>();
            for (int i = 0; i < 2; i++)
            {
                float left = 0.33f + i * 0.22f;
                var bar = MakeMenuSurface(pauseFace, "Pause Bar " + i, MenuCream);
                AnchorMenuElement(bar.rectTransform, new Vector2(left, 0.30f), new Vector2(left + 0.12f, 0.70f));
            }

            for (int i = 0; i < endlessPowerBadges.Length; i++)
            {
                Powerup kind = (Powerup)i;
                var panel = EndlessFrame(area, kind + " Status", Vector2.zero, Vector2.one, PowerupColors[i]);
                CreatePowerupIcon(panel, kind, new Vector2(0.05f, 0.20f), new Vector2(0.28f, 0.82f));
                var timer = MakeMenuLabel(panel, "Power-up Timer", "", 24, MenuCream,
                    new Vector2(0.29f, 0.20f), new Vector2(0.95f, 0.92f), true);
                var track = MakeMenuSurface(panel, "Power-up Time Track", new Color32(31, 55, 70, 255));
                AnchorMenuElement(track.rectTransform, new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.20f));
                var fill = MakeMenuSurface(track.rectTransform, "Power-up Time Fill", PowerupColors[i]);
                AnchorMenuElement(fill.rectTransform, Vector2.zero, Vector2.one);
                endlessPowerBadges[i] = new PowerupBadge { Panel = panel, Timer = timer, Fill = fill.rectTransform };
                panel.gameObject.SetActive(false);
            }

            endlessNotice = EndlessFrame(area, "Endless Run Notice", new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.105f));
            endlessNoticeIcon = CreatePowerupIcon(endlessNotice, Powerup.Shield, new Vector2(0.03f, 0.14f), new Vector2(0.14f, 0.86f));
            endlessNoticeText = MakeMenuLabel(endlessNotice, "Notice Text", "", 25, MenuCream,
                new Vector2(0.07f, 0.06f), new Vector2(0.95f, 0.94f));
            endlessHud.SetActive(false);
        }

        private Image CreatePowerupIcon(RectTransform parent, Powerup kind, Vector2 min, Vector2 max)
        {
            var icon = MakeMenuSurface(parent, kind + " Icon", PowerupColors[(int)kind]);
            icon.sprite = powerupSprites[(int)kind];
            icon.type = Image.Type.Simple;
            icon.preserveAspect = true;
            AnchorMenuElement(icon.rectTransform, min, max);
            return icon;
        }

        private void RefreshEndlessScoreUi()
        {
            endlessDodgeLabel.text = $"DODGED  {score}";
            endlessBestLabel.text = $"{EndlessDifficultyNames[endlessDifficulty]}  ·  Best {Mathf.Max(score, EndlessBest)}";
            if (score == 0)
            {
                endlessNoticeSector = -1;
                endlessRecordNoticeRemaining = 0f;
            }
            if (endlessNoticeSector != EndlessSectorIndex)
            {
                endlessNoticeSector = EndlessSectorIndex;
                endlessSectorNoticeRemaining = 2.6f;
            }
            if (endlessBestAtRunStart > 0 && score == endlessBestAtRunStart + 1)
                endlessRecordNoticeRemaining = 2.6f;
        }

        private void UpdateEndlessUi()
        {
            bool playing = endlessMode && state == State.Playing;
            if (endlessHud.activeSelf != playing) endlessHud.SetActive(playing);
            if (!playing) return;

            int slot = 0;
            UpdatePowerupBadge(Powerup.Shield, shieldCharged ? 1f : 0f, 1, ref slot);
            UpdatePowerupBadge(Powerup.Clock, slowTimeRemaining, SlowTimeDurationSeconds, ref slot);
            UpdatePowerupBadge(Powerup.Magnet, gemMagnetRemaining, GemMagnetDurationSeconds, ref slot);

            bool hint = powerupHintRemaining > 0f;
            bool newBest = !hint && endlessRecordNoticeRemaining > 0f;
            bool newSector = !hint && !newBest && endlessSectorNoticeRemaining > 0f;
            if (newBest) endlessRecordNoticeRemaining -= Time.unscaledDeltaTime;
            if (newSector) endlessSectorNoticeRemaining -= Time.unscaledDeltaTime;
            bool show = hint || newBest || newSector;
            if (endlessNotice.gameObject.activeSelf != show) endlessNotice.gameObject.SetActive(show);
            if (!show) return;
            string text = hint ? PowerupNoticeText(powerupKind) : newBest ? "New personal best!" : EndlessSectorNames[endlessNoticeSector];
            if (endlessNoticeText.text != text) endlessNoticeText.text = text;
            if (endlessNoticeIcon.gameObject.activeSelf != hint)
            {
                endlessNoticeIcon.gameObject.SetActive(hint);
                endlessNoticeText.rectTransform.anchorMin = new Vector2(hint ? 0.16f : 0.07f, 0.06f);
            }
            if (!hint) return;
            endlessNoticeIcon.sprite = powerupSprites[(int)powerupKind];
            endlessNoticeIcon.color = PowerupColors[(int)powerupKind];
        }

        private bool EndlessNoticeVisible => powerupHintRemaining > 0f ||
            endlessRecordNoticeRemaining > 0f || endlessSectorNoticeRemaining > 0f;

        private static string PowerupNoticeText(Powerup power) => power switch
        {
            Powerup.Shield => "Shield blocks one hit",
            Powerup.Clock => $"Slow Time · {SlowTimeDurationSeconds} seconds",
            Powerup.Magnet => $"Gem Magnet · {GemMagnetDurationSeconds} seconds",
            Powerup.Emp => "EMP Pulse clears one falling block",
            _ => ""
        };

        private void UpdatePowerupBadge(Powerup power, float remaining, int duration, ref int slot)
        {
            var badge = endlessPowerBadges[(int)power];
            bool visible = remaining > 0f;
            if (badge.Panel.gameObject.activeSelf != visible) badge.Panel.gameObject.SetActive(visible);
            if (!visible) return;

            float left = 0.045f + slot * 0.306f;
            Vector2 anchor = new Vector2(left, 0.823f);
            if (badge.Panel.anchorMin != anchor)
                AnchorMenuElement(badge.Panel, anchor, new Vector2(left + 0.296f, 0.875f));
            slot++;
            int seconds = Mathf.CeilToInt(remaining);
            if (badge.Seconds != seconds)
            {
                badge.Seconds = seconds;
                badge.Timer.text = power switch
                {
                    Powerup.Shield => "Shield",
                    Powerup.Clock => $"Slow {seconds}s",
                    _ => $"Magnet {seconds}s"
                };
            }
            badge.Fill.anchorMax = new Vector2(remaining / duration, 1f);
        }

        private RectTransform EndlessFrame(RectTransform parent, string name, Vector2 min, Vector2 max, Color? accent = null)
        {
            var frame = MakeMenuSurface(parent, name, accent ?? EndlessCyan);
            AnchorMenuElement(frame.rectTransform, min, max);
            var surface = MakeMenuSurface(frame.rectTransform, "Surface", EndlessInk);
            InsetMenuElement(surface.rectTransform, 3f);
            return frame.rectTransform;
        }

        private RectTransform BeginEndlessPlayPanel(string title)
        {
            var root = overlay.GetComponent<RectTransform>();
            ResetSubpage(root, new Color32(7, 13, 32, 192));
            root.GetComponent<Image>().raycastTarget = true;
            var panel = EndlessFrame(root, title + " Panel", new Vector2(0.064f, 0.19f), new Vector2(0.936f, 0.84f));
            EndlessPanelLabel(panel, "Sector", $"{EndlessDifficultyNames[endlessDifficulty]}  ·  {EndlessSectorNames[EndlessSectorIndex]}", 24,
                0.882f, 0.960f, EndlessCyan);
            EndlessPanelLabel(panel, "Title", title, 50, 0.763f, 0.891f, MenuCream);
            return panel;
        }

        private void EndlessPanelLabel(RectTransform panel, string name, string text, int size, float bottom, float top, Color color) =>
            MakeMenuLabel(panel, name, text, size, color, new Vector2(0.07f, bottom), new Vector2(0.93f, top));

        private Button EndlessAction(RectTransform panel, string text, float bottom, float top, UnityAction action, bool primary = false)
        {
            Color frame = primary ? MenuGold : new Color32(53, 137, 150, 255);
            Color fill = primary ? new Color32(27, 119, 100, 255) : new Color32(13, 45, 61, 255);
            var card = MakeSubpageCard(panel, text, new Vector2(0.09f, bottom), new Vector2(0.91f, top), frame, fill, action);
            MakeMenuLabel(card.Face, "Action Label", text, 34, MenuCream, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f));
            return card.Rect.GetComponent<Button>();
        }

        private void ShowEndlessPausePanel()
        {
            var panel = BeginEndlessPlayPanel("Paused");
            EndlessPanelLabel(panel, "Run Score", $"Dodged {score}  ·  Best {EndlessBest}", 33, 0.652f, 0.75f, MenuCream);
            EndlessAction(panel, "Resume", 0.48f, 0.61f, Resume, true);
            EndlessAction(panel, "Restart run", 0.31f, 0.44f, () => ConfirmEndlessLeave("Restart this run?", "Restart run", StartRun));
            EndlessAction(panel, "Change difficulty", 0.14f, 0.27f, () =>
                ConfirmEndlessLeave("Change difficulty?", "Change difficulty", ShowEndlessDifficulty));
            MakeSubpageFooter(overlay.GetComponent<RectTransform>(), "Pause Back to Menu", () =>
                ConfirmEndlessLeave("Leave this run?", "Back to menu", ShowMainMenu));
        }

        private void ConfirmEndlessLeave(string question, string label, UnityAction action)
        {
            if (score == 0 && runGemsCollected == 0 && endlessRunSeconds < 5f)
            {
                action();
                return;
            }
            var panel = BeginEndlessPlayPanel(question);
            EndlessPanelLabel(panel, "Run Notice", "This ends your current run.", 32, 0.577f, 0.70f, MenuCream);
            EndlessAction(panel, "Keep playing", 0.356f, 0.505f, Resume, true);
            EndlessAction(panel, label, 0.153f, 0.303f, action);
        }

        private void ShowEndlessResults()
        {
            var panel = BeginEndlessPlayPanel("Run over");
            EndlessPanelLabel(panel, "Dodged", $"{score} DODGED", 58, 0.628f, 0.762f, MenuCream);
            string best = score > endlessBestAtRunStart ? $"New best  ·  {EndlessBest}" : $"Personal best  ·  {EndlessBest}";
            EndlessPanelLabel(panel, "Best", best, 29, 0.548f, 0.634f, EndlessCyan);
            EndlessPanelLabel(panel, "Gems", $"+{runGemsCollected} gems this run  ·  {cosmeticGems} in wallet", 25, 0.465f, 0.549f, MenuCream);
            int missing = ReviveCost - cosmeticGems;
            string revive = missing > 0 ? $"Revive · Need {missing} more {(missing == 1 ? "gem" : "gems")}" : $"Revive · {ReviveCost} gems";
            var reviveButton = EndlessAction(panel, revive, 0.269f, 0.419f, ReviveEndlessRun);
            reviveButton.interactable = missing <= 0;
            EndlessAction(panel, "Run again", 0.081f, 0.232f, StartRun, true);
            MakeSubpageFooter(overlay.GetComponent<RectTransform>(), "Results Back to Menu", ShowMainMenu);
        }
    }
}
