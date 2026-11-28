using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private const float MapWorldHeight = 1920f;
        private const float MapCrossingHeight = 420f;
        private const float MapWorldStride = MapWorldHeight + MapCrossingHeight;
        private const float CrossingArtEdge = 0.20f;
        private const float WorldBlendHeight = 0.13f;
        private const float FirstMapNode = 0.184f;
        private const float LastMapNode = 0.917f;
        private static readonly Color32 MapInk = new Color32(12, 24, 32, 255);
        private static readonly (Color32 Accent, Color32 Panel)[] MapWorldColors =
        {
            (new Color32(124, 226, 120, 255), new Color32(17, 54, 42, 255)),
            (new Color32(132, 222, 255, 255), new Color32(19, 48, 72, 255)),
            (new Color32(255, 195, 106, 255), new Color32(73, 41, 28, 255)),
            (new Color32(255, 126, 89, 255), new Color32(60, 30, 43, 255))
        };

        private MissionMapScrollRect missionMapScroll;
        private CanvasGroup missionMapControls;
        private readonly MenuCard[] missionMapTabs = new MenuCard[WorldNames.Length];

        private void ShowMap()
        {
            // From the main menu, start with the next available level. From a run, return to its node.
            int focus = state == State.MainMenu ? NextMissionLevel() : levelIndex;
            RenderMap(focus);
        }

        private int NextMissionLevel()
        {
            for (int index = 0; index < levels.Length; index++)
                if (BestStars(index) == 0) return index;
            return levels.Length - 1;
        }

        private void SelectWorld(int world)
        {
            if (world < 0 || world >= WorldNames.Length || missionMapScroll == null) return;
            missionMapScroll.JumpTo(MapScrollPosition(WorldMapBottom(world)), true);
        }

        private float MapScrollPosition(float bottom)
        {
            float extent = missionMapScroll.content.rect.height - missionMapScroll.viewport.rect.height;
            return extent > 0f ? Mathf.Clamp01(bottom / extent) : 0f;
        }

        private void RenderMap(int focus)
        {
            endlessMode = false;
            Time.timeScale = 1f;
            state = State.Map;
            ClearRunObjects();
            if (menuCardSprite == null) CreateMainMenuDecoration();
            var overlayRoot = overlay.GetComponent<RectTransform>();
            ResetSubpage(overlayRoot, MapInk);
            var mapControls = new GameObject("Mission Map Controls", typeof(RectTransform), typeof(CanvasGroup));
            mapControls.transform.SetParent(overlayRoot, false);
            var root = mapControls.GetComponent<RectTransform>();
            AnchorMenuElement(root, Vector2.zero, Vector2.one);
            missionMapControls = mapControls.GetComponent<CanvasGroup>();

            MakeMenuLabel(root, "Mission Map Title", "MISSION MAP", 52, MenuGold,
                new Vector2(0.05f, 0.935f), new Vector2(0.95f, 0.992f));
            MakeText(root, "Mission Map Progress", $"{TotalStars} / {levels.Length * 3} stars   ·   Scroll to explore", 27,
                new Vector2(0.04f, 0.878f), new Vector2(0.96f, 0.935f)).color = MenuCream;

            for (int world = 0; world < WorldNames.Length; world++)
            {
                int destination = world;
                var palette = MapWorldColors[world];
                float x = 0.02f + world * 0.24f;
                bool unlocked = IsWorldUnlocked(world);
                var card = MakeSubpageCard(root, WorldNames[world] + "World",
                    new Vector2(x, 0.804f), new Vector2(x + 0.24f, 0.879f),
                    palette.Accent, palette.Panel, () => SelectWorld(destination));
                missionMapTabs[world] = card;
                MakeMenuLabel(card.Face, "World Name", WorldNames[world], 26, MenuCream,
                    new Vector2(0.05f, unlocked ? 0.10f : 0.40f), new Vector2(0.95f, 0.90f));
                if (!unlocked)
                    MakeText(card.Face, "World Lock Status", "Locked", 17, new Vector2(0.05f, 0.07f), new Vector2(0.95f, 0.40f)).color = MenuCream;
            }

            var scrollObject = new GameObject("Mission Journey", typeof(RectTransform), typeof(MissionMapScrollRect));
            scrollObject.transform.SetParent(root, false);
            var scrollRect = scrollObject.GetComponent<RectTransform>();
            AnchorMenuElement(scrollRect, new Vector2(0f, 0.115f), new Vector2(1f, 0.800f));

            var viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.RectMask2D));
            viewportObject.transform.SetParent(scrollRect, false);
            var viewport = viewportObject.GetComponent<RectTransform>();
            AnchorMenuElement(viewport, Vector2.zero, Vector2.one);
            viewportObject.GetComponent<UnityEngine.UI.Image>().color = MapInk;

            var contentObject = new GameObject("Worlds", typeof(RectTransform), typeof(UnityEngine.UI.VerticalLayoutGroup),
                typeof(UnityEngine.UI.ContentSizeFitter));
            contentObject.transform.SetParent(viewport, false);
            var content = contentObject.GetComponent<RectTransform>();
            AnchorMenuElement(content, new Vector2(0f, 1f), Vector2.one);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            var stack = contentObject.GetComponent<UnityEngine.UI.VerticalLayoutGroup>();
            stack.childControlWidth = true;
            stack.childControlHeight = true;
            stack.childForceExpandWidth = true;
            stack.childForceExpandHeight = false;
            contentObject.GetComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            Texture2D scenery = Resources.Load<Texture2D>("BlockDodge/Mission/MissionWorlds");
            Texture2D crossings = Resources.Load<Texture2D>("BlockDodge/Mission/MissionCrossings");
            int next = NextMissionLevel();
            for (int world = WorldNames.Length - 1; world >= 0; world--)
            {
                BuildMissionWorld(content, world, next, scenery, crossings);
                if (world > 0)
                    BuildMissionCrossing(content, world - 1, next, crossings);
            }

            missionMapScroll = scrollObject.GetComponent<MissionMapScrollRect>();
            missionMapScroll.viewport = viewport;
            missionMapScroll.content = content;
            missionMapScroll.horizontal = false;
            missionMapScroll.vertical = true;
            missionMapScroll.inertia = true;
            missionMapScroll.scrollSensitivity = 84f;
            missionMapScroll.decelerationRate = 0.12f;
            missionMapScroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
            missionMapScroll.onValueChanged.AddListener(UpdateMissionMapWorld);
            MakeSubpageFooter(root, "MapMainMenu", ShowMainMenu);

            Canvas.ForceUpdateCanvases();
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            float position = MissionLevelPosition(focus);
            missionMapScroll.JumpTo(position, false);
            UpdateMissionMapWorld(new Vector2(0f, position));
        }

        private float MissionLevelPosition(int index)
        {
            float levelY = WorldMapBottom(index / LevelsPerWorld) + MapNodeHeight(index % LevelsPerWorld) * MapWorldHeight;
            return MapScrollPosition(levelY - missionMapScroll.viewport.rect.height * 0.35f);
        }

        private void UpdateMissionMapWorld(Vector2 position)
        {
            if (missionMapScroll == null || !missionMapScroll.isActiveAndEnabled) return;
            float viewportHeight = missionMapScroll.viewport.rect.height;
            float bottom = Mathf.Clamp01(position.y) * Mathf.Max(0f, missionMapScroll.content.rect.height - viewportHeight);
            float focus = bottom + viewportHeight * 0.38f + MapCrossingHeight * 0.5f;
            int world = Mathf.Clamp(Mathf.FloorToInt(focus / MapWorldStride), 0, WorldNames.Length - 1);
            mapWorldIndex = world;
            for (int i = 0; i < missionMapTabs.Length; i++)
            {
                var tab = missionMapTabs[i];
                Color border = i == world ? (Color)MapWorldColors[i].Accent :
                    Color.Lerp(MapWorldColors[i].Accent, MapInk, 0.64f);
                if (tab.RestBorder == border) continue;
                tab.RestBorder = border;
                tab.Border.color = border;
            }
        }

        private void BuildMissionWorld(RectTransform content, int world, int next, Texture2D scenery, Texture2D crossings)
        {
            var section = MakeMissionSection(content, WorldNames[world] + " Trail", MapWorldHeight);
            var palette = MapWorldColors[world];
            bool unlocked = IsWorldUnlocked(world);

            var atmosphere = MakeMissionAtmosphere(section);
            if (unlocked)
            {
                AddMapGraphic<MissionMapLandscape>(atmosphere, "Landscape").Configure(world, scenery, palette.Panel);
                AddCrossingApproaches(atmosphere, world, crossings, palette.Panel);
                AddMapGraphic<MissionMapWeather>(atmosphere, "Weather").Configure(world);
            }
            else
                AddMapGraphic<MissionMapFog>(atmosphere, "Unexplored Fog").Configure(world, true, true);

            var trail = AddMapGraphic<MissionMapTrail>(section, "Level Path");
            int first = world * LevelsPerWorld;
            int end = Mathf.Min(first + LevelsPerWorld, levels.Length);
            trail.Configure(world, palette.Accent, next >= end ? 1f : next < first ? -1f : MapNodeHeight(next - first));

            var title = MakeMenuSurface(section, "World Overview", palette.Accent);
            AnchorMenuElement(title.rectTransform, new Vector2(0.09f, 0.026f), new Vector2(0.91f, 0.107f));
            var panel = MakeMenuSurface(title.rectTransform, "World Overview Surface", palette.Panel);
            InsetMenuElement(panel.rectTransform, 3f);
            MakeMenuLabel(title.rectTransform, "World Title", WorldNames[world], 38, MenuCream,
                new Vector2(0.05f, 0.48f), new Vector2(0.95f, 0.91f));
            int worldStars = 0;
            for (int level = first; level < end; level++) worldStars += BestStars(level);
            string detail = unlocked
                ? $"Levels {first + 1}–{end}   ·   {worldStars} / {(end - first) * 3} stars"
                : $"Clear {WorldNames[world - 1]} level {first} to unlock";
            MakeText(title.rectTransform, "World Progress", detail, 25,
                new Vector2(0.06f, 0.10f), new Vector2(0.94f, 0.47f)).color = MenuCream;

            for (int level = first; level < end; level++)
                BuildMissionNode(section, world, level, level == next && BestStars(level) == 0);
        }

        private void AddCrossingApproaches(RectTransform atmosphere, int world, Texture2D crossings, Color32 fallback)
        {
            if (crossings == null) return;
            if (world > 0)
            {
                var arrival = AddMapGraphic<MissionMapLandscape>(atmosphere, "Arrival Scenery");
                AnchorMenuElement(arrival.rectTransform, Vector2.zero, new Vector2(1f, WorldBlendHeight));
                arrival.ConfigureSlice(crossings, CrossingRegion(crossings, world - 1, 1f - CrossingArtEdge, 1f),
                    fallback, fadeOut: 1f);
            }

            if (world < WorldNames.Length - 1)
            {
                var exit = AddMapGraphic<MissionMapLandscape>(atmosphere, "Departure Scenery");
                AnchorMenuElement(exit.rectTransform, new Vector2(0f, 1f - WorldBlendHeight), Vector2.one);
                exit.ConfigureSlice(crossings, CrossingRegion(crossings, world, 0f, CrossingArtEdge),
                    fallback, fadeIn: 1f);
            }
        }

        private void BuildMissionCrossing(RectTransform content, int lower, int next, Texture2D crossings)
        {
            int upper = lower + 1;
            var passage = MakeMissionSection(content, WorldNames[lower] + " to " + WorldNames[upper], MapCrossingHeight);
            var atmosphere = MakeMissionAtmosphere(passage);

            bool fogBelow = !IsWorldUnlocked(lower);
            bool fogAbove = !IsWorldUnlocked(upper);
            if (!fogBelow || !fogAbove)
                AddMapGraphic<MissionMapLandscape>(atmosphere, "Crossing Landscape")
                    .ConfigureSlice(crossings, CrossingRegion(crossings, lower, CrossingArtEdge, 1f - CrossingArtEdge),
                        MapWorldColors[lower].Panel);
            if (fogBelow || fogAbove)
                AddMapGraphic<MissionMapFog>(atmosphere, "Crossing Fog").Configure(lower + WorldNames.Length, fogBelow, fogAbove);

            AddMapGraphic<MissionMapTrail>(passage, "Connecting Path")
                .ConfigureCrossing(lower, MapWorldColors[lower].Accent, MapWorldColors[upper].Accent, next >= upper * LevelsPerWorld);
        }

        private static Rect CrossingRegion(Texture2D atlas, int crossing, float from, float to)
        {
            if (atlas == null) return Rect.zero;
            float strip = 1f / (WorldNames.Length - 1);
            float u = 0.5f / atlas.width;
            float v = 0.5f / atlas.height;
            float height = strip - 2f * v;
            float bottom = (WorldNames.Length - 2 - crossing) * strip + v;
            return new Rect(u, bottom + from * height, 1f - 2f * u, (to - from) * height);
        }

        private static RectTransform MakeMissionSection(RectTransform content, string title, float height)
        {
            var section = new GameObject(title, typeof(RectTransform), typeof(UnityEngine.UI.LayoutElement));
            section.transform.SetParent(content, false);
            section.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = height;
            return section.GetComponent<RectTransform>();
        }

        private static RectTransform MakeMissionAtmosphere(RectTransform section)
        {
            var atmosphere = new GameObject("Scenery", typeof(RectTransform), typeof(Canvas));
            atmosphere.transform.SetParent(section, false);
            var rect = atmosphere.GetComponent<RectTransform>();
            AnchorMenuElement(rect, Vector2.zero, Vector2.one);
            return rect;
        }

        private void BuildMissionNode(RectTransform section, int world, int level, bool isNext)
        {
            var palette = MapWorldColors[world];
            float y = MapNodeHeight(level % LevelsPerWorld);
            var anchor = new Vector2(MissionMapTrail.TrailX(world, y), y);
            bool unlocked = IsUnlocked(level);
            Color frame = isNext ? MenuGold : unlocked ? (Color)palette.Accent : new Color32(118, 129, 143, 255);
            Color fill = isNext ? new Color32(99, 63, 19, 255) : unlocked ? palette.Panel : new Color32(32, 40, 52, 255);
            var card = MakeSubpageCard(section, "Level " + (level + 1), anchor, anchor, frame, fill, () => SelectLevel(level));
            card.Rect.sizeDelta = new Vector2(150f, 112f);
            card.Rect.anchoredPosition = Vector2.zero;
            MakeMenuLabel(card.Face, "Level Number", (level + 1).ToString(), 44, MenuCream,
                new Vector2(0.06f, 0.36f), new Vector2(0.94f, 0.94f));

            if (!unlocked)
            {
                var padlock = AddMapGraphic<MissionMapPadlock>(card.Face, "Locked Level Icon");
                AnchorMenuElement(padlock.rectTransform, new Vector2(0.13f, 0.075f), new Vector2(0.34f, 0.36f));
                padlock.color = MenuCream;
                MakeMenuLabel(card.Face, "Level Status", "Locked", 20, MenuCream,
                    new Vector2(0.34f, 0.06f), new Vector2(0.88f, 0.38f), true);
                return;
            }

            if (isNext)
            {
                MakeMenuLabel(card.Face, "Level Status", "UP NEXT", 22, MenuGold,
                    new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.38f));
                return;
            }

            int stars = BestStars(level);
            for (int star = 0; star < 3; star++)
            {
                float left = 0.18f + star * 0.22f;
                AddMenuIcon(card.Face, MenuIcon.Star, star < stars ? MenuGold : new Color32(112, 129, 139, 255),
                    new Vector2(left, 0.08f), new Vector2(left + 0.20f, 0.34f));
            }
        }

        private static float WorldMapBottom(int world) => world * MapWorldStride;

        private static float MapNodeHeight(int index) => Mathf.Lerp(FirstMapNode, LastMapNode, index / (float)(LevelsPerWorld - 1));

        private static T AddMapGraphic<T>(RectTransform parent, string label) where T : UnityEngine.UI.Graphic
        {
            var layer = new GameObject(label, typeof(RectTransform), typeof(CanvasRenderer), typeof(T));
            layer.transform.SetParent(parent, false);
            AnchorMenuElement(layer.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
            var graphic = layer.GetComponent<T>();
            graphic.raycastTarget = false;
            return graphic;
        }
    }
}
