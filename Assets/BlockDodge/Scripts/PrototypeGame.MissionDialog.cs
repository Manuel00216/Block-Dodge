using UnityEngine;
using UnityEngine.EventSystems;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private CanvasGroup missionLockedDialog;
        private RectTransform missionLockedPanel;
        private GameObject missionMapSelection;
        private float missionLockedDialogAge;

        private void ShowMissionLockedLevel(int level)
        {
            if (missionLockedDialog != null || missionMapScroll == null || missionMapControls == null) return;
            missionMapScroll.JumpTo(missionMapScroll.verticalNormalizedPosition, false);
            var events = EventSystem.current;
            missionMapSelection = events == null ? null : events.currentSelectedGameObject;
            missionMapControls.interactable = false;
            missionMapControls.blocksRaycasts = false;

            int world = level / LevelsPerWorld;
            var palette = MapWorldColors[world];
            var scrim = new GameObject("Locked Level Dialog", typeof(RectTransform), typeof(CanvasRenderer),
                typeof(UnityEngine.UI.Image), typeof(CanvasGroup));
            scrim.transform.SetParent(overlay.transform, false);
            var scrimRect = scrim.GetComponent<RectTransform>();
            AnchorMenuElement(scrimRect, Vector2.zero, Vector2.one);
            scrim.GetComponent<UnityEngine.UI.Image>().color = new Color32(6, 13, 23, 179);
            missionLockedDialog = scrim.GetComponent<CanvasGroup>();
            missionLockedDialogAge = 0f;
            missionLockedDialog.alpha = 0f;

            var frame = MakeMenuSurface(scrimRect, "Locked Level Panel", palette.Accent);
            missionLockedPanel = frame.rectTransform;
            AnchorMenuElement(missionLockedPanel, new Vector2(0.08f, 0.265f), new Vector2(0.92f, 0.735f));
            missionLockedPanel.anchoredPosition = Vector2.down * 24f;
            var panel = MakeMenuSurface(missionLockedPanel, "Panel Surface", palette.Panel);
            InsetMenuElement(panel.rectTransform, 4f);

            var lockBadge = MakeMenuSurface(missionLockedPanel, "Padlock Badge", MapInk);
            AnchorMenuElement(lockBadge.rectTransform, new Vector2(0.415f, 0.835f), new Vector2(0.585f, 0.963f));
            var lockIcon = AddMapGraphic<MissionMapPadlock>(lockBadge.rectTransform, "Padlock");
            AnchorMenuElement(lockIcon.rectTransform, new Vector2(0.23f, 0.17f), new Vector2(0.77f, 0.83f));
            lockIcon.color = palette.Accent;

            MakeMenuLabel(missionLockedPanel, "World and Level", $"{WorldNames[world]}  ·  Level {level + 1}", 27, palette.Accent,
                new Vector2(0.08f, 0.752f), new Vector2(0.92f, 0.832f));
            MakeMenuLabel(missionLockedPanel, "Level Title", LevelNames[level], 48, MenuCream,
                new Vector2(0.07f, 0.615f), new Vector2(0.93f, 0.752f));
            string requirement = !IsWorldUnlocked(world)
                ? $"Clear {WorldNames[world - 1]} level {world * LevelsPerWorld} to open {WorldNames[world]}."
                : $"Earn 1 star on level {level} to unlock.";
            MakeText(missionLockedPanel, "Unlock Requirement", requirement, 31,
                new Vector2(0.10f, 0.438f), new Vector2(0.90f, 0.595f)).color = MenuCream;

            int next = NextMissionLevel();
            var jump = MakeSubpageCard(missionLockedPanel, "Go To Playable Level",
                new Vector2(0.13f, 0.247f), new Vector2(0.87f, 0.400f),
                MenuGold, new Color32(33, 111, 91, 255), () =>
                {
                    CloseMissionLockedLevel();
                    missionMapScroll.JumpTo(MissionLevelPosition(next), true);
                });
            MakeMenuLabel(jump.Face, "Jump Label", $"GO TO LEVEL {next + 1}", 31, MenuCream,
                new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));

            var back = MakeSubpageCard(missionLockedPanel, "Back To Map",
                new Vector2(0.19f, 0.067f), new Vector2(0.81f, 0.220f),
                palette.Accent, MapInk, CloseMissionLockedLevel);
            MakeMenuLabel(back.Face, "Back Label", "BACK TO MAP", 28, MenuCream,
                new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));
            events?.SetSelectedGameObject(back.Rect.gameObject);
        }

        private void CloseMissionLockedLevel()
        {
            if (missionLockedDialog == null) return;
            GameObject dialog = missionLockedDialog.gameObject;
            pageCards.RemoveAll(card => card.Rect != null && card.Rect.IsChildOf(dialog.transform));
            dialog.SetActive(false);
            Destroy(dialog);
            missionLockedDialog = null;
            missionLockedPanel = null;
            missionMapControls.interactable = true;
            missionMapControls.blocksRaycasts = true;
            EventSystem.current?.SetSelectedGameObject(missionMapSelection);
            missionMapSelection = null;
        }

        private void AnimateMissionLockedLevel()
        {
            const float duration = 0.19f;
            if (missionLockedDialog == null || missionLockedDialogAge >= duration) return;
            missionLockedDialogAge += Time.unscaledDeltaTime;
            float ease = Mathf.SmoothStep(0f, 1f, missionLockedDialogAge / duration);
            missionLockedDialog.alpha = ease;
            missionLockedPanel.anchoredPosition = Vector2.down * (24f * (1f - ease));
        }
    }
}
