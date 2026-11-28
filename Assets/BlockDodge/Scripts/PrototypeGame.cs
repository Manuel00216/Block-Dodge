using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed partial class PrototypeGame : MonoBehaviour
    {
        private enum State { MainMenu, Map, EndlessSelect, Ready, Playing, Paused, GameOver, Complete, BonusChoice, Inventory, Settings }

        [System.Serializable]
        private sealed class LevelDefinition
        {
            public int target;
            public float spawnInterval;
            public float blockSpeed;
            public float spawnRange;
            public int slidingEvery;
            public float slideSpeed;
            public int tumbleweedEvery;
            public int ventEvery;
            public LevelDefinition(int target, float spawnInterval, float blockSpeed, float spawnRange,
                int slidingEvery = 0, float slideSpeed = 0f, int tumbleweedEvery = 0, int ventEvery = 0)
            {
                this.target = target;
                this.spawnInterval = spawnInterval;
                this.blockSpeed = blockSpeed;
                this.spawnRange = spawnRange;
                this.slidingEvery = slidingEvery;
                this.slideSpeed = slideSpeed;
                this.tumbleweedEvery = tumbleweedEvery;
                this.ventEvery = ventEvery;
            }
        }

        [SerializeField] private LevelDefinition[] levels =
        {
            new LevelDefinition(20, 1.50f, 3.0f, 1.5f),
            new LevelDefinition(25, 1.35f, 3.2f, 2.1f),
            new LevelDefinition(30, 1.25f, 3.4f, 2.1f),
            new LevelDefinition(30, 1.10f, 3.8f, 2.1f),
            new LevelDefinition(35, 1.00f, 4.0f, 2.1f),
            new LevelDefinition(38, 0.98f, 4.0f, 2.1f),
            new LevelDefinition(41, 0.95f, 4.1f, 2.1f),
            new LevelDefinition(44, 0.92f, 4.2f, 2.1f),
            new LevelDefinition(47, 0.90f, 4.3f, 2.1f),
            new LevelDefinition(50, 0.88f, 4.4f, 2.1f),
            new LevelDefinition(48, 0.88f, 4.4f, 2.1f, 5, 1.0f),
            new LevelDefinition(50, 0.86f, 4.5f, 2.1f, 5, 1.05f),
            new LevelDefinition(52, 0.84f, 4.6f, 2.1f, 4, 1.10f),
            new LevelDefinition(55, 0.82f, 4.7f, 2.1f, 5, 1.15f),
            new LevelDefinition(58, 0.80f, 4.8f, 2.1f, 4, 1.20f),
            new LevelDefinition(60, 0.78f, 4.9f, 2.1f, 4, 1.25f),
            new LevelDefinition(63, 0.76f, 5.0f, 2.1f, 3, 1.30f),
            new LevelDefinition(66, 0.74f, 5.1f, 2.1f, 3, 1.35f),
            new LevelDefinition(68, 0.73f, 5.2f, 2.1f, 3, 1.40f),
            new LevelDefinition(70, 0.72f, 5.3f, 2.1f, 3, 1.45f),
            new LevelDefinition(73, 0.70f, 5.35f, 2.1f, 0, 0f, 7),
            new LevelDefinition(75, 0.69f, 5.40f, 2.1f, 0, 0f, 7),
            new LevelDefinition(77, 0.68f, 5.45f, 2.1f, 0, 0f, 7),
            new LevelDefinition(79, 0.67f, 5.50f, 2.1f, 0, 0f, 6),
            new LevelDefinition(81, 0.66f, 5.55f, 2.1f, 0, 0f, 6),
            new LevelDefinition(83, 0.65f, 5.60f, 2.1f, 0, 0f, 6),
            new LevelDefinition(85, 0.64f, 5.65f, 2.1f, 0, 0f, 6),
            new LevelDefinition(87, 0.63f, 5.70f, 2.1f, 0, 0f, 6),
            new LevelDefinition(89, 0.62f, 5.75f, 2.1f, 0, 0f, 6),
            new LevelDefinition(91, 0.61f, 5.80f, 2.1f, 0, 0f, 6),
            new LevelDefinition(94, 0.60f, 5.85f, 2.1f, 0, 0f, 0, 7),
            new LevelDefinition(96, 0.59f, 5.90f, 2.1f, 0, 0f, 0, 7),
            new LevelDefinition(98, 0.58f, 5.95f, 2.1f, 0, 0f, 0, 7),
            new LevelDefinition(100, 0.57f, 6.00f, 2.1f, 0, 0f, 0, 6),
            new LevelDefinition(102, 0.56f, 6.05f, 2.1f, 0, 0f, 0, 6),
            new LevelDefinition(104, 0.55f, 6.10f, 2.1f, 0, 0f, 0, 6),
            new LevelDefinition(106, 0.54f, 6.15f, 2.1f, 0, 0f, 0, 5),
            new LevelDefinition(108, 0.53f, 6.20f, 2.1f, 0, 0f, 0, 5),
            new LevelDefinition(110, 0.52f, 6.25f, 2.1f, 0, 0f, 0, 5),
            new LevelDefinition(112, 0.51f, 6.30f, 2.1f, 0, 0f, 0, 5)
        };
        private static readonly string[] LevelNames =
        {
            "Trailhead", "Fern Path", "Treetop Path", "River Bend", "Hidden Grove",
            "Vine Bridge", "Canopy Crossing", "Mossy Ruins", "Tiger Trail", "Jungle Crown",
            "Snowfield", "Frost Creek", "Ice Bridge", "Crystal Pass", "Frost Cavern",
            "Glacier Run", "Aurora Ridge", "Blue Ice Falls", "Frozen Spire", "Ice Crown",
            "Sunbleached Trail", "Dune Gate", "Cactus Bend", "Dusty Crossing", "Mirage Pass",
            "Sandstone Run", "Sirocco Ridge", "Buried Temple", "Scorpion's Path", "Sunstone Peak",
            "Ember Gate", "Ashen Path", "Lava Bridge", "Cinder Cavern", "Magma Falls",
            "Furnace Ridge", "Obsidian Run", "Eruption Pass", "Dragon's Caldera", "Volcano Crown"
        };
        private static readonly string[] WorldNames = { "Jungle", "Ice Land", "Desert", "Volcano" };
        // Keep the first five slots in order to carry over ownership from the color inventory.
        private static readonly (string Name, int Price)[] PlayerCharacters =
        {
            ("Pig", 0), ("Panda", 10), ("Cat", 20), ("Dog", 30), ("Tiger", 45),
            ("Fox", 60), ("Rabbit", 75), ("Bear", 90), ("Raccoon", 110), ("Frog", 140)
        };
        private const string EquippedCharacterKey = "BlockDodge.EquippedSkin";
        private static readonly string[] EndlessDifficultyNames = { "Easy", "Normal", "Hard" };
        private static readonly string[] EndlessSectorNames =
        {
            "NEON STATION", "SKYRAIL HEIGHTS", "FLUX FACTORY", "PRISM HARBOR", "REACTOR CORE", "STARDUST TUNNEL"
        };
        private static readonly Color[] EndlessGemColors =
        {
            new Color(1f, 0.78f, 0.16f), new Color(0.18f, 0.96f, 1f), new Color(1f, 0.56f, 0.20f),
            new Color(0.38f, 1f, 0.62f), new Color(1f, 0.40f, 0.92f), new Color(0.48f, 0.72f, 1f)
        };
        private const int LevelsPerWorld = 10;
        private int levelIndex;
        private bool endlessMode;
        private int endlessDifficulty;
        private int runGemsCollected;
        private int cosmeticGems;
        private int equippedCharacter;
        private readonly Dictionary<string, Sprite> characterSprites = new Dictionary<string, Sprite>();
        private const int GemGoal = 5;
        private const int CheckpointGoal = 3;
        private static readonly float[] CheckpointPositions = { 1.8f, -1.4f, 1.4f };
        private int gemsCollected;
        private int checkpointsCollected;
        private int waveNumber;
        private RectTransform safeArea;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;
        private Camera gameCamera;
        private SpriteRenderer groundRenderer;
        private SpriteRenderer playerRenderer;
        private int mapWorldIndex;
        private Color worldOverlayColor = new Color(0.04f, 0.12f, 0.10f);
        private Color worldButtonColor = new Color(0.18f, 0.55f, 0.39f);
        public const float PlayerY = -3.6f;
        private const float PlayerHalfWidth = 0.38f;
        private const float ArenaHalfWidth = 2.6f;
        private const float GemBlockSeparation = 1.3f;
        private const float GemFallSpeed = 4f;
        private const float TumbleweedWarningSeconds = 0.9f;
        private const float TumbleweedHorizontalSpeed = 1.15f;
        private const float VentWarningSeconds = 1.0f;
        private const float VentActiveSeconds = 0.8f;
        private const int SafetyCells = 33;
        private const float SafetyStep = 0.1f;
        private const int SafetySteps = 45;
        private readonly List<FallingBlock> blocks = new List<FallingBlock>();
        private State state;
        private Rigidbody2D playerBody;
        private Sprite square;
        private Sprite gemSprite;
        private Sprite checkpointSprite;
        private Sprite tumbleweedSprite;
        private GameObject gem;
        private GameObject checkpoint;
        private GameObject firstIncomingWarning;
        private GameObject secondIncomingWarning;
        private GameObject firstTumbleweedPath;
        private GameObject secondTumbleweedPath;
        private GameObject ventWarning;
        private GameObject activeVent;
        private bool firstWarningSlides;
        private bool secondWarningSlides;
        private bool firstWarningTumbleweed;
        private bool secondWarningTumbleweed;
        private int firstWarningDirection = 1;
        private int secondWarningDirection = 1;
        private float ventWarningTimer;
        private float activeVentTimer;
        private float ventCoolingTimer;
        private bool ventCooling;
        private float ventLaneX;
        private TextMeshProUGUI scoreText;
        private TextMeshProUGUI bonusText;
        private GameObject overlay;
        private GameObject pauseButton;
        private float horizontalVelocity;
        private float spawnTimer;
        private float warningTimer;
        private float gemSpawnTimer;
        private float checkpointSpawnTimer;
        private float collectibleSpawnCooldown;
        private int score;
        private int controllingTouch = -1;
        private bool mouseControls;
        private int moveDirection;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Time.timeScale = 1f;
            square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            gemSprite = CreateTokenSprite(true);
            checkpointSprite = CreateTokenSprite(false);
            tumbleweedSprite = CreateTumbleweedSprite();
            LoadPowerupSprites();
            cosmeticGems = PlayerPrefs.GetInt("BlockDodge.CosmeticGems", 0);
            equippedCharacter = Mathf.Clamp(PlayerPrefs.GetInt(EquippedCharacterKey, 0), 0, PlayerCharacters.Length - 1);
            if (!IsCharacterOwned(equippedCharacter)) equippedCharacter = 0;
            foreach (Sprite sprite in Resources.LoadAll<Sprite>("BlockDodge/Animals"))
                characterSprites.Add(sprite.name, sprite);
            endlessDifficulty = Mathf.Clamp(PlayerPrefs.GetInt("BlockDodge.Endless.Difficulty", 0), 0, EndlessDifficultyNames.Length - 1);
            seenPowerupHints = PlayerPrefs.GetInt(SeenPowerupHintsKey, 0);
            LoadGameplaySettings();
            SetupWorld();
            SetupGameplayAudio();
            SetupUI();
            ShowMainMenu();
        }

        private Sprite CreateTokenSprite(bool diamond)
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - size / 2f) / (size / 2f);
                    float dy = (y + 0.5f - size / 2f) / (size / 2f);
                    float distance = diamond ? Mathf.Abs(dx) + Mathf.Abs(dy) : Mathf.Sqrt(dx * dx + dy * dy);
                    bool visible = diamond ? distance <= 0.90f : distance <= 0.95f && distance >= 0.60f;
                    texture.SetPixel(x, y, visible ? Color.white : Color.clear);
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private Sprite CreateTumbleweedSprite()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f - size * 0.5f) / (size * 0.5f);
                    float ny = (y + 0.5f - size * 0.5f) / (size * 0.5f);
                    float distance = nx * nx + ny * ny;
                    if (distance > 0.88f) { texture.SetPixel(x, y, Color.clear); continue; }
                    bool branch = Mathf.Abs(nx - ny) < 0.11f || Mathf.Abs(nx + ny) < 0.11f || Mathf.Abs(nx) < 0.08f || Mathf.Abs(ny) < 0.08f;
                    texture.SetPixel(x, y, branch ? new Color(0.35f, 0.17f, 0.07f) : new Color(0.75f, 0.43f, 0.17f));
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void SetupWorld()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }
            camera.orthographic = true;
            camera.orthographicSize = Mathf.Max(6f, 3f / camera.aspect);
            camera.transform.position = new Vector3(0, 0, -10);
            gameCamera = camera;
            camera.backgroundColor = new Color(0.73f, 0.89f, 0.83f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            groundRenderer = MakeSprite("Ground", new Vector2(0, -4.2f), new Vector2(6, 0.38f), new Color(0.22f, 0.48f, 0.31f), 0).GetComponent<SpriteRenderer>();
            var player = new GameObject("Player");
            player.transform.position = new Vector2(0, PlayerY);
            float playerSize = PlayerHalfWidth * 2f;
            player.transform.localScale = new Vector3(playerSize, playerSize, 1f);
            var playerVisual = new GameObject("Character Sprite", typeof(SpriteRenderer));
            playerVisual.transform.SetParent(player.transform, false);
            playerRenderer = playerVisual.GetComponent<SpriteRenderer>();
            playerRenderer.sortingOrder = 2;
            ApplyEquippedCharacter();
            CreateShieldVisual(player.transform);
            playerBody = player.AddComponent<Rigidbody2D>();
            playerBody.bodyType = RigidbodyType2D.Dynamic;
            playerBody.gravityScale = 0;
            playerBody.freezeRotation = true;
            playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            player.AddComponent<BoxCollider2D>();
            player.AddComponent<PlayerHit>().Game = this;
        }

        private Sprite CharacterSprite(int index)
        {
            return characterSprites.TryGetValue(PlayerCharacters[index].Name, out Sprite sprite) ? sprite : square;
        }

        private void ApplyEquippedCharacter()
        {
            Sprite sprite = CharacterSprite(equippedCharacter);
            playerRenderer.sprite = sprite;
            playerRenderer.color = sprite == square ? new Color(1f, 0.62f, 0.30f) : Color.white;
            Vector3 size = sprite.bounds.size;
            float scale = 1f / Mathf.Max(size.x, size.y);
            playerRenderer.transform.localScale = new Vector3(scale, scale, 1f);
            playerRenderer.transform.localPosition = new Vector3(0f, (size.y * scale - 1f) * 0.5f, 0f);
        }

        private GameObject MakeSprite(string name, Vector2 position, Vector2 size, Color color, int order)
        {
            var obj = new GameObject(name);
            obj.transform.position = position;
            obj.transform.localScale = new Vector3(size.x, size.y, 1);
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = square;
            renderer.color = color;
            renderer.sortingOrder = order;
            return obj;
        }

        private void ApplyWorldTheme(int worldIndex)
        {
            Color background;
            Color ground;
            Color button;
            Color overlayColor;
            Color textColor;
            switch (worldIndex)
            {
                case 1:
                    background = new Color(0.63f, 0.82f, 0.94f); ground = new Color(0.78f, 0.91f, 0.98f);
                    button = new Color(0.10f, 0.37f, 0.65f); overlayColor = new Color(0.04f, 0.10f, 0.22f); textColor = new Color(0.05f, 0.18f, 0.34f); break;
                case 2:
                    background = new Color(0.96f, 0.78f, 0.48f); ground = new Color(0.66f, 0.38f, 0.15f);
                    button = new Color(0.72f, 0.36f, 0.12f); overlayColor = new Color(0.25f, 0.12f, 0.04f); textColor = new Color(0.30f, 0.15f, 0.05f); break;
                case 3:
                    background = new Color(0.23f, 0.17f, 0.22f); ground = new Color(0.31f, 0.24f, 0.28f);
                    button = new Color(0.68f, 0.20f, 0.10f); overlayColor = new Color(0.12f, 0.05f, 0.08f); textColor = new Color(0.98f, 0.82f, 0.72f); break;
                case 4:
                    background = new Color(0.08f, 0.10f, 0.26f); ground = new Color(0.18f, 0.12f, 0.36f);
                    button = new Color(0.78f, 0.22f, 0.72f); overlayColor = new Color(0.035f, 0.045f, 0.16f); textColor = new Color(0.86f, 0.94f, 1f); break;
                case 5:
                    background = new Color(0.06f, 0.22f, 0.38f); ground = new Color(0.10f, 0.40f, 0.50f);
                    button = new Color(0.08f, 0.72f, 0.82f); overlayColor = new Color(0.025f, 0.11f, 0.22f); textColor = new Color(0.82f, 0.98f, 1f); break;
                case 6:
                    background = new Color(0.28f, 0.12f, 0.12f); ground = new Color(0.52f, 0.25f, 0.12f);
                    button = new Color(0.98f, 0.48f, 0.12f); overlayColor = new Color(0.16f, 0.055f, 0.045f); textColor = new Color(1f, 0.90f, 0.70f); break;
                case 7:
                    background = new Color(0.10f, 0.24f, 0.20f); ground = new Color(0.12f, 0.45f, 0.32f);
                    button = new Color(0.22f, 0.78f, 0.48f); overlayColor = new Color(0.025f, 0.12f, 0.09f); textColor = new Color(0.84f, 1f, 0.88f); break;
                case 8:
                    background = new Color(0.28f, 0.10f, 0.34f); ground = new Color(0.48f, 0.18f, 0.58f);
                    button = new Color(0.82f, 0.32f, 0.92f); overlayColor = new Color(0.14f, 0.035f, 0.19f); textColor = new Color(0.98f, 0.86f, 1f); break;
                case 9:
                    background = new Color(0.06f, 0.16f, 0.32f); ground = new Color(0.12f, 0.28f, 0.50f);
                    button = new Color(0.28f, 0.60f, 0.98f); overlayColor = new Color(0.025f, 0.07f, 0.18f); textColor = new Color(0.84f, 0.92f, 1f); break;
                default:
                    background = new Color(0.73f, 0.89f, 0.83f); ground = new Color(0.22f, 0.48f, 0.31f);
                    button = new Color(0.18f, 0.55f, 0.39f); overlayColor = new Color(0.04f, 0.12f, 0.10f); textColor = new Color(0.06f, 0.24f, 0.16f); break;
            }
            if (gameCamera != null) gameCamera.backgroundColor = background;
            if (groundRenderer != null) groundRenderer.color = ground;
            worldOverlayColor = overlayColor;
            worldButtonColor = button;
            if (scoreText != null) scoreText.color = textColor;
            if (bonusText != null) bonusText.color = textColor;
            if (leftControlHint != null) leftControlHint.color = textColor;
            if (rightControlHint != null) rightControlHint.color = textColor;
            if (pauseButton != null) pauseButton.GetComponent<UnityEngine.UI.Image>().color = button;
        }

        private void SetupUI()
        {
            var canvasObject = new GameObject("UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.matchWidthOrHeight = 0.5f;
            if (FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            var safeAreaObject = new GameObject("Safe Area", typeof(RectTransform));
            safeAreaObject.transform.SetParent(canvasRect, false);
            safeArea = safeAreaObject.GetComponent<RectTransform>();
            UpdateSafeArea();
            RectTransform root = safeArea;
            scoreText = MakeText(root, "Score", "DODGED  0", 52, new Vector2(0.06f, 0.88f), new Vector2(0.74f, 0.97f));
            scoreText.alignment = TextAlignmentOptions.MidlineLeft;
            scoreText.color = new Color(0.06f, 0.24f, 0.16f);
            bonusText = MakeText(root, "Bonus", "", 38, new Vector2(0.06f, 0.76f), new Vector2(0.76f, 0.88f));
            bonusText.alignment = TextAlignmentOptions.MidlineLeft;
            bonusText.color = new Color(0.06f, 0.24f, 0.16f);
            powerupText = MakeText(root, "Power-up", "", 26, new Vector2(0.06f, 0.71f), new Vector2(0.87f, 0.76f));
            powerupText.alignment = TextAlignmentOptions.MidlineLeft;
            SetupControlHints(root);
            pauseButton = MakeButton(root, "Pause", "II", new Vector2(0.77f, 0.89f), new Vector2(0.94f, 0.97f), Pause);
            overlay = new GameObject("Overlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            overlay.transform.SetParent(root, false);
            var overlayRect = overlay.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = overlayRect.offsetMax = Vector2.zero;
            overlay.GetComponent<UnityEngine.UI.Image>().color = new Color(worldOverlayColor.r, worldOverlayColor.g, worldOverlayColor.b, 0.88f);
        }

        private TextMeshProUGUI MakeText(RectTransform parent, string name, string value, int fontSize, Vector2 min, Vector2 max)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
            var text = obj.GetComponent<TextMeshProUGUI>();
            text.text = value; text.fontSize = fontSize; text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white; text.raycastTarget = false; text.enableAutoSizing = true;
            text.fontSizeMin = fontSize * 0.65f; text.fontSizeMax = fontSize;
            return text;
        }

        private GameObject MakeButton(RectTransform parent, string name, string label, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
            obj.GetComponent<UnityEngine.UI.Image>().color = worldButtonColor;
            obj.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(action);
            if (label != null) MakeText(rect, "Label", label, 44, Vector2.zero, Vector2.one);
            return obj;
        }

        private void ShowOverlay(string title, string detail, string primary, UnityEngine.Events.UnityAction primaryAction, string secondary = null, UnityEngine.Events.UnityAction secondaryAction = null, string third = null, UnityEngine.Events.UnityAction thirdAction = null, bool primaryInteractable = true)
        {
            ClearOverlay();
            overlay.GetComponent<UnityEngine.UI.Image>().color = new Color(worldOverlayColor.r, worldOverlayColor.g, worldOverlayColor.b, 0.88f);
            overlay.SetActive(true);
            var rect = overlay.GetComponent<RectTransform>();
            MakeText(rect, "Title", title, 68, new Vector2(0.08f, 0.59f), new Vector2(0.92f, 0.70f));
            MakeText(rect, "Detail", detail, 45, new Vector2(0.06f, 0.45f), new Vector2(0.94f, 0.59f));
            MakeButton(rect, "Primary", primary, new Vector2(0.20f, 0.34f), new Vector2(0.80f, 0.42f), primaryAction)
                .GetComponent<UnityEngine.UI.Button>().interactable = primaryInteractable;
            if (secondary != null) MakeButton(rect, "Secondary", secondary, new Vector2(0.20f, 0.23f), new Vector2(0.80f, 0.31f), secondaryAction);
            if (third != null) MakeButton(rect, "Third", third, new Vector2(0.20f, 0.12f), new Vector2(0.80f, 0.20f), thirdAction);
        }

        private void ClearOverlay()
        {
            foreach (Transform child in overlay.transform)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        private void ClearRunObjects()
        {
            ClearInput();
            ClearIncomingWarning();
            ClearWorldHazards();
            foreach (var block in blocks) if (block != null) Destroy(block.gameObject);
            blocks.Clear();
            ClearCollectibles();
            ResetEndlessPowerups();
            pauseButton.SetActive(false);
            scoreText.gameObject.SetActive(false);
            bonusText.gameObject.SetActive(false);
        }

        private void ShowMainMenu()
        {
            Time.timeScale = 1f;
            endlessMode = false;
            state = State.MainMenu;
            ApplyWorldTheme(0);
            ClearRunObjects();
            ClearOverlay();
            overlay.GetComponent<UnityEngine.UI.Image>().color = MenuNight;
            overlay.SetActive(true);
            BuildMainMenu(overlay.GetComponent<RectTransform>());
        }

        private void ExitGame()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void StartMission()
        {
            endlessMode = false;
            ShowMap();
        }

        private void ShowEndlessDifficulty()
        {
            Time.timeScale = 1f;
            endlessMode = true;
            score = 0;
            mapWorldIndex = 0;
            ApplyWorldTheme(EndlessThemeIndex);
            state = State.EndlessSelect;
            ClearRunObjects();
            RectTransform rect = overlay.GetComponent<RectTransform>();
            BeginNeonVoidSubpage(rect);
            var tip = MakeMenuLabel(rect, "Endless Run Tip", "The longer you survive, the faster it gets.", 27, MenuCream,
                new Vector2(0.06f, 0.837f), new Vector2(0.94f, 0.881f));
            tip.fontSizeMin = 20;
            for (int i = 0; i < EndlessDifficultyNames.Length; i++)
            {
                int difficulty = i;
                float top = 0.82f - i * 0.102f;
                var card = MakeSubpageCard(rect, "EndlessDifficulty" + i,
                    new Vector2(0.10f, top - 0.079f), new Vector2(0.90f, top),
                    new Color32(35, 122, 116, 255), new Color32(13, 45, 61, 255),
                    () => SelectEndlessDifficulty(difficulty));
                MakeMenuLabel(card.Face, "Difficulty Label", EndlessDifficultyNames[i].ToUpperInvariant(), 36, MenuCream,
                    new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.90f));
            }
            MakeSubpageFooter(rect, "EndlessBack", ShowMainMenu);
        }

        private void SelectEndlessDifficulty(int difficulty)
        {
            endlessDifficulty = Mathf.Clamp(difficulty, 0, EndlessDifficultyNames.Length - 1);
            PlayerPrefs.SetInt("BlockDodge.Endless.Difficulty", endlessDifficulty);
            PlayerPrefs.Save();
            ShowEndlessReady();
        }

        private void ShowEndlessReady()
        {
            endlessMode = true;
            mapWorldIndex = 0;
            ApplyWorldTheme(EndlessThemeIndex);
            state = State.Ready;
            score = 0;
            pauseButton.SetActive(false);
            scoreText.gameObject.SetActive(false);
            bonusText.gameObject.SetActive(false);
            UpdateScore();
            BuildEndlessReadyPanel();
        }

        private void BuildEndlessReadyPanel()
        {
            RectTransform rect = overlay.GetComponent<RectTransform>();
            BeginNeonVoidSubpage(rect);

            var badge = MakeMenuSurface(rect, "Selected Difficulty Frame", new Color32(35, 122, 116, 255));
            AnchorMenuElement(badge.rectTransform, new Vector2(0.27f, 0.817f), new Vector2(0.73f, 0.872f));
            var badgeSurface = MakeMenuSurface(badge.rectTransform, "Selected Difficulty Surface", new Color32(13, 45, 61, 255));
            InsetMenuElement(badgeSurface.rectTransform, 3f);
            var difficulty = MakeMenuLabel(badge.rectTransform, "Selected Difficulty",
                EndlessDifficultyNames[endlessDifficulty], 29, MenuCream,
                new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f));
            difficulty.fontSizeMin = 20;

            var best = MakeText(rect, "Best Score", $"Best score <b>{EndlessBest}</b>", 32,
                new Vector2(0.08f, 0.750f), new Vector2(0.92f, 0.804f));
            best.color = MenuCream;
            best.fontSizeMin = 21;

            var hint = MakeText(rect, "Dodge Instruction", "Hold left or right to dodge falling blocks.", 28,
                new Vector2(0.08f, 0.665f), new Vector2(0.92f, 0.739f));
            hint.color = MenuCream;
            hint.fontSizeMin = 20;

            var play = MakeSubpageCard(rect, "EndlessPlay", new Vector2(0.10f, 0.214f), new Vector2(0.90f, 0.303f),
                MenuGold, new Color32(27, 119, 100, 255), StartRun);
            MakeMenuLabel(play.Face, "Play Label", "Start run", 36, MenuCream, new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.90f));

            var change = MakeSubpageCard(rect, "EndlessChangeDifficulty", new Vector2(0.18f, 0.125f), new Vector2(0.82f, 0.198f),
                new Color32(35, 122, 116, 255), new Color32(13, 45, 61, 255), ShowEndlessDifficulty);
            MakeMenuLabel(change.Face, "Change Difficulty Label", "Change difficulty", 28, MenuCream,
                new Vector2(0.06f, 0.10f), new Vector2(0.94f, 0.90f));

            MakeSubpageFooter(rect, "EndlessMainMenu", ShowMainMenu);
        }

        private void ShowInventory()
        {
            Time.timeScale = 1f;
            state = State.Inventory;
            ClearRunObjects();
            RectTransform rect = overlay.GetComponent<RectTransform>();
            BeginThemedSubpage(rect, "CHARACTERS");
            RectTransform balance = MakeMenuCounter(rect, "Gem Balance", MenuIcon.Gem, cosmeticGems.ToString());
            PlaceMenuElement(balance, 0f, rect.rect.height * 0.84f, Mathf.Min(rect.rect.width * 0.36f, 226f), 46f);

            var viewportObject = new GameObject("Character List Viewport", typeof(RectTransform), typeof(UnityEngine.UI.Image),
                typeof(RectMask2D), typeof(UnityEngine.UI.ScrollRect));
            viewportObject.transform.SetParent(rect, false);
            var viewport = viewportObject.GetComponent<RectTransform>();
            AnchorMenuElement(viewport, new Vector2(0.035f, 0.125f), new Vector2(0.965f, 0.795f));
            var viewportImage = viewportObject.GetComponent<UnityEngine.UI.Image>();
            viewportImage.color = new Color(1f, 1f, 1f, 0.015f);
            viewportImage.raycastTarget = true;

            var contentObject = new GameObject("Character Cards", typeof(RectTransform));
            contentObject.transform.SetParent(viewport, false);
            var content = contentObject.GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;

            var scroll = viewportObject.GetComponent<UnityEngine.UI.ScrollRect>();
            scroll.content = content;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.inertia = true;
            scroll.decelerationRate = 0.13f;
            scroll.scrollSensitivity = 34f;
            scroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;

            Canvas.ForceUpdateCanvases();
            float listWidth = viewport.rect.width;
            float listHeight = viewport.rect.height;
            float rowGap = Mathf.Clamp(listHeight * 0.017f, 10f, 22f);
            float rowHeight = Mathf.Clamp(listHeight * 0.148f, 92f, 156f);
            float cardGap = Mathf.Clamp(listWidth * 0.028f, 12f, 22f);
            float cardWidth = (listWidth - cardGap) * 0.5f;
            float contentHeight = PlayerCharacters.Length / 2 * (rowHeight + rowGap) - rowGap;
            content.sizeDelta = new Vector2(0f, contentHeight);

            for (int i = 0; i < PlayerCharacters.Length; i++)
            {
                int characterIndex = i;
                var character = PlayerCharacters[i];
                int row = i / 2;
                int column = i % 2;
                bool equipped = equippedCharacter == i;
                bool owned = IsCharacterOwned(i);
                Color frame = equipped ? new Color32(96, 226, 177, 255) : new Color32(35, 122, 116, 255);
                Color surface = equipped ? new Color32(18, 76, 74, 255) : new Color32(13, 45, 61, 255);
                var card = MakeSubpageCard(content, "Character " + character.Name, Vector2.zero, Vector2.zero,
                    frame, surface, () => ShowCharacterDetails(characterIndex));
                float cardX = column == 0 ? -cardWidth * 0.5f - cardGap * 0.5f : cardWidth * 0.5f + cardGap * 0.5f;
                float cardY = contentHeight - row * (rowHeight + rowGap) - rowHeight * 0.5f;
                PlaceMenuElement(card.Rect, cardX, cardY, cardWidth, rowHeight);

                RectTransform cardRect = card.Rect;
                var portrait = CreateCharacterPortrait(cardRect, i, new Vector2(0.035f, 0.12f), new Vector2(0.365f, 0.88f), owned);
                card.Portrait = portrait;
                card.PortraitRestPosition = portrait.anchoredPosition;
                card.AnimatePortrait = equipped;
                var name = MakeMenuLabel(cardRect, "Name", character.Name, 29, MenuCream,
                    new Vector2(0.40f, 0.50f), new Vector2(0.96f, 0.88f), true);
                name.alignment = TextAlignmentOptions.MidlineLeft;
                string status = equipped ? "Equipped" : owned ? "Owned" : character.Price + " gems";
                var label = MakeMenuLabel(cardRect, "Status", status, 23,
                    equipped ? new Color32(116, 239, 191, 255) : owned ? new Color32(183, 233, 215, 255) : MenuGold,
                    new Vector2(0.40f, 0.12f), new Vector2(0.97f, 0.49f), true);
                label.alignment = TextAlignmentOptions.MidlineLeft;
            }
            MakeSubpageFooter(rect, "InventoryBack", ShowMainMenu);
        }

        private RectTransform BeginInventoryPanel(string title)
        {
            RectTransform rect = overlay.GetComponent<RectTransform>();
            BeginThemedSubpage(rect, title.ToUpperInvariant());
            RectTransform balance = MakeMenuCounter(rect, "Gem Balance", MenuIcon.Gem, cosmeticGems.ToString());
            PlaceMenuElement(balance, 0f, rect.rect.height * 0.82f, Mathf.Min(rect.rect.width * 0.36f, 226f), 46f);
            return rect;
        }

        private RectTransform CreateCharacterPortrait(RectTransform parent, int index, Vector2 min, Vector2 max, bool owned)
        {
            var portrait = new GameObject("Portrait", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            portrait.transform.SetParent(parent, false);
            RectTransform rect = portrait.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = portrait.GetComponent<UnityEngine.UI.Image>();
            image.sprite = CharacterSprite(index);
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = owned ? Color.white : new Color32(151, 164, 178, 255);
            if (!owned) AddCharacterPadlock(rect);
            return rect;
        }

        private void AddCharacterPadlock(RectTransform portrait)
        {
            var badge = MakeMenuSurface(portrait, "Locked Badge", new Color32(255, 194, 35, 255));
            AnchorMenuElement(badge.rectTransform, new Vector2(0.63f, 0.01f), new Vector2(0.99f, 0.37f));
            badge.raycastTarget = false;
            var inset = MakeMenuSurface(badge.rectTransform, "Badge Surface", new Color32(12, 42, 59, 255));
            InsetMenuElement(inset.rectTransform, 2f);
            var shackle = MakeMenuSurface(badge.rectTransform, "Lock Shackle", MenuGold);
            AnchorMenuElement(shackle.rectTransform, new Vector2(0.29f, 0.48f), new Vector2(0.71f, 0.84f));
            var opening = MakeMenuSurface(badge.rectTransform, "Lock Opening", new Color32(12, 42, 59, 255));
            AnchorMenuElement(opening.rectTransform, new Vector2(0.40f, 0.53f), new Vector2(0.60f, 0.76f));
            var body = MakeMenuSurface(badge.rectTransform, "Lock Body", MenuGold);
            AnchorMenuElement(body.rectTransform, new Vector2(0.18f, 0.14f), new Vector2(0.82f, 0.59f));
            var keyhole = MakeMenuSurface(badge.rectTransform, "Lock Keyhole", new Color32(12, 42, 59, 255));
            AnchorMenuElement(keyhole.rectTransform, new Vector2(0.45f, 0.27f), new Vector2(0.55f, 0.43f));
        }

        private static string CharacterOwnedKey(int index) => "BlockDodge.SkinOwned." + index;

        private bool IsCharacterOwned(int index) => index == 0 || PlayerPrefs.GetInt(CharacterOwnedKey(index), 0) == 1;

        private void ShowCharacterDetails(int index)
        {
            var character = PlayerCharacters[index];
            RectTransform rect = BeginInventoryPanel(character.Name);
            RectTransform portrait = CreateCharacterPortrait(rect, index, new Vector2(0.23f, 0.43f), new Vector2(0.77f, 0.78f), IsCharacterOwned(index));
            if (equippedCharacter == index)
            {
                portrait.localScale = Vector3.one;
                var portraitCard = new MenuCard { Portrait = portrait, PortraitRestPosition = portrait.anchoredPosition, AnimatePortrait = true };
                pageCards.Add(portraitCard);
            }
            if (equippedCharacter == index)
            {
                MakeMenuLabel(rect, "CharacterStatus", "EQUIPPED", 34, new Color32(116, 239, 191, 255),
                    new Vector2(0.12f, 0.29f), new Vector2(0.88f, 0.39f));
            }
            else if (IsCharacterOwned(index))
            {
                AddSubpageAction(rect, "EquipCharacter", "EQUIP CHARACTER", new Vector2(0.14f, 0.27f), new Vector2(0.86f, 0.37f),
                    () => SelectOrBuyCharacter(index));
            }
            else
            {
                int remaining = character.Price - cosmeticGems;
                string detail = remaining > 0
                    ? "Collect " + remaining + " more " + (remaining == 1 ? "gem" : "gems") + "."
                    : "Unlock and equip " + character.Name + ".";
                MakeMenuLabel(rect, "CharacterStatus", detail, 28, MenuCream,
                    new Vector2(0.08f, 0.365f), new Vector2(0.92f, 0.43f));
                var buy = AddSubpageAction(rect, "BuyCharacter", "BUY FOR " + character.Price + " GEMS",
                    new Vector2(0.14f, 0.27f), new Vector2(0.86f, 0.37f), () => SelectOrBuyCharacter(index));
                buy.GetComponent<UnityEngine.UI.Button>().interactable = remaining <= 0;
            }
            MakeSubpageFooter(rect, "CharactersBack", ShowInventory, "BACK TO CHARACTERS");
        }

        private void SelectOrBuyCharacter(int index)
        {
            if (!IsCharacterOwned(index))
            {
                int price = PlayerCharacters[index].Price;
                if (!TrySpendCosmeticGems(price)) return;
                PlayerPrefs.SetInt(CharacterOwnedKey(index), 1);
            }
            equippedCharacter = index;
            PlayerPrefs.SetInt(EquippedCharacterKey, index);
            PlayerPrefs.Save();
            ApplyEquippedCharacter();
            ShowInventory();
        }

        private void AddCosmeticGems(int amount)
        {
            if (amount <= 0) return;
            cosmeticGems += amount;
            PlayerPrefs.SetInt("BlockDodge.CosmeticGems", cosmeticGems);
            PlayerPrefs.Save();
        }

        private bool TrySpendCosmeticGems(int price)
        {
            if (cosmeticGems < price) return false;
            cosmeticGems -= price;
            PlayerPrefs.SetInt("BlockDodge.CosmeticGems", cosmeticGems);
            return true;
        }

        private int BestStars(int index)
        {
            return Mathf.Clamp(PlayerPrefs.GetInt("BlockDodge.Level." + (index + 1) + ".Stars", 0), 0, 3);
        }

        private bool IsPerformanceStarWorld => !endlessMode && levelIndex >= LevelsPerWorld * 2;

        private int EndlessBest => EndlessBestFor(endlessDifficulty);

        private int EndlessBestFor(int difficulty) => PlayerPrefs.GetInt("BlockDodge.Endless.Best." + difficulty, 0);

        private int EndlessSectorIndex => Mathf.Max(0, score) / 30 % EndlessSectorNames.Length;

        private int EndlessThemeIndex => 4 + EndlessSectorIndex;

        private int TotalStars
        {
            get
            {
                int total = 0;
                for (int i = 0; i < levels.Length; i++) total += BestStars(i);
                return total;
            }
        }

        private LevelDefinition ActiveLevel => endlessMode ? endlessWave : levels[levelIndex];

        private int StarThreshold(int index, int tier)
        {
            float multiplier = tier == 2 ? 1.15f : 1.30f;
            return Mathf.CeilToInt(levels[index].target * multiplier);
        }

        private int PerformanceStarsAtScore(int value)
        {
            if (value < levels[levelIndex].target) return 0;
            if (value >= StarThreshold(levelIndex, 3)) return 3;
            if (value >= StarThreshold(levelIndex, 2)) return 2;
            return 1;
        }

        private void SaveBestStars(int index, int stars)
        {
            if (stars <= BestStars(index)) return;
            PlayerPrefs.SetInt("BlockDodge.Level." + (index + 1) + ".Stars", Mathf.Clamp(stars, 0, 3));
            PlayerPrefs.Save();
        }

        private bool IsUnlocked(int index)
        {
            return index == 0 || (index < levels.Length && BestStars(index - 1) > 0);
        }

        private bool IsWorldUnlocked(int worldIndex)
        {
            if (worldIndex == 0) return true;
            int previousWorldFinalLevel = worldIndex * LevelsPerWorld - 1;
            return previousWorldFinalLevel < levels.Length && BestStars(previousWorldFinalLevel) > 0;
        }

        private void SelectLevel(int index)
        {
            if (index < 0 || index >= levels.Length) return;
            if (!IsUnlocked(index))
            {
                ShowMissionLockedLevel(index);
                return;
            }
            levelIndex = index;
            mapWorldIndex = index / LevelsPerWorld;
            ShowReady();
        }

        private void UpdateSafeArea()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            Rect area = Screen.safeArea;
            safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
            safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;
            lastSafeArea = area;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        }

        private void UpdateScore()
        {
            scoreText.text = endlessMode ? "DODGED  " + score : "DODGED  " + score + " / " + levels[levelIndex].target;
            bonusText.text = endlessMode
                ? EndlessSectorNames[EndlessSectorIndex] + "\nPERSONAL BEST  " + Mathf.Max(EndlessBest, score)
                : IsPerformanceStarWorld
                ? "2 STARS " + StarThreshold(levelIndex, 2) + "  •  3 STARS " + StarThreshold(levelIndex, 3)
                : "GEMS " + gemsCollected + "/" + GemGoal + "\nCHECKPOINTS " + checkpointsCollected + "/" + CheckpointGoal;
        }

        private void ShowReady()
        {
            score = 0;
            mapWorldIndex = levelIndex / LevelsPerWorld;
            ApplyWorldTheme(mapWorldIndex);
            state = State.Ready;
            pauseButton.SetActive(false);
            scoreText.gameObject.SetActive(true);
            bonusText.gameObject.SetActive(true);
            string instructions = endlessMode
                ? "Survive for as long as you can.\nThe hazards get tougher as your dodge count grows.\nPersonal best: " + EndlessBest
                : IsPerformanceStarWorld
                ? LevelNames[levelIndex] + "\nDodge " + levels[levelIndex].target + " hazards for 1 star.\n" +
                  StarThreshold(levelIndex, 2) + " dodges = 2 stars  •  " + StarThreshold(levelIndex, 3) + " = 3 stars."
                : LevelNames[levelIndex] + "\nDodge " + levels[levelIndex].target + " blocks.\nCatch 5 gems and reach 3 checkpoints.";
            ShowOverlay(WorldNames[mapWorldIndex].ToUpperInvariant() + "  " + (levelIndex + 1), instructions, "PLAY", StartRun, "MAP", ShowMap);
            UpdateScore();
        }

        private void StartRun()
        {
            Time.timeScale = 1f;
            ClearIncomingWarning();
            foreach (var block in blocks) if (block != null) Destroy(block.gameObject);
            blocks.Clear();
            score = 0; gemsCollected = 0; checkpointsCollected = 0; runGemsCollected = 0; waveNumber = 0;
            ClearCollectibles();
            ResetEndlessPowerups();
            gemSpawnTimer = 1.5f;
            checkpointSpawnTimer = 4f;
            collectibleSpawnCooldown = 0f;
            ClearWorldHazards();
            UpdateScore();
            playerBody.position = new Vector2(0, PlayerY);
            horizontalVelocity = 0;
            spawnTimer = 1f;
            if (endlessMode) StartEndlessPace();
            ClearInput();
            state = State.Playing;
            if (endlessMode) ApplyWorldTheme(EndlessThemeIndex);
            scoreText.gameObject.SetActive(true);
            bonusText.gameObject.SetActive(endlessMode);
            overlay.SetActive(false); pauseButton.SetActive(true);
        }

        private void Update()
        {
            if (safeArea != null && (Screen.safeArea != lastSafeArea || lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height))
            {
                UpdateSafeArea();
                if (state == State.MainMenu && mainMenuContent != null) LayoutMainMenu();
            }
            if (state == State.MainMenu)
            {
                AnimateMainMenu();
                return;
            }
            if (state == State.Map) AnimateMissionLockedLevel();
            if (state == State.Map || state == State.Inventory || state == State.Settings || state == State.EndlessSelect || state == State.Ready && endlessMode)
                AnimateSubpageFeedback();
            if (state != State.Playing) return;
            ReadInput();
            if (state != State.Playing) return;
            if (endlessMode) TickEndless(Time.unscaledDeltaTime);
            if (checkpoint != null)
            {
                float pulse = steadyWarnings ? 1f : 1f + 0.08f * Mathf.Sin(Time.time * 4f);
                checkpoint.transform.localScale = new Vector3(0.85f * pulse, 0.45f * pulse, 1f);
            }
            if (firstIncomingWarning != null)
            {
                float opacity = WarningOpacity(18f);
                SetWarningOpacity(firstIncomingWarning, opacity);
                if (secondIncomingWarning != null) SetWarningOpacity(secondIncomingWarning, opacity);
                warningTimer -= Time.deltaTime;
                if (warningTimer <= 0f) SpawnWarnedBlocks();
            }
            UpdateVentState();
            collectibleSpawnCooldown = Mathf.Max(0f, collectibleSpawnCooldown - Time.deltaTime);
            if (endlessMode) TrySpawnPowerup();
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f && firstIncomingWarning == null && ventWarning == null && activeVent == null)
            {
                if (endlessMode) PlanEndlessWave();
                PrepareBlockWarning();
                spawnTimer = ActiveLevel.spawnInterval;
            }
            if ((endlessMode || !IsPerformanceStarWorld && gemsCollected < GemGoal) && gem == null && powerup == null)
            {
                gemSpawnTimer -= Time.deltaTime;
                if (gemSpawnTimer <= 0f && collectibleSpawnCooldown <= 0f)
                {
                    TrySpawnGem();
                    gemSpawnTimer = 0.3f;
                    if (gem != null) collectibleSpawnCooldown = 1f;
                }
            }
            if (!endlessMode && !IsPerformanceStarWorld && checkpoint == null && checkpointsCollected < CheckpointGoal)
            {
                checkpointSpawnTimer -= Time.deltaTime;
                if (checkpointSpawnTimer <= 0f && collectibleSpawnCooldown <= 0f)
                {
                    TrySpawnCheckpoint();
                    checkpointSpawnTimer = 0.4f;
                    if (checkpoint != null) collectibleSpawnCooldown = 1f;
                }
            }
        }

        private bool TryBeginVentWarning()
        {
            float[] lanes = { -1.8f, -0.6f, 0.6f, 1.8f };
            int start = Random.Range(0, lanes.Length);
            for (int i = 0; i < lanes.Length; i++)
            {
                float x = lanes[(start + i) % lanes.Length];
                if (!HasSafeRoute(float.NaN, float.NaN, float.NaN, 0f, 0f, 0f,
                    plannedVentX: x, plannedVentStart: VentWarningSeconds, plannedVentDuration: VentActiveSeconds)) continue;
                if (endlessMode && FallingCollectible != null)
                {
                    Vector3 collectiblePosition = FallingCollectible.transform.position;
                    float arrival = (collectiblePosition.y - PlayerY) / GemFallSpeed;
                    if (arrival > 0.2f && !HasSafeRoute(float.NaN, float.NaN, collectiblePosition.x,
                        Mathf.Max(0.2f, arrival - 0.12f), arrival + 0.12f, 0.5f,
                        plannedVentX: x, plannedVentStart: VentWarningSeconds, plannedVentDuration: VentActiveSeconds)) continue;
                }
                ventLaneX = x;
                ventWarning = MakeSprite("VolcanoVentWarning", new Vector2(x, -4.0f), new Vector2(0.20f, 0.70f), new Color(1f, 0.46f, 0.08f, 0.8f), 4);
                AddVentCrack(ventWarning.transform, new Vector2(-0.20f, 0.18f), new Vector2(0.38f, 0.08f), -25f);
                AddVentCrack(ventWarning.transform, new Vector2(0.18f, -0.12f), new Vector2(0.38f, 0.08f), 25f);
                ventWarningTimer = VentWarningSeconds;
                return true;
            }
            return false;
        }

        private void AddVentCrack(Transform parent, Vector2 localPosition, Vector2 size, float angle)
        {
            GameObject crack = MakeSprite("VentCrack", parent.position, size, new Color(1f, 0.80f, 0.25f), 5);
            crack.transform.SetParent(parent, false);
            crack.transform.localPosition = localPosition;
            crack.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void UpdateVentState()
        {
            if (ventWarning != null)
            {
                ventWarningTimer -= Time.deltaTime;
                SetWarningOpacity(ventWarning, WarningOpacity(16f));
                if (ventWarningTimer <= 0f)
                {
                    Destroy(ventWarning);
                    ventWarning = null;
                    activeVent = MakeSprite("LavaEruption", new Vector2(ventLaneX, PlayerY), new Vector2(0.78f, 1.55f), new Color(1f, 0.25f, 0.025f), 3);
                    var collider = activeVent.AddComponent<BoxCollider2D>();
                    collider.isTrigger = true;
                    activeVent.AddComponent<EruptionHazard>();
                    AddVentFlame(activeVent.transform, -0.18f, 0.14f);
                    AddVentFlame(activeVent.transform, 0.16f, 0.28f);
                    activeVentTimer = VentActiveSeconds;
                    ventCooling = false;
                }
            }

            if (activeVent == null) return;
            if (!ventCooling)
            {
                activeVentTimer -= Time.deltaTime;
                if (activeVentTimer <= 0f)
                {
                    var collider = activeVent.GetComponent<Collider2D>();
                    if (collider != null) collider.enabled = false;
                    activeVent.GetComponent<SpriteRenderer>().color = new Color(0.35f, 0.16f, 0.10f, 0.75f);
                    ventCooling = true;
                    ventCoolingTimer = 0.35f;
                }
            }
            else
            {
                ventCoolingTimer -= Time.deltaTime;
                if (ventCoolingTimer <= 0f)
                {
                    Destroy(activeVent);
                    activeVent = null;
                    ventCooling = false;
                    HazardPassed();
                }
            }
        }

        private void AddVentFlame(Transform parent, float x, float height)
        {
            GameObject flame = MakeSprite("LavaFlame", parent.position, new Vector2(0.22f, height), new Color(1f, 0.78f, 0.20f), 4);
            flame.transform.SetParent(parent, false);
            flame.transform.localPosition = new Vector3(x, 0.15f, -0.01f);
        }

        private void ClearWorldHazards()
        {
            if (ventWarning != null) Destroy(ventWarning);
            if (activeVent != null) Destroy(activeVent);
            ventWarning = null;
            activeVent = null;
            ventWarningTimer = 0f;
            activeVentTimer = 0f;
            ventCoolingTimer = 0f;
            ventCooling = false;
        }

        private void FixedUpdate()
        {
            if (state != State.Playing) return;
            float movementStep = slowTimeRemaining > 0f ? Time.fixedUnscaledDeltaTime : Time.fixedDeltaTime;
            horizontalVelocity = Mathf.MoveTowards(horizontalVelocity, moveDirection * 5f, 35f * movementStep);
            float x = Mathf.Clamp(playerBody.position.x + horizontalVelocity * movementStep, -ArenaHalfWidth + PlayerHalfWidth, ArenaHalfWidth - PlayerHalfWidth);
            playerBody.MovePosition(new Vector2(x, PlayerY));
            MoveGem(x);
            MovePowerup(x);
            CollectCheckpoint(x);
        }

        private void TrySpawnGem()
        {
            if (!TryFindCollectibleLane(out float x)) return;
            Color gemColor = endlessMode ? EndlessGemColors[EndlessSectorIndex] : new Color(1f, 0.80f, 0.08f);
            gem = MakeSprite(endlessMode ? "NeonGem" : "Gem", new Vector2(x, 6.6f), new Vector2(0.60f, 0.60f), gemColor, 3);
            gem.GetComponent<SpriteRenderer>().sprite = gemSprite;
        }

        private bool TryFindCollectibleLane(out float lane)
        {
            int start = Random.Range(0, 22);
            for (int i = 0; i < 22; i++)
            {
                float x = -2.1f + ((start + i) % 22) * 0.2f;
                bool clear = true;
                foreach (var block in blocks)
                {
                    if (block != null && Mathf.Abs(block.transform.position.x - x) < GemBlockSeparation)
                    {
                        clear = false;
                        break;
                    }
                }
                if (!clear || !HasSafeRoute(float.NaN, float.NaN, x, 2.4f, 2.7f, 0.5f)) continue;
                lane = x;
                return true;
            }
            lane = 0f;
            return false;
        }

        private void MoveGem(float playerX)
        {
            if (gem == null) return;
            CollectibleMotion result = MoveFallingCollectible(gem, playerX, gemMagnetRemaining > 0f);
            if (result == CollectibleMotion.Caught)
            {
                Destroy(gem);
                gem = null;
                gemsCollected++;
                runGemsCollected++;
                AddCosmeticGems(1);
                PlayGameplaySound(GameplaySound.Collect);
                gemSpawnTimer = 2.5f;
                UpdateScore();
            }
            else if (result == CollectibleMotion.Missed)
            {
                Destroy(gem);
                gem = null;
                gemSpawnTimer = 1.5f;
            }
        }

        private void TrySpawnCheckpoint()
        {
            for (int i = 0; i < CheckpointPositions.Length; i++)
            {
                float x = CheckpointPositions[(checkpointsCollected + i) % CheckpointPositions.Length];
                if (Mathf.Abs(x - playerBody.position.x) < 0.65f) continue;
                if (!HasSafeRoute(float.NaN, float.NaN, x, 0.4f, 3.8f, 0.42f)) continue;
                Color ringColor = levelIndex >= LevelsPerWorld ? new Color(0.08f, 0.38f, 0.88f) : new Color(0.12f, 0.62f, 1f);
                checkpoint = MakeSprite("Checkpoint", new Vector2(x, -3.95f), new Vector2(0.85f, 0.45f), ringColor, 1);
                checkpoint.GetComponent<SpriteRenderer>().sprite = checkpointSprite;
                return;
            }
        }

        private void ClearCollectibles()
        {
            if (gem != null) Destroy(gem);
            if (checkpoint != null) Destroy(checkpoint);
            gem = null;
            checkpoint = null;
        }

        private void CollectCheckpoint(float playerX)
        {
            if (checkpoint == null || Mathf.Abs(playerX - checkpoint.transform.position.x) > 0.52f) return;
            Destroy(checkpoint);
            checkpoint = null;
            checkpointsCollected++;
            PlayGameplaySound(GameplaySound.Collect);
            checkpointSpawnTimer = 3f;
            UpdateScore();
        }

        private void ReadInput()
        {
            moveDirection = 0;
            var touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                foreach (var touch in touchscreen.touches)
                {
                    int id = touch.touchId.ReadValue();
                    bool down = touch.press.isPressed;
                    if (touch.press.wasPressedThisFrame && controllingTouch < 0 && touch.position.ReadValue().y < Screen.height * 0.75f)
                        controllingTouch = id;
                    if (id == controllingTouch && down)
                    {
                        moveDirection = touch.position.ReadValue().x < Screen.width * 0.5f ? -1 : 1;
                        return;
                    }
                }
                controllingTouch = -1;
            }
            var mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame && mouse.position.ReadValue().y < Screen.height * 0.75f) mouseControls = true;
                if (!mouse.leftButton.isPressed) mouseControls = false;
                if (mouseControls) moveDirection = mouse.position.ReadValue().x < Screen.width * 0.5f ? -1 : 1;
            }
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) moveDirection = -1;
                if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) moveDirection = 1;
                if (keyboard.escapeKey.wasPressedThisFrame) Pause();
            }
        }

        private void PrepareBlockWarning()
        {
            waveNumber++;
            LevelDefinition level = ActiveLevel;
            if (level.ventEvery > 0 && waveNumber % level.ventEvery == 0 && TryBeginVentWarning()) return;

            if (level.tumbleweedEvery > 0 && waveNumber % level.tumbleweedEvery == 0)
            {
                bool pairedTumbleweeds = endlessMode ? score >= 90 : levelIndex >= 26;
                int direction = waveNumber % 2 == 0 ? 1 : -1;
                float firstX = TumbleweedStartX(direction);
                if (pairedTumbleweeds)
                {
                    float secondX = TumbleweedStartX(-direction);
                    if (CanSpawnPattern(firstX, secondX, false, 1, false, 1, true, direction, true, -direction))
                    {
                        BeginIncomingWarning(firstX, secondX, false, 1, false, 1, true, direction, true, -direction);
                        return;
                    }
                }
                else if (CanSpawnPattern(firstX, float.NaN, false, 1, false, 1, true, direction))
                {
                    BeginIncomingWarning(firstX, float.NaN, false, 1, false, 1, true, direction);
                    return;
                }
            }

            bool slidingWave = level.slidingEvery > 0 && waveNumber % level.slidingEvery == 0;
            int slideDirection = waveNumber % 2 == 0 ? 1 : -1;
            int missionPairInterval = levelIndex < LevelsPerWorld ? 4 : 6;
            bool pairedWave = endlessMode ? IsEndlessPairWave() : levelIndex >= 2 && waveNumber % missionPairInterval == 0;
            if (!slidingWave && pairedWave && CanSpawnPattern(-1.5f, 1.5f))
            {
                BeginIncomingWarning(-1.5f, 1.5f);
                return;
            }

            float range = level.spawnRange;
            float start = Random.Range(0f, 1f);
            for (int i = 0; i < 16; i++)
            {
                float fraction = Mathf.Repeat(start + i / 16f, 1f);
                float x = Mathf.Lerp(-range, range, fraction);
                if (!CanSpawnPattern(x, float.NaN, slidingWave, slideDirection)) continue;
                BeginIncomingWarning(x, float.NaN, slidingWave, slideDirection);
                return;
            }
        }

        private void BeginIncomingWarning(float first, float second, bool firstSlides = false, int firstDirection = 1,
            bool secondSlides = false, int secondDirection = 1, bool firstTumbleweed = false, int firstTumbleDirection = 1,
            bool secondTumbleweed = false, int secondTumbleDirection = 1)
        {
            firstWarningSlides = firstSlides;
            secondWarningSlides = secondSlides;
            firstWarningDirection = firstTumbleweed ? firstTumbleDirection : firstDirection;
            secondWarningDirection = secondTumbleweed ? secondTumbleDirection : secondDirection;
            firstWarningTumbleweed = firstTumbleweed;
            secondWarningTumbleweed = secondTumbleweed;
            firstIncomingWarning = MakeSprite("IncomingBlockWarning", new Vector2(first, 5.45f),
                new Vector2(firstSlides ? 1.80f : 0.90f, 0.16f), firstSlides ? new Color(0.08f, 0.42f, 0.95f) :
                    firstTumbleweed ? new Color(0.84f, 0.52f, 0.19f) : new Color(1f, 0.30f, 0.08f), 4);
            if (!float.IsNaN(second))
                secondIncomingWarning = MakeSprite("IncomingBlockWarning", new Vector2(second, 5.45f),
                    new Vector2(secondSlides ? 1.80f : 0.90f, 0.16f), secondSlides ? new Color(0.08f, 0.42f, 0.95f) :
                        secondTumbleweed ? new Color(0.84f, 0.52f, 0.19f) : new Color(1f, 0.30f, 0.08f), 4);
            if (firstTumbleweed) firstTumbleweedPath = MakeTumbleweedPath(firstTumbleDirection);
            if (secondTumbleweed) secondTumbleweedPath = MakeTumbleweedPath(secondTumbleDirection);
            warningTimer = WarningDuration(firstTumbleweed || secondTumbleweed);
        }

        private GameObject MakeTumbleweedPath(int direction)
        {
            Vector2 start = new Vector2(TumbleweedStartX(direction), 6.6f);
            Vector2 end = new Vector2(start.x + direction * TumbleweedHorizontalSpeed * 3f, -6.0f);
            Vector2 delta = end - start;
            GameObject path = MakeSprite("TumbleweedPathWarning", (start + end) * 0.5f,
                new Vector2(0.12f, delta.magnitude), new Color(0.78f, 0.48f, 0.18f, 0.45f), 3);
            path.transform.rotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
            return path;
        }

        private void SpawnWarnedBlocks()
        {
            float first = firstIncomingWarning.transform.position.x;
            bool hasSecond = secondIncomingWarning != null;
            float second = hasSecond ? secondIncomingWarning.transform.position.x : float.NaN;
            bool firstSlides = firstWarningSlides;
            bool secondSlides = secondWarningSlides;
            int firstDirection = firstWarningDirection;
            int secondDirection = secondWarningDirection;
            bool firstTumbleweed = firstWarningTumbleweed;
            bool secondTumbleweed = secondWarningTumbleweed;
            ClearIncomingWarning();
            CreateBlock(first, firstSlides, firstDirection, firstTumbleweed);
            if (hasSecond) CreateBlock(second, secondSlides, secondDirection, secondTumbleweed);
        }

        private void ClearIncomingWarning()
        {
            if (firstIncomingWarning != null) Destroy(firstIncomingWarning);
            if (secondIncomingWarning != null) Destroy(secondIncomingWarning);
            if (firstTumbleweedPath != null) Destroy(firstTumbleweedPath);
            if (secondTumbleweedPath != null) Destroy(secondTumbleweedPath);
            firstIncomingWarning = null;
            secondIncomingWarning = null;
            firstTumbleweedPath = null;
            secondTumbleweedPath = null;
            firstWarningSlides = false;
            secondWarningSlides = false;
            firstWarningDirection = 1;
            secondWarningDirection = 1;
            firstWarningTumbleweed = false;
            secondWarningTumbleweed = false;
            warningTimer = 0f;
        }

        private bool CanSpawnPattern(float first, float second, bool firstSlides = false, int firstDirection = 1,
            bool secondSlides = false, int secondDirection = 1, bool firstTumbleweed = false, int firstTumbleDirection = 1,
            bool secondTumbleweed = false, int secondTumbleDirection = 1)
        {
            GameObject collectible = FallingCollectible;
            if (collectible != null && (Mathf.Abs(collectible.transform.position.x - first) < GemBlockSeparation ||
                (!float.IsNaN(second) && Mathf.Abs(collectible.transform.position.x - second) < GemBlockSeparation))) return false;
            if (!HasSafeRoute(first, second, float.NaN, 0f, 0f, 0f, firstSlides, firstDirection, secondSlides, secondDirection,
                firstTumbleweed, firstTumbleDirection, secondTumbleweed, secondTumbleDirection)) return false;

            if (collectible != null)
            {
                float time = (collectible.transform.position.y - PlayerY) / GemFallSpeed;
                if (time > 0.2f && !HasSafeRoute(first, second, collectible.transform.position.x,
                    Mathf.Max(0.2f, time - 0.12f), time + 0.12f, 0.5f, firstSlides, firstDirection, secondSlides, secondDirection,
                    firstTumbleweed, firstTumbleDirection, secondTumbleweed, secondTumbleDirection)) return false;
            }
            if (checkpoint != null && !HasSafeRoute(first, second, checkpoint.transform.position.x,
                0.4f, 3.8f, 0.42f, firstSlides, firstDirection, secondSlides, secondDirection,
                firstTumbleweed, firstTumbleDirection, secondTumbleweed, secondTumbleDirection)) return false;
            return true;
        }

        // Search conservative positions through time, including obstacles already in flight.
        private bool HasSafeRoute(float first, float second, float goal, float goalStart, float goalEnd, float goalRadius,
            bool firstSlides = false, int firstDirection = 1, bool secondSlides = false, int secondDirection = 1,
            bool firstTumbleweed = false, int firstTumbleDirection = 1, bool secondTumbleweed = false, int secondTumbleDirection = 1,
            float plannedVentX = float.NaN, float plannedVentStart = 0f, float plannedVentDuration = 0f)
        {
            bool hasGoal = !float.IsNaN(goal);
            float limit = ArenaHalfWidth - PlayerHalfWidth;
            float spacing = 2f * limit / (SafetyCells - 1);
            var reachable = new bool[SafetyCells, 2];
            var next = new bool[SafetyCells, 2];
            int initial = Mathf.Clamp(Mathf.RoundToInt((playerBody.position.x + limit) / spacing), 0, SafetyCells - 1);
            reachable[initial, hasGoal ? 0 : 1] = true;
            float warningLead = endlessMode ? WarningDuration(firstTumbleweed || secondTumbleweed) : 0f;

            for (int step = 1; step <= SafetySteps; step++)
            {
                System.Array.Clear(next, 0, next.Length);
                float time = step * SafetyStep;
                for (int cell = 0; cell < SafetyCells; cell++)
                {
                    float x = -limit + cell * spacing;
                    if (IsHazardAt(x, time, first, second, firstSlides, firstDirection, secondSlides, secondDirection,
                        firstTumbleweed, firstTumbleDirection, secondTumbleweed, secondTumbleDirection,
                        plannedVentX, plannedVentStart, plannedVentDuration, warningLead)) continue;
                    bool touchesGoal = hasGoal && time >= goalStart && time <= goalEnd && Mathf.Abs(x - goal) <= goalRadius;
                    int reach = step <= 2 ? 0 : 2;
                    for (int previous = Mathf.Max(0, cell - reach); previous <= Mathf.Min(SafetyCells - 1, cell + reach); previous++)
                    {
                        if (reachable[previous, 1]) next[cell, 1] = true;
                        if (reachable[previous, 0]) next[cell, touchesGoal ? 1 : 0] = true;
                    }
                }
                var swap = reachable;
                reachable = next;
                next = swap;
            }

            for (int cell = 0; cell < SafetyCells; cell++)
                if (reachable[cell, 1]) return true;
            return false;
        }

        private bool IsHazardAt(float playerX, float time, float first, float second,
            bool firstSlides = false, int firstDirection = 1, bool secondSlides = false, int secondDirection = 1,
            bool firstTumbleweed = false, int firstTumbleDirection = 1, bool secondTumbleweed = false, int secondTumbleDirection = 1,
            float plannedVentX = float.NaN, float plannedVentStart = 0f, float plannedVentDuration = 0f, float warningLead = 0f)
        {
            foreach (var block in blocks)
            {
                if (block != null && HazardIntersects(playerX, time, block.PositionXAt(time),
                    block.transform.position.y, block.Speed)) return true;
            }
            float fallingTime = time - warningLead;
            if (fallingTime >= 0f && !float.IsNaN(first))
            {
                float speed = ActiveLevel.blockSpeed;
                float firstX = firstTumbleweed ? first + firstTumbleDirection * TumbleweedHorizontalSpeed * fallingTime :
                    firstSlides ? PlannedSlideX(first, firstDirection, fallingTime) : first;
                float secondX = secondTumbleweed ? second + secondTumbleDirection * TumbleweedHorizontalSpeed * fallingTime :
                    secondSlides ? PlannedSlideX(second, secondDirection, fallingTime) : second;
                if (HazardIntersects(playerX, fallingTime, firstX, 6.6f, speed, firstTumbleweed ? 0.38f : 0.425f) ||
                    (!float.IsNaN(second) && HazardIntersects(playerX, fallingTime, secondX, 6.6f, speed, secondTumbleweed ? 0.38f : 0.425f))) return true;
            }
            if (!float.IsNaN(ventWarningXFor(time, plannedVentX, plannedVentStart, plannedVentDuration)))
            {
                float ventX = ventWarningXFor(time, plannedVentX, plannedVentStart, plannedVentDuration);
                if (Mathf.Abs(playerX - ventX) < 0.88f) return true;
            }
            if (activeVent != null && !ventCooling && time < activeVentTimer && Mathf.Abs(playerX - ventLaneX) < 0.88f) return true;
            if (ventWarning != null && time >= ventWarningTimer && time <= ventWarningTimer + VentActiveSeconds &&
                Mathf.Abs(playerX - ventLaneX) < 0.88f) return true;
            return false;
        }

        private static float ventWarningXFor(float time, float plannedX, float plannedStart, float plannedDuration)
        {
            return !float.IsNaN(plannedX) && time >= plannedStart && time <= plannedStart + plannedDuration ? plannedX : float.NaN;
        }

        private static float TumbleweedStartX(int direction) { return direction >= 0 ? -2.7f : 2.7f; }

        private float PlannedSlideX(float startX, int direction, float time)
        {
            CalculateSlideBounds(startX, out float minX, out float maxX);
            return PredictSlidingX(startX, direction, time, ActiveLevel.slideSpeed, minX, maxX);
        }

        private static void CalculateSlideBounds(float startX, out float minX, out float maxX)
        {
            const float blockHalfWidth = 0.425f;
            const float slideReach = 0.85f;
            float limit = ArenaHalfWidth - blockHalfWidth;
            minX = Mathf.Max(-limit, startX - slideReach);
            maxX = Mathf.Min(limit, startX + slideReach);
        }

        internal static float PredictSlidingX(float currentX, int direction, float time, float speed, float minX, float maxX)
        {
            float width = maxX - minX;
            if (speed <= 0f || time <= 0f || width <= 0.001f) return currentX;
            float offset = currentX - minX;
            float phase = direction >= 0 ? offset : 2f * width - offset;
            phase = Mathf.Repeat(phase + speed * time, 2f * width);
            return minX + (phase <= width ? phase : 2f * width - phase);
        }

        internal static int PredictSlidingDirection(float currentX, int direction, float time, float speed, float minX, float maxX)
        {
            float width = maxX - minX;
            if (speed <= 0f || width <= 0.001f) return direction;
            float offset = currentX - minX;
            float phase = direction >= 0 ? offset : 2f * width - offset;
            phase = Mathf.Repeat(phase + speed * time, 2f * width);
            return phase < width ? 1 : -1;
        }

        private static bool HazardIntersects(float playerX, float time, float blockX, float blockY, float speed, float blockHalfWidth = 0.425f)
        {
            float predictedY = blockY - speed * time;
            return Mathf.Abs(predictedY - PlayerY) < 0.805f + speed * SafetyStep &&
                Mathf.Abs(blockX - playerX) < PlayerHalfWidth + blockHalfWidth + 0.155f;
        }

        private void CreateBlock(float x, bool slides = false, int slideDirection = 1, bool tumbleweed = false)
        {
            if (FallingCollectible != null && Mathf.Abs(FallingCollectible.transform.position.x - x) < GemBlockSeparation) return;
            int world = endlessMode ? EndlessThemeIndex : levelIndex / LevelsPerWorld;
            Color blockColor = world >= 4
                ? (slides ? new Color(0.15f, 0.92f, 1f) : world == 6 ? new Color(1f, 0.56f, 0.18f) : world == 7 ? new Color(0.20f, 0.92f, 0.52f) : world == 8 ? new Color(0.96f, 0.36f, 1f) : new Color(0.93f, 0.24f, 0.82f))
                : world == 1
                ? (slides ? new Color(0.12f, 0.48f, 0.88f) : new Color(0.17f, 0.30f, 0.52f))
                : world == 2 ? new Color(0.48f, 0.27f, 0.12f)
                : world == 3 ? new Color(0.30f, 0.20f, 0.24f)
                : new Color(0.54f, 0.30f, 0.16f);
            float hazardSize = tumbleweed ? 0.76f : 0.85f;
            var obj = MakeSprite(tumbleweed ? "DesertTumbleweed" : slides ? "SlidingIceBlock" : "Block",
                new Vector2(x, 6.6f), new Vector2(hazardSize, hazardSize), tumbleweed ? Color.white : blockColor, 1);
            if (tumbleweed) obj.GetComponent<SpriteRenderer>().sprite = tumbleweedSprite;
            if (slides)
            {
                var stripe = new GameObject("SlideStripe");
                stripe.transform.SetParent(obj.transform, false);
                stripe.transform.localScale = new Vector3(0.70f, 0.12f, 0.1f);
                stripe.transform.localPosition = new Vector3(0f, 0f, -0.01f);
                var stripeRenderer = stripe.AddComponent<SpriteRenderer>();
                stripeRenderer.sprite = square;
                stripeRenderer.color = new Color(0.80f, 0.97f, 1f);
                stripeRenderer.sortingOrder = 2;
            }
            var body = obj.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            if (tumbleweed) obj.AddComponent<CircleCollider2D>().isTrigger = true;
            else obj.AddComponent<BoxCollider2D>().isTrigger = true;
            var block = obj.AddComponent<FallingBlock>();
            CalculateSlideBounds(x, out float minX, out float maxX);
            float slideSpeed = slides ? ActiveLevel.slideSpeed : 0f;
            float tumbleSpeed = tumbleweed ? slideDirection * TumbleweedHorizontalSpeed : 0f;
            block.Initialize(this, body, ActiveLevel.blockSpeed, slideSpeed, slideDirection, minX, maxX,
                tumbleweed, tumbleSpeed);
            blocks.Add(block);
        }

        public void BlockPassed(FallingBlock block)
        {
            HazardPassed();
        }

        private void HazardPassed()
        {
            if (state != State.Playing) return;
            score++;
            if (endlessMode && score % 30 == 0) ApplyWorldTheme(EndlessThemeIndex);
            if (endlessMode && score > EndlessBest)
            {
                PlayerPrefs.SetInt("BlockDodge.Endless.Best." + endlessDifficulty, score);
                PlayerPrefs.Save();
            }
            UpdateScore();
            if (endlessMode) return;
            if (!IsPerformanceStarWorld)
            {
                if (score >= levels[levelIndex].target) CompleteLevel();
                return;
            }

            int stars = PerformanceStarsAtScore(score);
            SaveBestStars(levelIndex, stars);
            if (score >= StarThreshold(levelIndex, 3)) FinishPerformanceLevel(3);
            else if (score == StarThreshold(levelIndex, 2)) ShowPerformanceStarChoice(2);
            else if (score == levels[levelIndex].target) ShowPerformanceStarChoice(1);
        }

        private void ShowPerformanceStarChoice(int stars)
        {
            state = State.BonusChoice;
            ClearInput();
            ClearIncomingWarning();
            pauseButton.SetActive(false);
            string nextGoal = stars == 1
                ? "Continue for 2 stars at " + StarThreshold(levelIndex, 2) + " dodges."
                : "Continue for 3 stars at " + StarThreshold(levelIndex, 3) + " dodges.";
            string detail = "You earned " + stars + " star" + (stars == 1 ? "" : "s") + ".\n" + nextGoal +
                "\nHighest result: " + Mathf.Max(BestStars(levelIndex), stars) + " / 3 stars.";
            string continueLabel = stars == 1 ? "CONTINUE" : "GO FOR 3 STARS";
            ShowOverlay(stars == 1 ? "LEVEL GOAL REACHED" : "2 STARS REACHED", detail,
                "FINISH LEVEL", () => FinishPerformanceLevel(stars), continueLabel, ContinueBonusRun, "MAP", ShowMap);
        }

        private void ContinueBonusRun()
        {
            state = State.Playing;
            overlay.SetActive(false);
            pauseButton.SetActive(true);
            ClearInput();
        }

        private void FinishPerformanceLevel(int stars)
        {
            SaveBestStars(levelIndex, stars);
            PlayGameplaySound(GameplaySound.Clear);
            state = State.Complete;
            ClearInput();
            ClearIncomingWarning();
            ClearWorldHazards();
            pauseButton.SetActive(false);
            int best = BestStars(levelIndex);
            bool completedWorld = (levelIndex + 1) % LevelsPerWorld == 0;
            int nextWorld = levelIndex / LevelsPerWorld + 1;
            string title = completedWorld ? WorldNames[levelIndex / LevelsPerWorld].ToUpperInvariant() + " COMPLETE" : "LEVEL COMPLETE";
            string message = completedWorld && nextWorld < WorldNames.Length
                ? "\n" + WorldNames[nextWorld] + " preview is now unlocked!"
                : completedWorld ? "\nYou cleared all 10 " + WorldNames[levelIndex / LevelsPerWorld] + " levels!" : "";
            string detail = "Run stars: " + stars + " / 3\nBest stars: " + best + " / 3\nDodged " + score + " hazards." + message;
            if (levelIndex + 1 < levels.Length)
                ShowOverlay(title, detail, "NEXT LEVEL", NextLevel, "REPLAY", StartRun, "MAP", ShowMap);
            else
                ShowOverlay(title, detail, "MAP", ShowMap, "REPLAY", StartRun);
        }

        private void CompleteLevel()
        {
            state = State.Complete;
            PlayGameplaySound(GameplaySound.Clear);
            ClearInput();
            ClearIncomingWarning();
            pauseButton.SetActive(false);
            int stars = 1 + (gemsCollected >= GemGoal ? 1 : 0) + (checkpointsCollected >= CheckpointGoal ? 1 : 0);
            if (stars > BestStars(levelIndex))
            {
                PlayerPrefs.SetInt("BlockDodge.Level." + (levelIndex + 1) + ".Stars", stars);
                PlayerPrefs.Save();
            }
            string detail = "Stars: " + stars + " / 3\n" +
                (gemsCollected >= GemGoal ? "+" : "-") + " Gems: " + gemsCollected + "/" + GemGoal + "\n" +
                (checkpointsCollected >= CheckpointGoal ? "+" : "-") + " Checkpoints: " + checkpointsCollected + "/" + CheckpointGoal;
            bool completedWorld = (levelIndex + 1) % LevelsPerWorld == 0;
            string title = completedWorld ? WorldNames[levelIndex / LevelsPerWorld].ToUpperInvariant() + " COMPLETE" : "LEVEL COMPLETE";
            int nextWorld = levelIndex / LevelsPerWorld + 1;
            string worldMessage = completedWorld && nextWorld < WorldNames.Length
                ? "\n" + WorldNames[nextWorld] + " preview is now unlocked!"
                : completedWorld ? "\nYou cleared all 10 " + WorldNames[levelIndex / LevelsPerWorld] + " levels!" : "";
            if (levelIndex + 1 < levels.Length)
                ShowOverlay(title, detail + worldMessage, "NEXT LEVEL", NextLevel, "REPLAY", StartRun, "MAP", ShowMap);
            else
                ShowOverlay(title, detail + worldMessage, "MAP", ShowMap, "REPLAY", StartRun);
        }

        private void NextLevel()
        {
            levelIndex++;
            ShowReady();
        }
        public void RemoveBlock(FallingBlock block) { blocks.Remove(block); Destroy(block.gameObject); }
        public bool IsPlaying => state == State.Playing;
        public void Hit(Collider2D hazard = null)
        {
            if (state != State.Playing) return;
            if (endlessMode && TryAbsorbEndlessHit(hazard)) return;
            PlayGameplaySound(GameplaySound.Impact);
            if (vibrationEnabled) Handheld.Vibrate();
            if (endlessMode)
            {
                state = State.GameOver;
                Time.timeScale = 1f;
                ResetEndlessPowerups();
                ClearInput(); ClearIncomingWarning(); ClearWorldHazards(); ClearCollectibles(); pauseButton.SetActive(false);
                ShowEndlessResults();
                return;
            }
            int stars = IsPerformanceStarWorld ? PerformanceStarsAtScore(score) : 0;
            if (stars > 0) SaveBestStars(levelIndex, stars);
            state = State.GameOver; ClearInput(); ClearIncomingWarning(); ClearWorldHazards(); pauseButton.SetActive(false);
            if (IsPerformanceStarWorld)
            {
                string detail = stars > 0
                    ? "Run ended at " + score + " dodges. Best stars saved: " + BestStars(levelIndex) + " / 3."
                    : "Run ended at " + score + " dodges. Reach " + levels[levelIndex].target + " to clear this level.";
                if (IsUnlocked(levelIndex + 1) && levelIndex + 1 < levels.Length)
                    ShowOverlay("RUN OVER", detail, "NEXT LEVEL", NextLevel, "REPLAY", StartRun, "MAP", ShowMap);
                else
                    ShowOverlay("RUN OVER", detail, "PLAY AGAIN", StartRun, "MAP", ShowMap);
                return;
            }
            ShowOverlay("GAME OVER", "Blocks dodged: " + score, "PLAY AGAIN", StartRun, "MAP", ShowMap);
        }
        private void Pause()
        {
            if (state != State.Playing) return;
            state = State.Paused; ClearInput(); Time.timeScale = 0f; pauseButton.SetActive(false);
            if (endlessMode)
                ShowOverlay("PAUSED", "Take your time.", "RESUME", Resume, "RESTART", StartRun, "DIFFICULTIES", ShowEndlessDifficulty);
            else
                ShowOverlay("PAUSED", "Take your time.", "RESUME", Resume, "RESTART", StartRun, "MAP", ShowMap);
        }
        private void Resume()
        {
            Time.timeScale = slowTimeRemaining > 0f ? SlowTimeScale : 1f;
            ClearInput();
            state = State.Playing;
            overlay.SetActive(false);
            pauseButton.SetActive(true);
        }
        private void ClearInput() { controllingTouch = -1; mouseControls = false; moveDirection = 0; horizontalVelocity = 0; }
        private void OnApplicationPause(bool paused) { if (paused) Pause(); }
        private void OnApplicationFocus(bool focused) { if (!focused && Application.isPlaying) Pause(); }
        private void OnDestroy()
        {
            Time.timeScale = 1f;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
            if (square != null) Destroy(square);
            if (gemSprite != null) { Destroy(gemSprite.texture); Destroy(gemSprite); }
            if (checkpointSprite != null) { Destroy(checkpointSprite.texture); Destroy(checkpointSprite); }
            if (tumbleweedSprite != null) { Destroy(tumbleweedSprite.texture); Destroy(tumbleweedSprite); }
            DestroyPowerupSprites();
            DestroyGameplayAudio();
            ReleaseMainMenuDecoration();
        }
    }

    public sealed class PlayerHit : MonoBehaviour
    {
        public PrototypeGame Game { get; set; }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<FallingBlock>() != null || other.GetComponent<EruptionHazard>() != null)
            {
                Game.Hit(other);
            }
        }
    }

    public sealed class EruptionHazard : MonoBehaviour { }

    public sealed class FallingBlock : MonoBehaviour
    {
        private PrototypeGame game;
        private Rigidbody2D body;
        private bool scored;
        private float speed;
        private float slideSpeed;
        private float slideMinX;
        private float slideMaxX;
        private int slideDirection = 1;
        private bool tumbleweed;
        private float horizontalSpeed;
        public float Speed => speed;
        public void Initialize(PrototypeGame owner, Rigidbody2D rigidbody, float fallSpeed, float horizontalSlideSpeed,
            int direction, float minX, float maxX, bool isTumbleweed = false, float tumbleweedHorizontalSpeed = 0f)
        {
            game = owner; body = rigidbody; speed = fallSpeed;
            slideSpeed = horizontalSlideSpeed; slideDirection = direction;
            slideMinX = minX; slideMaxX = maxX;
            tumbleweed = isTumbleweed;
            horizontalSpeed = tumbleweedHorizontalSpeed;
        }
        public float PositionXAt(float seconds)
        {
            if (tumbleweed) return body.position.x + horizontalSpeed * seconds;
            return PrototypeGame.PredictSlidingX(body.position.x, slideDirection, seconds, slideSpeed, slideMinX, slideMaxX);
        }
        private void FixedUpdate()
        {
            if (!game.IsPlaying) return;
            float nextY = body.position.y - speed * Time.fixedDeltaTime;
            float nextX = PositionXAt(Time.fixedDeltaTime);
            if (tumbleweed) body.MoveRotation(body.rotation - horizontalSpeed * 150f * Time.fixedDeltaTime);
            if (slideSpeed > 0f)
                slideDirection = PrototypeGame.PredictSlidingDirection(body.position.x, slideDirection, Time.fixedDeltaTime, slideSpeed, slideMinX, slideMaxX);
            body.MovePosition(new Vector2(nextX, nextY));
            if (!scored && nextY < -4.45f) { scored = true; game.BlockPassed(this); }
            if (nextY < -6.5f) game.RemoveBlock(this);
        }
    }
}
