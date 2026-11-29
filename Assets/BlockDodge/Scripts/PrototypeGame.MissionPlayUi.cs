using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private const string MissionTipsKey = "BlockDodge.Mission.SeenTips";
        private const int MissionMoveTip = 1;
        private const int MissionIceTip = 2;
        private const int MissionTumbleweedTip = 4;
        private const int MissionVentTip = 8;
        private static readonly Color32 MissionCardInk = new Color32(13, 24, 35, 255);
        private static readonly Color32 MissionScrim = new Color32(7, 15, 24, 153);

        private GameObject missionHud;
        private UnityEngine.UI.Image missionHudFrame;
        private UnityEngine.UI.Image missionPauseFrame;
        private RectTransform missionHudProgressBar;
        private TextMeshProUGUI missionHudScore;
        private TextMeshProUGUI missionHudSavedStars;
        private GameObject missionTip;
        private TextMeshProUGUI missionTipText;
        private CanvasGroup missionPlayPanel;
        private float missionPlayPanelAge;
        private int missionHudWorld = -1;
        private int seenMissionTips;
        private int missionBonusTier;
        private int missionBestAtStart;
        private float missionTipRemaining;

        private void SetupMissionHud(RectTransform root)
        {
            if (menuCardSprite == null) CreateMainMenuDecoration();
            seenMissionTips = PlayerPrefs.GetInt(MissionTipsKey, 0);
            missionHud = new GameObject("Mission HUD", typeof(RectTransform));
            missionHud.transform.SetParent(root, false);
            var area = missionHud.GetComponent<RectTransform>();
            AnchorMenuElement(area, Vector2.zero, Vector2.one);

            missionHudFrame = MakeMenuSurface(area, "Dodge Counter", MenuGold);
            AnchorMenuElement(missionHudFrame.rectTransform, new Vector2(0.04f, 0.887f), new Vector2(0.72f, 0.976f));
            var scorePanel = MakeMenuSurface(missionHudFrame.rectTransform, "Counter Surface", MissionCardInk);
            InsetMenuElement(scorePanel.rectTransform, 3f);
            missionHudScore = MakeMenuLabel(scorePanel.rectTransform, "Dodge Progress", "", 38, MenuCream,
                new Vector2(0.075f, 0.28f), new Vector2(0.94f, 0.92f), true);

            var track = MakeMenuSurface(scorePanel.rectTransform, "Dodge Progress Track", new Color32(52, 68, 80, 255));
            AnchorMenuElement(track.rectTransform, new Vector2(0.077f, 0.11f), new Vector2(0.92f, 0.23f));
            missionHudProgressBar = MakeMenuSurface(track.rectTransform, "Dodge Progress Fill", MenuGold).rectTransform;
            AnchorMenuElement(missionHudProgressBar, Vector2.zero, Vector2.up);

            var saved = MakeMenuSurface(area, "Banked Stars Badge", MissionCardInk);
            AnchorMenuElement(saved.rectTransform, new Vector2(0.04f, 0.842f), new Vector2(0.36f, 0.881f));
            missionHudSavedStars = MakeMenuLabel(saved.rectTransform, "Banked Stars", "", 21, MenuGold,
                new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.92f));
            saved.gameObject.SetActive(false);

            var pause = MakeButton(area, "Mission Pause", null, new Vector2(0.80f, 0.887f), new Vector2(0.96f, 0.976f), () =>
            {
                PlayGameplaySound(GameplaySound.MenuTap);
                Pause();
            });
            var hit = pause.GetComponent<UnityEngine.UI.Image>();
            hit.color = Color.clear;
            hit.canvasRenderer.cullTransparentMesh = false;
            missionPauseFrame = MakeMenuSurface(pause.GetComponent<RectTransform>(), "Pause Frame", MenuGold);
            AnchorMenuElement(missionPauseFrame.rectTransform, Vector2.zero, Vector2.one);
            pause.GetComponent<UnityEngine.UI.Button>().targetGraphic = missionPauseFrame;
            var pauseFace = MakeMenuSurface(missionPauseFrame.rectTransform, "Pause Surface", MissionCardInk);
            InsetMenuElement(pauseFace.rectTransform, 3f);
            for (int i = 0; i < 2; i++)
            {
                float left = i == 0 ? 0.30f : 0.55f;
                var bar = MakeMenuSurface(pauseFace.rectTransform, "Pause Bar " + i, MenuCream);
                AnchorMenuElement(bar.rectTransform, new Vector2(left, 0.27f), new Vector2(left + 0.14f, 0.73f));
            }

            var tip = MakeMenuSurface(area, "Mission Tip", MissionCardInk);
            AnchorMenuElement(tip.rectTransform, new Vector2(0.08f, 0.030f), new Vector2(0.92f, 0.114f));
            missionTip = tip.gameObject;
            missionTipText = MakeText(tip.rectTransform, "Tip Text", "", 29,
                new Vector2(0.04f, 0.085f), new Vector2(0.96f, 0.915f));
            missionTipText.color = MenuCream;
            missionTip.SetActive(false);
            missionHud.SetActive(false);
        }

        private int MissionRunTarget => missionBonusTier > 0 && IsPerformanceStarWorld
            ? StarThreshold(levelIndex, missionBonusTier + 1)
            : levels[levelIndex].target;

        private void UpdateMissionDodgeCounter()
        {
            int target = MissionRunTarget;
            missionHudScore.text = $"DODGED  <b>{score} / {target}</b>";
            missionHudProgressBar.anchorMax = new Vector2(Mathf.Clamp01((float)score / Mathf.Max(1, target)), 1f);
            missionHudSavedStars.transform.parent.gameObject.SetActive(missionBonusTier > 0);
            if (missionBonusTier > 0)
                missionHudSavedStars.text = missionBonusTier == 1 ? "1 star saved" : $"{missionBonusTier} stars saved";
        }

        private void UpdateMissionPlayUi()
        {
            bool playing = !endlessMode && state == State.Playing;
            if (missionHud.activeSelf != playing) missionHud.SetActive(playing);
            if (playing)
            {
                int world = levelIndex / LevelsPerWorld;
                if (world != missionHudWorld)
                {
                    missionHudWorld = world;
                    missionHudFrame.color = MapWorldColors[world].Accent;
                    missionPauseFrame.color = MapWorldColors[world].Accent;
                }
                missionTipRemaining = Mathf.Max(0f, missionTipRemaining - Time.unscaledDeltaTime);
            }
            bool showTip = playing && missionTipRemaining > 0f;
            if (missionTip.activeSelf != showTip) missionTip.SetActive(showTip);

            if (endlessMode || missionPlayPanel == null || !missionPlayPanel.isActiveAndEnabled || missionPlayPanelAge >= 0.18f) return;
            missionPlayPanelAge += Time.unscaledDeltaTime;
            float ease = Mathf.SmoothStep(0f, 1f, missionPlayPanelAge / 0.18f);
            missionPlayPanel.alpha = ease;
            missionPlayPanel.GetComponent<RectTransform>().anchoredPosition = Vector2.down * (14f * (1f - ease));
        }

        private void ShowMissionTipOnce(int tip, string label)
        {
            if (endlessMode || (seenMissionTips & tip) != 0) return;
            seenMissionTips |= tip;
            PlayerPrefs.SetInt(MissionTipsKey, seenMissionTips);
            missionTipText.text = label;
            missionTipRemaining = 3.5f;
        }

        private RectTransform BeginMissionPlayPanel(string title)
        {
            var root = overlay.GetComponent<RectTransform>();
            ResetSubpage(root, MissionScrim);
            overlay.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var palette = MapWorldColors[levelIndex / LevelsPerWorld];
            var frame = MakeMenuSurface(root, title + " Panel", palette.Accent);
            var panel = frame.rectTransform;
            AnchorMenuElement(panel, new Vector2(0.07f, 0.233f), new Vector2(0.93f, 0.856f));
            var surface = MakeMenuSurface(panel, "Panel Surface", palette.Panel);
            InsetMenuElement(surface.rectTransform, 4f);
            missionPlayPanel = panel.gameObject.AddComponent<CanvasGroup>();
            missionPlayPanel.alpha = 0f;
            missionPlayPanelAge = 0f;
            panel.anchoredPosition = Vector2.down * 14f;
            MakeMenuLabel(panel, "World and Level", $"{WorldNames[levelIndex / LevelsPerWorld]}  ·  Level {levelIndex + 1}", 26,
                palette.Accent, new Vector2(0.06f, 0.900f), new Vector2(0.94f, 0.965f));
            MakeMenuLabel(panel, "Panel Title", title, 49, MenuCream,
                new Vector2(0.06f, 0.763f), new Vector2(0.94f, 0.900f));
            return panel;
        }

        private void MissionText(RectTransform panel, string label, string text, int size, float bottom, float top)
        {
            MakeText(panel, label, text, size, new Vector2(0.09f, bottom), new Vector2(0.91f, top)).color = MenuCream;
        }

        private void MissionSectionTitle(RectTransform panel, string title, float bottom, float top)
        {
            MakeMenuLabel(panel, title, title, 24, MapWorldColors[levelIndex / LevelsPerWorld].Accent,
                new Vector2(0.10f, bottom), new Vector2(0.90f, top), true);
        }

        private void MissionAction(RectTransform panel, string label, float bottom, float top, UnityAction action,
            bool primary = false, float left = 0.13f, float right = 0.87f)
        {
            var palette = MapWorldColors[levelIndex / LevelsPerWorld];
            Color frame = primary ? MenuGold : palette.Accent;
            Color fill = primary ? new Color32(28, 110, 92, 255) : MissionCardInk;
            var card = MakeSubpageCard(panel, label, new Vector2(left, bottom), new Vector2(right, top), frame, fill, action);
            MakeMenuLabel(card.Face, "Action Label", label, 32, MenuCream, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.92f));
        }

        private void MissionRow(RectTransform panel, string label, string note, Sprite icon, float bottom, float top)
        {
            var row = MakeMenuSurface(panel, label + " Row", MissionCardInk);
            AnchorMenuElement(row.rectTransform, new Vector2(0.09f, bottom), new Vector2(0.91f, top));
            if (icon == null)
                AddMenuIcon(row.rectTransform, MenuIcon.Star, MenuGold, new Vector2(0.031f, 0.11f), new Vector2(0.17f, 0.89f));
            else
            {
                var image = new GameObject(label + " Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
                image.transform.SetParent(row.rectTransform, false);
                var graphic = image.GetComponent<UnityEngine.UI.Image>();
                graphic.sprite = icon;
                graphic.preserveAspect = true;
                graphic.raycastTarget = false;
                AnchorMenuElement(graphic.rectTransform, new Vector2(0.035f, 0.17f), new Vector2(0.16f, 0.83f));
            }
            MakeMenuLabel(row.rectTransform, "Goal", label, 29, MenuCream, new Vector2(0.18f, 0.04f), new Vector2(0.77f, 0.96f), true);
            MakeMenuLabel(row.rectTransform, "Goal Value", note, 23, MenuGold, new Vector2(0.77f, 0.07f), new Vector2(0.97f, 0.93f));
        }

        private void MissionStars(RectTransform panel, int stars, float bottom, float top)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = 0.274f + i * 0.15f;
                AddMenuIcon(panel, MenuIcon.Star, i < stars ? MenuGold : new Color32(117, 131, 145, 255),
                    new Vector2(x, bottom), new Vector2(x + 0.15f, top));
            }
        }

        private void ShowMissionReadyPanel()
        {
            var panel = BeginMissionPlayPanel(LevelNames[levelIndex]);
            MissionSectionTitle(panel, "Clear goal", 0.695f, 0.759f);
            string obstacle = IsPerformanceStarWorld ? "hazards" : "blocks";
            MissionRow(panel, $"Dodge {levels[levelIndex].target} {obstacle}", "1 star", null, 0.590f, 0.692f);
            MissionSectionTitle(panel, "Bonus stars", 0.519f, 0.586f);
            if (IsPerformanceStarWorld)
            {
                MissionRow(panel, $"Dodge {StarThreshold(levelIndex, 2)} hazards", "2 stars", null, 0.416f, 0.517f);
                MissionRow(panel, $"Dodge {StarThreshold(levelIndex, 3)} hazards", "3 stars", null, 0.308f, 0.409f);
            }
            else
            {
                MissionRow(panel, $"Catch {GemGoal} gems", "+1 star", MissionGemArt, 0.416f, 0.517f);
                MissionRow(panel, $"Touch {CheckpointGoal} checkpoint rings", "+1 star", MissionCheckpointArt, 0.308f, 0.409f);
            }
            MissionAction(panel, "Start level", 0.164f, 0.288f, StartRun, true);
            MissionAction(panel, "Back to map", 0.029f, 0.143f, ShowMap);
        }

        private void ShowMissionPausePanel()
        {
            var panel = BeginMissionPlayPanel("Paused");
            MissionText(panel, "Level Name", LevelNames[levelIndex], 32, 0.661f, 0.754f);
            MissionText(panel, "Current Progress", $"{score} / {MissionRunTarget} dodged", 32, 0.565f, 0.655f);
            if (missionBonusTier > 0)
                MissionText(panel, "Saved Stars", missionHudSavedStars.text, 24, 0.49f, 0.56f);
            MissionAction(panel, "Resume", 0.345f, 0.482f, Resume, true);
            MissionAction(panel, "Restart level", 0.196f, 0.325f, () => ConfirmMissionLeave(true));
            MissionAction(panel, "Back to map", 0.047f, 0.174f, () => ConfirmMissionLeave(false));
        }

        private void ConfirmMissionLeave(bool restart)
        {
            UnityAction action = restart ? StartRun : ShowMap;
            if (score == 0 && gemsCollected == 0 && checkpointsCollected == 0)
            {
                action.Invoke();
                return;
            }
            var panel = BeginMissionPlayPanel(restart ? "Restart this level?" : "Leave this attempt?");
            MissionText(panel, "Leave Note", missionBonusTier > 0
                ? "Stars already earned stay saved. Your current attempt will end."
                : "Your current attempt will end. Previously earned stars stay saved.", 31, 0.465f, 0.734f);
            MissionAction(panel, "Keep paused", 0.253f, 0.396f, ShowMissionPausePanel, true);
            MissionAction(panel, restart ? "Restart level" : "Leave for map", 0.084f, 0.225f, action);
        }

        private void ShowMissionBonusPanel(int stars)
        {
            var panel = BeginMissionPlayPanel(stars == 1 ? "Level goal reached" : "2 stars reached");
            MissionStars(panel, stars, 0.613f, 0.756f);
            string saved = stars == 1 ? "1 star saved" : $"{stars} stars saved";
            MissionText(panel, "Stars Banked", saved, 31, 0.535f, 0.608f);
            MissionText(panel, "Next Target", $"Reach {StarThreshold(levelIndex, stars + 1)} dodges for {stars + 1} stars.",
                29, 0.436f, 0.532f);
            MissionAction(panel, "Finish level", 0.292f, 0.417f, () => FinishPerformanceLevel(stars), true);
            MissionAction(panel, $"Continue for {stars + 1} stars", 0.157f, 0.276f, ContinueBonusRun);
            MissionAction(panel, "Back to map", 0.026f, 0.139f, ShowMap);
        }

        private void ShowMissionResult(int stars)
        {
            bool cleared = stars > 0;
            int world = levelIndex / LevelsPerWorld;
            bool worldClear = cleared && (levelIndex + 1) % LevelsPerWorld == 0;
            bool hasNext = levelIndex + 1 < levels.Length;
            bool newWorld = worldClear && hasNext && missionBestAtStart == 0;
            var panel = BeginMissionPlayPanel(worldClear ? WorldNames[world] + " complete" :
                cleared ? "Level complete" : "Attempt ended");
            MissionStars(panel, stars, 0.616f, 0.754f);
            MissionText(panel, "Result Progress", $"{score} dodged  ·  Best {BestStars(levelIndex)} / 3 stars", 29, 0.530f, 0.610f);

            if (newWorld)
            {
                var badge = MakeMenuSurface(panel, "World Unlocked", MissionCardInk);
                AnchorMenuElement(badge.rectTransform, new Vector2(0.09f, 0.357f), new Vector2(0.91f, 0.516f));
                MakeMenuLabel(badge.rectTransform, "New World", WorldNames[world + 1] + " unlocked!", 35,
                    MapWorldColors[world + 1].Accent, new Vector2(0.06f, 0.07f), new Vector2(0.94f, 0.93f));
            }
            else if (!cleared)
                MissionText(panel, "Clear Goal", $"Dodge {levels[levelIndex].target} to clear this level.", 29, 0.356f, 0.513f);
            else if (!IsPerformanceStarWorld)
            {
                MissionRow(panel, "Gems collected", $"{gemsCollected} / {GemGoal}", MissionGemArt, 0.429f, 0.521f);
                MissionRow(panel, "Checkpoint rings", $"{checkpointsCollected} / {CheckpointGoal}", MissionCheckpointArt, 0.331f, 0.423f);
            }
            else
                MissionText(panel, "Result Stars", stars == 1 ? "1 star earned" : $"{stars} stars earned", 29, 0.362f, 0.515f);

            if (cleared && hasNext)
            {
                MissionAction(panel, "Next level", 0.190f, 0.316f, NextLevel, true);
                MissionAction(panel, "Replay", 0.038f, 0.168f, StartRun, left: 0.09f, right: 0.48f);
                MissionAction(panel, "Back to map", 0.038f, 0.168f, ShowMap, left: 0.52f, right: 0.91f);
            }
            else if (cleared)
            {
                MissionAction(panel, "Back to map", 0.190f, 0.316f, ShowMap, true);
                MissionAction(panel, "Replay", 0.038f, 0.168f, StartRun);
            }
            else
            {
                MissionAction(panel, "Try again", 0.190f, 0.316f, StartRun, true);
                if (IsPerformanceStarWorld && hasNext && IsUnlocked(levelIndex + 1))
                {
                    MissionAction(panel, "Next level", 0.038f, 0.168f, NextLevel, left: 0.09f, right: 0.48f);
                    MissionAction(panel, "Back to map", 0.038f, 0.168f, ShowMap, left: 0.52f, right: 0.91f);
                }
                else
                    MissionAction(panel, "Back to map", 0.038f, 0.168f, ShowMap);
            }
        }
    }
}
