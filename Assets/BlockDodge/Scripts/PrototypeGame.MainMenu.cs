using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        [SerializeField] private Texture2D mainMenuJungle;
        [SerializeField] private Texture2D mainMenuLogoArt;
        [SerializeField] private Rect mainMenuLogoRegion = new Rect(0, 0, 1, 1);
        [SerializeField] private Texture2D mainMenuPigArt;
        [SerializeField] private Rect mainMenuPigRegion = new Rect(0, 0, 0.5f, 1);
        [SerializeField] private Rect mainMenuPigBlinkRegion;
        [SerializeField] private Texture2D mainMenuIconAtlas;
        [SerializeField] private Rect[] mainMenuIconRegions;

        private enum MenuIcon { Map, Infinity, Paw, Gear, Star, Gem }
        private enum MenuCardStyle { Gold, Teal, Navy }

        private sealed class MenuCard
        {
            public RectTransform Rect;
            public RectTransform Face;
            public CanvasGroup Group;
            public UnityEngine.UI.Image Border;
            public Color RestBorder;
            public float HoverProgress;
            public bool Hovered;
            public bool Pressed;
            public RectTransform Portrait;
            public Vector2 PortraitRestPosition;
            public bool AnimatePortrait;
        }

        private sealed class MenuToggle
        {
            public TextMeshProUGUI Status;
            public RectTransform Knob;
            public System.Func<bool> IsOn;
            public UnityEngine.UI.Image Track;
            public float Position;
        }

        private static readonly Color MenuNight = new Color32(9, 23, 46, 255);
        private static readonly Color MenuCream = new Color32(255, 241, 201, 255);
        private static readonly Color MenuInk = new Color32(16, 34, 56, 255);
        private static readonly Color MenuGold = new Color32(255, 194, 35, 255);
        private const float MenuGroundY = 0.53f;
        private const float MenuEntranceSeconds = 0.18f;
        private const float MenuHoverSeconds = 0.15f;
        private const float MenuHoverLift = 3.6f;
        private const float MenuHoverScale = 0.018f;
        private static readonly float[] MenuCardDelays = { 0f, 0.045f, 0.09f, 0.09f, 0.13f };
        private static readonly Vector2[] MenuFireflyOrigins =
        {
            new Vector2(0.15f, 0.69f), new Vector2(0.83f, 0.66f),
            new Vector2(0.24f, 0.56f), new Vector2(0.90f, 0.55f)
        };
        private static readonly Vector2[] NeonStarOrigins =
        {
            new Vector2(0.12f, 0.76f), new Vector2(0.86f, 0.73f), new Vector2(0.20f, 0.48f),
            new Vector2(0.83f, 0.43f), new Vector2(0.14f, 0.23f), new Vector2(0.88f, 0.20f)
        };

        private readonly MenuCard[] menuCards = new MenuCard[5];
        private readonly List<MenuCard> pageCards = new List<MenuCard>();
        private readonly List<MenuToggle> pageToggles = new List<MenuToggle>();
        private readonly UnityEngine.UI.RawImage[] neonStars = new UnityEngine.UI.RawImage[NeonStarOrigins.Length];
        private UnityEngine.UI.RawImage neonVoidBackground;
        private readonly UnityEngine.UI.RawImage[] menuFireflies = new UnityEngine.UI.RawImage[MenuFireflyOrigins.Length];
        private CanvasGroup mainMenuContent;
        private UnityEngine.UI.RawImage mainMenuBackground;
        private RectTransform mainMenuTitle;
        private UnityEngine.UI.RawImage mainMenuMascot;
        private RectTransform mainMenuStars;
        private RectTransform mainMenuGems;
        private Texture2D menuCardTexture;
        private Texture2D menuFireflyTexture;
        private Sprite menuCardSprite;
        private Vector2 mascotRestPosition;
        private float mainMenuAge;
        private bool menuWelcomePlayed;

        private void BuildMainMenu(RectTransform parent)
        {
            if (menuCardSprite == null) CreateMainMenuDecoration();
            mainMenuBackground = MakeMenuArt(parent, "Jungle at Dusk Background", mainMenuJungle, new Rect(0, 0, 1, 1), Color.white);
            var content = new GameObject("Main Menu Content", typeof(RectTransform), typeof(CanvasGroup));
            content.transform.SetParent(parent, false);
            var layout = (RectTransform)content.transform;
            AnchorMenuElement(layout, Vector2.zero, Vector2.one);
            mainMenuContent = content.GetComponent<CanvasGroup>();
            mainMenuContent.alpha = 0f;
            mainMenuAge = 0f;
            for (int i = 0; i < menuFireflies.Length; i++)
                menuFireflies[i] = MakeMenuArt(layout, "Firefly " + (i + 1), menuFireflyTexture, new Rect(0, 0, 1, 1), MenuGold);

            if (mainMenuLogoArt != null)
                mainMenuTitle = MakeMenuArt(layout, "MainTitle", mainMenuLogoArt, mainMenuLogoRegion, Color.white).rectTransform;
            else
                mainMenuTitle = MakeText(layout, "MainTitle", "BLOCK DODGE", 64, Vector2.zero, Vector2.one).rectTransform;
            mainMenuStars = MakeMenuCounter(layout, "Mission Stars", MenuIcon.Star, TotalStars + " / " + levels.Length * 3);
            mainMenuGems = MakeMenuCounter(layout, "Gem Balance", MenuIcon.Gem, cosmeticGems.ToString());
            mainMenuMascot = MakeMenuArt(layout, "Pig Mascot", mainMenuPigArt, mainMenuPigRegion, Color.white);

            menuCards[0] = MakeMenuCard(layout, "MissionButton", "Mission", "Choose a level", MenuIcon.Map, MenuCardStyle.Gold, StartMission);
            menuCards[1] = MakeMenuCard(layout, "EndlessButton", "Endless Run", "Choose a difficulty", MenuIcon.Infinity, MenuCardStyle.Teal, ShowEndlessDifficulty);
            menuCards[2] = MakeMenuCard(layout, "InventoryButton", "Inventory", null, MenuIcon.Paw, MenuCardStyle.Navy, ShowInventory);
            menuCards[3] = MakeMenuCard(layout, "SettingsButton", "Settings", null, MenuIcon.Gear, MenuCardStyle.Navy, ShowSettings);
            menuCards[4] = MakeMenuCard(layout, "ExitButton", "Exit", null, null, MenuCardStyle.Navy, ExitGame);
            LayoutMainMenu();
        }

        private void LayoutMainMenu()
        {
            Canvas.ForceUpdateCanvases();
            var layout = (RectTransform)mainMenuContent.transform;
            float height = layout.rect.height;
            float width = Mathf.Min(layout.rect.width * 0.89f, height * 0.76f, 690f);
            if (height <= 0f || width <= 0f) return;

            LayoutMainMenuBackground();
            float gap = Mathf.Clamp(height * 0.015f, 10f, 22f);
            float bottom = Mathf.Clamp(height * 0.039f, 16f, 46f);
            float exitHeight = Mathf.Clamp(height * 0.063f, 60f, 84f);
            float utilityHeight = Mathf.Clamp(height * 0.078f, 69f, 110f);
            float modeHeight = Mathf.Clamp(height * 0.122f, 94f, 159f);
            float actionHeight = bottom + exitHeight + utilityHeight + modeHeight * 2f + gap * 3.65f;
            float compactScale = Mathf.Min(1f, height * 0.64f / actionHeight);
            gap *= compactScale;
            bottom *= compactScale;
            exitHeight *= compactScale;
            utilityHeight *= compactScale;
            modeHeight *= compactScale;

            PlaceMenuElement(menuCards[4].Rect, 0f, bottom + exitHeight * 0.5f, width * 0.66f, exitHeight);
            float row = bottom + exitHeight + gap * 1.65f;
            float halfWidth = (width - gap) * 0.5f;
            float split = (halfWidth + gap) * 0.5f;
            PlaceMenuElement(menuCards[2].Rect, -split, row + utilityHeight * 0.5f, halfWidth, utilityHeight);
            PlaceMenuElement(menuCards[3].Rect, split, row + utilityHeight * 0.5f, halfWidth, utilityHeight);
            row += utilityHeight + gap;
            PlaceMenuElement(menuCards[1].Rect, 0f, row + modeHeight * 0.5f, width, modeHeight);
            row += modeHeight + gap;
            PlaceMenuElement(menuCards[0].Rect, 0f, row + modeHeight * 0.5f, width, modeHeight);
            float actionsTop = row + modeHeight;

            float logoWidth = width * 0.69f;
            float logoAspect = MenuArtAspect(mainMenuLogoArt, mainMenuLogoRegion, 2.25f);
            float logoHeight = Mathf.Min(height * 0.177f, logoWidth / logoAspect);
            float logoTop = height * 0.925f;
            PlaceMenuElement(mainMenuTitle, 0f, logoTop - logoHeight * 0.5f, logoHeight * logoAspect, logoHeight);
            float chipHeight = Mathf.Clamp(height * 0.046f, 32f, 60f);
            float chipY = logoTop - logoHeight - gap - chipHeight * 0.5f;
            float chipWidth = width * 0.32f;
            float gemWidth = width * 0.22f;
            PlaceMenuElement(mainMenuStars, -(gemWidth + gap) * 0.5f, chipY, chipWidth, chipHeight);
            PlaceMenuElement(mainMenuGems, (chipWidth + gap) * 0.5f, chipY, gemWidth, chipHeight);

            float ground = (MenuGroundY * Screen.height - lastSafeArea.yMin) / Mathf.Max(1f, lastSafeArea.height) * height;
            float feet = Mathf.Max(ground, actionsTop + gap * 0.75f);
            float pigAspect = MenuArtAspect(mainMenuPigArt, mainMenuPigRegion, 1f);
            float pigHeight = Mathf.Min(height * 0.163f, width * 0.34f / pigAspect, chipY - chipHeight * 0.5f - gap * 0.85f - feet);
            bool showPig = mainMenuPigArt != null && pigHeight >= 30f;
            mainMenuMascot.gameObject.SetActive(showPig);
            if (showPig)
            {
                PlaceMenuElement(mainMenuMascot.rectTransform, 0f, feet + pigHeight * 0.5f, pigHeight * pigAspect, pigHeight);
                mascotRestPosition = mainMenuMascot.rectTransform.anchoredPosition;
            }
            float glowSize = Mathf.Clamp(width * 0.043f, 12f, 30f);
            foreach (var glow in menuFireflies) glow.rectTransform.sizeDelta = Vector2.one * glowSize;
        }

        private void LayoutMainMenuBackground()
        {
            if (Screen.width <= 0 || Screen.height <= 0 || lastSafeArea.width <= 0f || lastSafeArea.height <= 0f) return;
            AnchorMenuElement(mainMenuBackground.rectTransform,
                new Vector2(-lastSafeArea.xMin / lastSafeArea.width, -lastSafeArea.yMin / lastSafeArea.height),
                new Vector2((Screen.width - lastSafeArea.xMin) / lastSafeArea.width, (Screen.height - lastSafeArea.yMin) / lastSafeArea.height));
            if (mainMenuJungle == null) return;

            float screenAspect = (float)Screen.width / Screen.height;
            float artAspect = (float)mainMenuJungle.width / mainMenuJungle.height;
            float visibleWidth = Mathf.Min(1f, screenAspect / artAspect);
            float visibleHeight = Mathf.Min(1f, artAspect / screenAspect);
            mainMenuBackground.uvRect = new Rect((1f - visibleWidth) * 0.5f, (1f - visibleHeight) * MenuGroundY, visibleWidth, visibleHeight);
        }

        private RectTransform MakeMenuCounter(RectTransform parent, string name, MenuIcon icon, string value)
        {
            var outline = MakeMenuSurface(parent, name, new Color32(45, 117, 122, 255));
            var panel = MakeMenuSurface(outline.rectTransform, "Counter Surface", new Color32(12, 47, 61, 255));
            InsetMenuElement(panel.rectTransform, 2f);
            AddMenuIcon(outline.rectTransform, icon, MenuGold, new Vector2(0.08f, 0.15f), new Vector2(0.36f, 0.85f));
            MakeMenuLabel(outline.rectTransform, "Value", value, 34, MenuCream, new Vector2(0.38f, 0.08f), new Vector2(0.90f, 0.92f));
            return outline.rectTransform;
        }

        private MenuCard MakeMenuCard(RectTransform parent, string name, string label, string detail, MenuIcon? icon,
            MenuCardStyle style, UnityAction action)
        {
            var frameColor = new Color32(63, 89, 130, 255);
            var surfaceColor = new Color32(24, 53, 87, 255);
            Color labelColor = MenuCream;
            if (style == MenuCardStyle.Gold)
            {
                frameColor = new Color32(255, 218, 112, 255);
                surfaceColor = new Color32(255, 185, 26, 255);
                labelColor = MenuInk;
            }
            else if (style == MenuCardStyle.Teal)
            {
                frameColor = new Color32(98, 229, 200, 255);
                surfaceColor = new Color32(9, 83, 93, 255);
            }

            var hitArea = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            hitArea.transform.SetParent(parent, false);
            var hitGraphic = hitArea.GetComponent<UnityEngine.UI.Image>();
            hitGraphic.color = Color.clear;
            hitGraphic.raycastTarget = true;
            hitGraphic.canvasRenderer.cullTransparentMesh = false;

            var frame = MakeMenuSurface(hitGraphic.rectTransform, "Animated Card", frameColor);
            AnchorMenuElement(frame.rectTransform, Vector2.zero, Vector2.one);
            frame.rectTransform.offsetMin = new Vector2(7f, 6f);
            frame.rectTransform.offsetMax = new Vector2(-7f, -6f);
            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            var card = new MenuCard
            {
                Rect = hitGraphic.rectTransform,
                Face = frame.rectTransform,
                Group = group,
                Border = frame,
                RestBorder = frameColor
            };
            var button = hitArea.GetComponent<UnityEngine.UI.Button>();
            button.targetGraphic = frame;
            var colors = button.colors;
            colors.highlightedColor = new Color(0.97f, 0.99f, 1f);
            colors.pressedColor = new Color(0.87f, 0.90f, 0.94f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                PlayGameplaySound(GameplaySound.MenuTap);
                action.Invoke();
            });
            var panel = MakeMenuSurface(card.Face, "Button Surface", surfaceColor);
            InsetMenuElement(panel.rectTransform, detail != null ? 3.5f : 2.5f);

            if (detail != null)
            {
                AddMenuIcon(card.Face, icon.Value, labelColor, new Vector2(0.064f, 0.26f), new Vector2(0.24f, 0.74f));
                MakeMenuLabel(card.Face, "Label", label, 56, labelColor, new Vector2(0.30f, 0.45f), new Vector2(0.86f, 0.85f), true);
                MakeMenuLabel(card.Face, "Description", detail, 32, labelColor, new Vector2(0.30f, 0.16f), new Vector2(0.87f, 0.48f), true);
                MakeMenuLabel(card.Face, "Chevron", "›", 70, labelColor, new Vector2(0.87f, 0.19f), new Vector2(0.96f, 0.81f));
            }
            else if (icon.HasValue)
            {
                AddMenuIcon(card.Face, icon.Value, labelColor, new Vector2(0.075f, 0.21f), new Vector2(0.28f, 0.79f));
                MakeMenuLabel(card.Face, "Label", label, 36, labelColor, new Vector2(0.32f, 0.10f), new Vector2(0.94f, 0.90f), true);
            }
            else
            {
                MakeMenuLabel(card.Face, "Label", label, 36, labelColor, new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.90f));
            }

            var pointer = button.gameObject.AddComponent<EventTrigger>();
            AddMenuPointerEvent(pointer, EventTriggerType.PointerEnter, data => card.Hovered = IsMenuHoverPointer(data));
            AddMenuPointerEvent(pointer, EventTriggerType.PointerDown, _ => card.Pressed = true);
            AddMenuPointerEvent(pointer, EventTriggerType.PointerUp, _ => card.Pressed = false);
            AddMenuPointerEvent(pointer, EventTriggerType.PointerExit, _ =>
            {
                card.Hovered = false;
                card.Pressed = false;
            });
            return card;
        }

        private void AddMenuIcon(RectTransform parent, MenuIcon icon, Color color, Vector2 min, Vector2 max)
        {
            int index = (int)icon;
            if (mainMenuIconAtlas == null || mainMenuIconRegions == null || index >= mainMenuIconRegions.Length) return;
            var slot = new GameObject(icon + " Icon Slot", typeof(RectTransform)).GetComponent<RectTransform>();
            slot.SetParent(parent, false);
            AnchorMenuElement(slot, min, max);
            var graphic = MakeMenuArt(slot, icon + " Icon", mainMenuIconAtlas, mainMenuIconRegions[index], color);
            var fit = graphic.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();
            fit.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = MenuArtAspect(mainMenuIconAtlas, mainMenuIconRegions[index], 1f);
        }

        private void AnimateMainMenu()
        {
            if (mainMenuContent == null) return;
            float step = Time.unscaledDeltaTime;
            mainMenuAge += step;
            mainMenuContent.alpha = Mathf.MoveTowards(mainMenuContent.alpha, 1f, step / MenuEntranceSeconds);
            for (int i = 0; i < menuCards.Length; i++)
            {
                MenuCard card = menuCards[i];
                if (card == null || card.Rect == null) continue;
                float reveal = Mathf.SmoothStep(0f, 1f, (mainMenuAge - MenuCardDelays[i]) / MenuEntranceSeconds);
                card.Group.alpha = reveal;
                card.HoverProgress = Mathf.MoveTowards(card.HoverProgress, card.Hovered ? 1f : 0f, step / MenuHoverSeconds);
                float hover = Mathf.SmoothStep(0f, 1f, card.HoverProgress) * reveal;
                card.Face.anchoredPosition = Vector2.up * (MenuHoverLift * hover - 6f * (1f - reveal));
                card.Border.color = Color.Lerp(card.RestBorder, Color.white, 0.22f * hover);
                float targetScale = card.Pressed ? 0.979f : 1f + MenuHoverScale * hover;
                float scale = Mathf.MoveTowards(card.Face.localScale.x, targetScale, 0.40f * step);
                card.Face.localScale = new Vector3(scale, scale, 1f);
            }

            float idleTime = Mathf.Repeat(mainMenuAge, 5.2f);
            float phase = idleTime * (2f * Mathf.PI / 5.2f);
            if (mainMenuMascot != null && mainMenuMascot.gameObject.activeSelf)
            {
                mainMenuMascot.rectTransform.anchoredPosition = mascotRestPosition + Vector2.up * (2.6f * (1f - Mathf.Cos(phase)));
                bool blinking = idleTime >= 2.35f && idleTime < 2.48f && mainMenuPigBlinkRegion.width > 0f;
                mainMenuMascot.uvRect = blinking ? mainMenuPigBlinkRegion : mainMenuPigRegion;
            }
            for (int i = 0; i < menuFireflies.Length; i++)
            {
                float offset = phase + i * 1.63f;
                var glow = menuFireflies[i];
                Vector2 position = MenuFireflyOrigins[i] + new Vector2(0.018f * Mathf.Sin(offset), 0.020f * Mathf.Cos(offset));
                glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = position;
                glow.rectTransform.anchoredPosition = Vector2.zero;
                glow.color = new Color(1f, 0.78f, 0.26f, 0.55f + 0.11f * Mathf.Cos(offset * 2f));
            }

            if (!menuWelcomePlayed && mainMenuAge >= 0.34f)
            {
                menuWelcomePlayed = true;
                PlayGameplaySound(GameplaySound.MenuWelcome);
            }
        }

        private void BeginThemedSubpage(RectTransform parent, string title)
        {
            ResetSubpage(parent, MenuNight);

            if (mainMenuJungle != null)
            {
                var background = MakeMenuArt(parent, "Subpage Jungle Background", mainMenuJungle, new Rect(0, 0, 1, 1), Color.white);
                AnchorMenuElement(background.rectTransform,
                    new Vector2(-lastSafeArea.xMin / Mathf.Max(1f, lastSafeArea.width), -lastSafeArea.yMin / Mathf.Max(1f, lastSafeArea.height)),
                    new Vector2((Screen.width - lastSafeArea.xMin) / Mathf.Max(1f, lastSafeArea.width), (Screen.height - lastSafeArea.yMin) / Mathf.Max(1f, lastSafeArea.height)));
                float screenAspect = (float)Screen.width / Mathf.Max(1, Screen.height);
                float artAspect = (float)mainMenuJungle.width / mainMenuJungle.height;
                float visibleWidth = Mathf.Min(1f, screenAspect / artAspect);
                float visibleHeight = Mathf.Min(1f, artAspect / screenAspect);
                background.uvRect = new Rect((1f - visibleWidth) * 0.5f, (1f - visibleHeight) * MenuGroundY, visibleWidth, visibleHeight);

                var tint = new GameObject("Subpage Readability Tint", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                tint.transform.SetParent(parent, false);
                AnchorMenuElement(tint.GetComponent<RectTransform>(), background.rectTransform.anchorMin, background.rectTransform.anchorMax);
                tint.GetComponent<RectTransform>().offsetMin = background.rectTransform.offsetMin;
                tint.GetComponent<RectTransform>().offsetMax = background.rectTransform.offsetMax;
                var tintImage = tint.GetComponent<UnityEngine.UI.Image>();
                tintImage.color = new Color(MenuNight.r, MenuNight.g, MenuNight.b, 0.80f);
                tintImage.raycastTarget = false;
            }

            var heading = MakeMenuLabel(parent, title + " Header", title, 56, MenuGold,
                new Vector2(0.06f, 0.89f), new Vector2(0.94f, 0.97f));
            heading.fontSizeMin = 38;
        }

        private void BeginNeonVoidSubpage(RectTransform parent)
        {
            BeginNeonVoidBackdrop(parent);

            var heading = MakeMenuLabel(parent, "Endless Run Header", "ENDLESS RUN", 58, MenuGold,
                new Vector2(0.06f, 0.89f), new Vector2(0.94f, 0.97f));
            heading.fontSizeMin = 40;
        }

        private void BeginNeonVoidBackdrop(RectTransform parent)
        {
            ResetSubpage(parent, new Color32(12, 12, 39, 255));

            Texture2D batPigArt = Resources.Load<Texture2D>("BlockDodge/Endless/NeonVoidBatPig");
            if (batPigArt != null)
            {
                neonVoidBackground = MakeMenuArt(parent, "Neon Void Bat Pig Background", batPigArt,
                    new Rect(0, 0, 1, 1), Color.white);
                AnchorMenuElement(neonVoidBackground.rectTransform,
                    new Vector2(-lastSafeArea.xMin / Mathf.Max(1f, lastSafeArea.width), -lastSafeArea.yMin / Mathf.Max(1f, lastSafeArea.height)),
                    new Vector2((Screen.width - lastSafeArea.xMin) / Mathf.Max(1f, lastSafeArea.width),
                        (Screen.height - lastSafeArea.yMin) / Mathf.Max(1f, lastSafeArea.height)));

                float screenAspect = (float)Screen.width / Mathf.Max(1, Screen.height);
                float artAspect = (float)batPigArt.width / Mathf.Max(1, batPigArt.height);
                float visibleWidth = Mathf.Min(1f, screenAspect / artAspect);
                float visibleHeight = Mathf.Min(1f, artAspect / screenAspect);
                neonVoidBackground.uvRect = new Rect((1f - visibleWidth) * 0.5f,
                    (1f - visibleHeight) * 0.53f, visibleWidth, visibleHeight);
                neonVoidBackground.rectTransform.offsetMin -= Vector2.one * 18f;
                neonVoidBackground.rectTransform.offsetMax += Vector2.one * 18f;

                var tint = new GameObject("Neon Void Readability Tint", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                tint.transform.SetParent(parent, false);
                RectTransform tintRect = tint.GetComponent<RectTransform>();
                AnchorMenuElement(tintRect, neonVoidBackground.rectTransform.anchorMin, neonVoidBackground.rectTransform.anchorMax);
                tintRect.offsetMin = neonVoidBackground.rectTransform.offsetMin;
                tintRect.offsetMax = neonVoidBackground.rectTransform.offsetMax;
                var tintImage = tint.GetComponent<UnityEngine.UI.Image>();
                tintImage.color = new Color32(9, 10, 34, 112);
                tintImage.raycastTarget = false;
            }

            for (int i = 0; i < neonStars.Length; i++)
            {
                var star = MakeMenuArt(parent, "Neon Star " + i, menuFireflyTexture, new Rect(0, 0, 1, 1),
                    new Color(0.82f, 0.86f, 1f, 0.30f));
                neonStars[i] = star;
                star.rectTransform.anchorMin = star.rectTransform.anchorMax = NeonStarOrigins[i];
                star.rectTransform.anchoredPosition = Vector2.zero;
                star.rectTransform.sizeDelta = Vector2.one * (i % 2 == 0 ? 8f : 6f);
            }
        }

        private void ResetSubpage(RectTransform parent, Color background)
        {
            ClearOverlay();
            pageCards.Clear();
            pageToggles.Clear();
            neonVoidBackground = null;
            for (int i = 0; i < neonStars.Length; i++) neonStars[i] = null;
            var rootImage = overlay.GetComponent<UnityEngine.UI.Image>();
            rootImage.color = background;
            rootImage.raycastTarget = false;
            overlay.SetActive(true);
        }

        private MenuCard MakeSubpageCard(RectTransform parent, string name, Vector2 min, Vector2 max,
            Color frameColor, Color surfaceColor, UnityAction action)
        {
            var hitArea = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            hitArea.transform.SetParent(parent, false);
            var hitImage = hitArea.GetComponent<UnityEngine.UI.Image>();
            hitImage.color = Color.clear;
            hitImage.raycastTarget = true;
            hitImage.canvasRenderer.cullTransparentMesh = false;
            var hitRect = hitArea.GetComponent<RectTransform>();
            hitRect.anchorMin = min;
            hitRect.anchorMax = max;
            hitRect.offsetMin = hitRect.offsetMax = Vector2.zero;

            var frame = MakeMenuSurface(hitRect, "Animated Card", frameColor);
            AnchorMenuElement(frame.rectTransform, Vector2.zero, Vector2.one);
            frame.rectTransform.offsetMin = new Vector2(4f, 4f);
            frame.rectTransform.offsetMax = new Vector2(-4f, -4f);
            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = false;
            var card = new MenuCard
            {
                Rect = hitRect,
                Face = frame.rectTransform,
                Group = group,
                Border = frame,
                RestBorder = frameColor
            };
            var button = hitArea.GetComponent<UnityEngine.UI.Button>();
            button.targetGraphic = frame;
            var colors = button.colors;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.88f, 0.92f, 0.97f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                PlayGameplaySound(GameplaySound.MenuTap);
                action.Invoke();
            });
            var surface = MakeMenuSurface(card.Face, "Card Surface", surfaceColor);
            InsetMenuElement(surface.rectTransform, 3f);

            var pointer = hitArea.AddComponent<MenuCardPointerFeedback>();
            pointer.HoverChanged = hovered => card.Hovered = hovered;
            pointer.PressChanged = pressed => card.Pressed = pressed;
            pageCards.Add(card);
            return card;
        }

        private GameObject AddSubpageAction(RectTransform parent, string name, string label, Vector2 min, Vector2 max, UnityAction action)
        {
            var card = MakeSubpageCard(parent, name, min, max, new Color32(255, 194, 35, 255),
                new Color32(35, 133, 106, 255), action);
            MakeMenuLabel(card.Face, "Action Label", label, 31, MenuCream, new Vector2(0.06f, 0.10f), new Vector2(0.94f, 0.90f));
            return card.Rect.gameObject;
        }

        private void MakeSubpageFooter(RectTransform parent, string name, UnityAction action, string label = "BACK TO MENU")
        {
            var card = MakeSubpageCard(parent, name, new Vector2(0.18f, 0.032f), new Vector2(0.82f, 0.108f),
                new Color32(255, 194, 35, 255), new Color32(35, 133, 106, 255), action);
            MakeMenuLabel(card.Face, "Footer Label", label, 29, MenuCream, new Vector2(0.05f, 0.12f), new Vector2(0.95f, 0.88f));
        }

        private void AnimateSubpageFeedback()
        {
            float step = Time.unscaledDeltaTime;
            foreach (MenuCard card in pageCards)
            {
                if (card == null) continue;
                if (card.Face != null && (card.Hovered || card.Pressed || card.HoverProgress > 0f ||
                    !Mathf.Approximately(card.Face.localScale.x, 1f)))
                {
                    card.HoverProgress = Mathf.MoveTowards(card.HoverProgress, card.Hovered ? 1f : 0f, step / MenuHoverSeconds);
                    float hover = Mathf.SmoothStep(0f, 1f, card.HoverProgress);
                    card.Face.anchoredPosition = Vector2.up * (MenuHoverLift * hover);
                    card.Border.color = Color.Lerp(card.RestBorder, Color.white, 0.20f * hover);
                    float targetScale = card.Pressed ? 0.982f : 1f + MenuHoverScale * hover;
                    float scale = Mathf.MoveTowards(card.Face.localScale.x, targetScale, 0.40f * step);
                    card.Face.localScale = new Vector3(scale, scale, 1f);
                }

                if (card.AnimatePortrait && card.Portrait != null)
                {
                    float phase = Time.unscaledTime * 3.1f;
                    card.Portrait.anchoredPosition = card.PortraitRestPosition + Vector2.up * (2.3f * (1f - Mathf.Cos(phase)));
                    float pulse = 1f + 0.018f * (0.5f + 0.5f * Mathf.Sin(phase));
                    card.Portrait.localScale = new Vector3(pulse, pulse, 1f);
                }
            }

            foreach (MenuToggle toggle in pageToggles)
            {
                bool on = toggle.IsOn();
                toggle.Status.text = on ? "ON" : "OFF";
                toggle.Status.color = on ? new Color32(116, 239, 191, 255) : new Color32(189, 199, 207, 255);
                toggle.Track.color = on ? new Color32(29, 132, 117, 255) : new Color32(67, 84, 104, 255);
                toggle.Position = Mathf.MoveTowards(toggle.Position, on ? 1f : 0f, step / 0.16f);
                toggle.Knob.anchoredPosition = new Vector2(Mathf.Lerp(-47f, -17f, Mathf.SmoothStep(0f, 1f, toggle.Position)), 0f);
            }

            for (int i = 0; i < neonStars.Length; i++)
            {
                if (neonStars[i] == null) continue;
                float twinkle = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 1.4f + i * 1.7f);
                neonStars[i].color = new Color(0.82f, 0.86f, 1f, 0.16f + twinkle * 0.12f);
            }

            if (neonVoidBackground != null)
            {
                float time = Time.unscaledTime;
                float sway = Mathf.Sin(time * 0.60f);
                float breathe = Mathf.Sin(time * 0.85f);
                float scale = 1.02f + breathe * 0.01f;
                RectTransform backdrop = neonVoidBackground.rectTransform;
                backdrop.anchoredPosition = new Vector2(sway * 9f, breathe * 7f);
                backdrop.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private TextMeshProUGUI MakeMenuLabel(RectTransform parent, string name, string label, int size, Color color,
            Vector2 min, Vector2 max, bool leftAligned = false)
        {
            var text = MakeText(parent, name, label, size, min, max);
            text.fontStyle = FontStyles.Bold;
            text.color = color;
            if (leftAligned) text.alignment = TextAlignmentOptions.MidlineLeft;
            return text;
        }

        private static bool IsMenuHoverPointer(BaseEventData data)
        {
            if (data is ExtendedPointerEventData extended) return extended.pointerType == UIPointerType.MouseOrPen;
            return data is PointerEventData pointer && pointer.pointerId < 0;
        }

        private static void AddMenuPointerEvent(EventTrigger trigger, EventTriggerType type, UnityAction<BaseEventData> response)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(response);
            trigger.triggers.Add(entry);
        }

        private UnityEngine.UI.Image MakeMenuSurface(RectTransform parent, string name, Color color)
        {
            var element = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
            element.transform.SetParent(parent, false);
            var image = element.GetComponent<UnityEngine.UI.Image>();
            image.sprite = menuCardSprite;
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static UnityEngine.UI.RawImage MakeMenuArt(RectTransform parent, string name, Texture2D texture, Rect region, Color color)
        {
            var element = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.RawImage));
            element.transform.SetParent(parent, false);
            var image = element.GetComponent<UnityEngine.UI.RawImage>();
            image.texture = texture;
            image.uvRect = region;
            image.color = texture == null ? MenuNight : color;
            image.raycastTarget = false;
            return image;
        }

        private static float MenuArtAspect(Texture2D texture, Rect region, float fallback)
        {
            return texture != null && region.width > 0f && region.height > 0f
                ? texture.width * region.width / (texture.height * region.height)
                : fallback;
        }

        private static void PlaceMenuElement(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        private static void AnchorMenuElement(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void InsetMenuElement(RectTransform rect, float inset)
        {
            AnchorMenuElement(rect, Vector2.zero, Vector2.one);
            rect.offsetMin = Vector2.one * inset;
            rect.offsetMax = Vector2.one * -inset;
        }

        private void CreateMainMenuDecoration()
        {
            const int size = 64;
            const int radius = 19;
            menuCardTexture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs(x - 31.5f) - (32f - radius));
                float dy = Mathf.Max(0f, Mathf.Abs(y - 31.5f) - (32f - radius));
                float alpha = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                float value = Mathf.Lerp(0.77f, 1f, y / (size - 1f));
                pixels[y * size + x] = new Color(value, value, value, alpha);
            }
            menuCardTexture.SetPixels(pixels);
            menuCardTexture.Apply();
            menuCardSprite = Sprite.Create(menuCardTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f,
                0, SpriteMeshType.FullRect, Vector4.one * (radius + 1));

            const int glowSize = 24;
            menuFireflyTexture = new Texture2D(glowSize, glowSize, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var glowPixels = new Color[glowSize * glowSize];
            for (int y = 0; y < glowSize; y++)
            for (int x = 0; x < glowSize; x++)
            {
                float distance = new Vector2(x - 11.5f, y - 11.5f).magnitude / 11.5f;
                float halo = Mathf.Clamp01(1f - distance);
                float alpha = Mathf.Clamp01(halo * halo * 0.72f + Mathf.Clamp01(1f - distance * 4f));
                glowPixels[y * glowSize + x] = new Color(1f, 1f, 1f, alpha);
            }
            menuFireflyTexture.SetPixels(glowPixels);
            menuFireflyTexture.Apply();
        }

        private void ReleaseMainMenuDecoration()
        {
            if (menuCardSprite != null) Destroy(menuCardSprite);
            if (menuCardTexture != null) Destroy(menuCardTexture);
            if (menuFireflyTexture != null) Destroy(menuFireflyTexture);
        }
    }
}
