using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlockDodge
{
    public sealed class StartupScreen : MonoBehaviour
    {
        [SerializeField] private string menuScene = "Prototype";
        [SerializeField] private Texture2D backdrop;
        [SerializeField] private Texture2D title;
        [SerializeField] private Texture2D pigFrames;
        [SerializeField] private Rect titleRegion = new Rect(0f, 0f, 1f, 1f);
        [SerializeField] private Rect pigOpen = new Rect(0f, 0f, 0.5f, 1f);
        [SerializeField] private Rect pigBlink = new Rect(0.5f, 0f, 0.5f, 1f);

        private const float IdleLoopSeconds = 5.04f;
        private const float BlinkStart = 2.23f;
        private const float BlinkDuration = 0.14f;
        private const float MinimumDisplaySeconds = 8f;
        private const float FillSpeed = 1.9f;
        private const float FadeSeconds = 0.30f;
        private const float GroundY = 0.205f;
        private static readonly Color Night = new Color(0.055f, 0.095f, 0.19f);
        private static readonly Vector2[] FireflyPositions =
        {
            new Vector2(0.12f, 0.67f), new Vector2(0.86f, 0.64f),
            new Vector2(0.17f, 0.43f), new Vector2(0.89f, 0.38f),
            new Vector2(0.30f, 0.56f)
        };

        private readonly UnityEngine.UI.RawImage[] fireflies = new UnityEngine.UI.RawImage[FireflyPositions.Length];
        private readonly UnityEngine.UI.RawImage[] mist = new UnityEngine.UI.RawImage[2];
        private CanvasGroup overlay;
        private Camera startupCamera;
        private RectTransform safeArea;
        private RectTransform track;
        private RectTransform fill;
        private UnityEngine.UI.RawImage logo;
        private UnityEngine.UI.RawImage pig;
        private UnityEngine.UI.RawImage scenery;
        private TextMeshProUGUI loadingLabel;
        private Texture2D glowTexture;
        private Texture2D barTexture;
        private Sprite capsule;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;
        private float elapsed;
        private float targetProgress;
        private float shownProgress;
        private bool blinking;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            var cameraObject = new GameObject("Startup Camera", typeof(Camera));
            cameraObject.transform.SetParent(transform, false);
            startupCamera = cameraObject.GetComponent<Camera>();
            startupCamera.clearFlags = CameraClearFlags.SolidColor;
            startupCamera.backgroundColor = Night;
            startupCamera.cullingMask = 0;
            startupCamera.depth = -10f;
            startupCamera.useOcclusionCulling = false;

            var canvasObject = new GameObject("Loading Screen", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasGroup), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 900;
            overlay = canvasObject.GetComponent<CanvasGroup>();
            overlay.interactable = false;

            var scaler = canvasObject.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720f, 1280f);
            scaler.matchWidthOrHeight = 0.5f;

            var root = canvasObject.GetComponent<RectTransform>();
            scenery = AddArt(root, "Jungle at Dusk", backdrop, new Rect(0f, 0f, 1f, 1f));
            Stretch(scenery.rectTransform);
            scenery.raycastTarget = true;

            safeArea = AddRect(root, "Safe Area");
            glowTexture = CreateDecorationTexture(false);
            for (int i = 0; i < mist.Length; i++)
                mist[i] = AddArt(safeArea, "Drifting Mist " + (i + 1), glowTexture, new Rect(0f, 0f, 1f, 1f));
            for (int i = 0; i < fireflies.Length; i++)
                fireflies[i] = AddArt(safeArea, "Firefly " + (i + 1), glowTexture, new Rect(0f, 0f, 1f, 1f));

            logo = AddArt(safeArea, "Block Dodge Title", title, titleRegion);
            pig = AddArt(safeArea, "Pig", pigFrames, pigOpen);
            logo.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            pig.rectTransform.pivot = new Vector2(0.5f, 0f);

            var labelObject = new GameObject("Loading Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(safeArea, false);
            loadingLabel = labelObject.GetComponent<TextMeshProUGUI>();
            loadingLabel.text = "Loading...";
            loadingLabel.alignment = TextAlignmentOptions.Center;
            loadingLabel.fontStyle = FontStyles.Bold;
            loadingLabel.color = new Color(1f, 0.91f, 0.69f);
            loadingLabel.raycastTarget = false;

            barTexture = CreateDecorationTexture(true);
            capsule = Sprite.Create(barTexture, new Rect(0f, 0f, 32f, 32f), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(13f, 13f, 13f, 13f));
            track = AddBar(safeArea, "Loading Track", new Color(0.46f, 0.27f, 0.18f));
            var trough = AddBar(track, "Trough", new Color(0.17f, 0.13f, 0.20f));
            Stretch(trough);
            trough.offsetMin = new Vector2(3f, 3f);
            trough.offsetMax = new Vector2(-3f, -3f);
            fill = AddBar(trough, "Loading Progress", new Color(1f, 0.71f, 0.13f));
            Stretch(fill);
            UpdateBar();
            Layout();
            AnimatePoster();
        }

        private IEnumerator Start()
        {
            // Draw the poster once before asking Unity to prepare the menu scene.
            yield return null;
            if (!Application.CanStreamedLevelBeLoaded(menuScene))
            {
                loadingLabel.text = "Unable to load Block Dodge";
                Debug.LogError("Startup could not find the enabled menu scene: " + menuScene, this);
                yield break;
            }

            AsyncOperation load = SceneManager.LoadSceneAsync(menuScene, LoadSceneMode.Single);
            load.allowSceneActivation = false;
            while (load.progress < 0.9f)
            {
                targetProgress = Mathf.Clamp01(load.progress / 0.9f);
                yield return null;
            }

            targetProgress = 1f;
            while (elapsed < MinimumDisplaySeconds || shownProgress < 1f) yield return null;
            load.allowSceneActivation = true;
            yield return load;
            startupCamera.enabled = false;

            float fadeElapsed = 0f;
            while (fadeElapsed < FadeSeconds)
            {
                fadeElapsed += Time.unscaledDeltaTime;
                overlay.alpha = 1f - Mathf.SmoothStep(0f, 1f, fadeElapsed / FadeSeconds);
                yield return null;
            }
            Destroy(gameObject);
        }

        private void Update()
        {
            if (Screen.safeArea != lastSafeArea || lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height)
                Layout();

            elapsed += Time.unscaledDeltaTime;
            float timedProgress = Mathf.Clamp01(elapsed / MinimumDisplaySeconds);
            float availableProgress = Mathf.Min(timedProgress, targetProgress);
            shownProgress = Mathf.MoveTowards(shownProgress, availableProgress, FillSpeed * Time.unscaledDeltaTime);
            UpdateBar();
            AnimatePoster();
        }

        private void Layout()
        {
            if (Screen.width == 0 || Screen.height == 0) return;
            lastSafeArea = Screen.safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            safeArea.anchorMin = new Vector2(lastSafeArea.xMin / Screen.width, lastSafeArea.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(lastSafeArea.xMax / Screen.width, lastSafeArea.yMax / Screen.height);
            safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();

            float height = safeArea.rect.height;
            float width = Mathf.Min(safeArea.rect.width, height * 0.67f);
            if (backdrop != null)
            {
                float screenAspect = (float)Screen.width / Screen.height;
                float artAspect = (float)backdrop.width / backdrop.height;
                float visibleWidth = Mathf.Min(1f, screenAspect / artAspect);
                float visibleHeight = Mathf.Min(1f, artAspect / screenAspect);
                scenery.uvRect = new Rect((1f - visibleWidth) * 0.5f, (1f - visibleHeight) * GroundY, visibleWidth, visibleHeight);
            }
            FitArt(logo, new Vector2(0.5f, 0.784f), width * 0.83f, height * 0.24f);
            float safeGroundY = Mathf.Clamp01((GroundY * Screen.height - lastSafeArea.yMin) / Mathf.Max(1f, lastSafeArea.height));
            FitArt(pig, new Vector2(0.5f, safeGroundY), width * 0.62f, height * 0.34f);
            Place(loadingLabel.rectTransform, new Vector2(0.5f, 0.133f), new Vector2(width * 0.78f, height * 0.059f));
            loadingLabel.fontSize = Mathf.Clamp(height * 0.031f, 21f, 48f);
            loadingLabel.enableAutoSizing = true;
            loadingLabel.fontSizeMin = 16f;
            loadingLabel.fontSizeMax = loadingLabel.fontSize;
            float trackHeight = Mathf.Clamp(height * 0.026f, 14f, 38f);
            Place(track, new Vector2(0.5f, 0.087f), new Vector2(width * 0.55f, trackHeight));
            foreach (var firefly in fireflies)
                firefly.rectTransform.sizeDelta = Vector2.one * Mathf.Clamp(width * 0.055f, 15f, 42f);
            foreach (var wisp in mist)
                wisp.rectTransform.sizeDelta = new Vector2(width * 0.50f, height * 0.065f);
        }

        private void AnimatePoster()
        {
            float loop = Mathf.Repeat(elapsed, IdleLoopSeconds);
            float phase = loop * Mathf.PI * 2f / IdleLoopSeconds;
            float bob = (0.5f - 0.5f * Mathf.Cos(phase)) * safeArea.rect.height * 0.006f;
            pig.rectTransform.anchoredPosition = new Vector2(0f, bob);
            bool eyesClosed = loop >= BlinkStart && loop < BlinkStart + BlinkDuration;
            if (eyesClosed != blinking)
            {
                blinking = eyesClosed;
                pig.uvRect = blinking ? pigBlink : pigOpen;
            }

            for (int i = 0; i < mist.Length; i++)
            {
                float offset = phase + i * Mathf.PI;
                Vector2 position = new Vector2((i == 0 ? 0.16f : 0.84f) + 0.06f * Mathf.Sin(offset),
                    (i == 0 ? 0.37f : 0.31f) + 0.012f * Mathf.Cos(offset));
                SetArtPosition(mist[i], position);
                mist[i].color = new Color(0.49f, 0.94f, 0.88f, 0.14f + 0.04f * Mathf.Cos(offset));
            }
            for (int i = 0; i < fireflies.Length; i++)
            {
                float offset = i * 1.71f;
                Vector2 origin = FireflyPositions[i];
                Vector2 position = origin + new Vector2(0.022f * Mathf.Sin(phase + offset), 0.023f * Mathf.Cos(phase + offset));
                var glow = fireflies[i];
                SetArtPosition(glow, position);
                float twinkle = 0.62f + 0.22f * Mathf.Sin(phase * 2f + offset);
                glow.color = new Color(1f, 0.79f, 0.26f, twinkle);
            }
        }

        private static void SetArtPosition(UnityEngine.UI.RawImage image, Vector2 position)
        {
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = position;
            image.rectTransform.anchoredPosition = Vector2.zero;
        }

        private void UpdateBar()
        {
            fill.gameObject.SetActive(shownProgress > 0f);
            fill.anchorMax = new Vector2(shownProgress, 1f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
        }

        private static RectTransform AddRect(RectTransform parent, string name)
        {
            var element = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            element.SetParent(parent, false);
            return element;
        }

        private static UnityEngine.UI.RawImage AddArt(RectTransform parent, string name, Texture2D texture, Rect region)
        {
            var element = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.RawImage));
            element.transform.SetParent(parent, false);
            var image = element.GetComponent<UnityEngine.UI.RawImage>();
            image.texture = texture;
            image.uvRect = region;
            image.raycastTarget = false;
            if (texture == null) image.color = Night;
            return image;
        }

        private RectTransform AddBar(RectTransform parent, string name, Color color)
        {
            var element = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
            element.transform.SetParent(parent, false);
            var image = element.GetComponent<UnityEngine.UI.Image>();
            image.sprite = capsule;
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image.rectTransform;
        }

        private static void FitArt(UnityEngine.UI.RawImage art, Vector2 anchor, float maxWidth, float maxHeight)
        {
            float aspect = art.texture == null ? 1f :
                art.texture.width * art.uvRect.width / (art.texture.height * art.uvRect.height);
            float width = Mathf.Min(maxWidth, maxHeight * aspect);
            Place(art.rectTransform, anchor, new Vector2(width, width / aspect));
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static Texture2D CreateDecorationTexture(bool roundedBox)
        {
            var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color[32 * 32];
            for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++)
            {
                Vector2 point = new Vector2(x - 15.5f, y - 15.5f);
                float alpha;
                if (roundedBox)
                {
                    Vector2 corner = new Vector2(Mathf.Max(0f, Mathf.Abs(point.x) - 3.5f), Mathf.Max(0f, Mathf.Abs(point.y) - 3.5f));
                    alpha = Mathf.Clamp01(12.5f - corner.magnitude);
                }
                else
                {
                    float distance = point.magnitude / 15.5f;
                    alpha = Mathf.Clamp01((1f - distance) * (1f - distance) * 0.8f + Mathf.Clamp01(1f - distance * 5f));
                    if (distance > 1f) alpha = 0f;
                }
                pixels[y * 32 + x] = new Color(1f, 1f, 1f, alpha);
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private void OnDestroy()
        {
            if (capsule != null) Destroy(capsule);
            if (glowTexture != null) Destroy(glowTexture);
            if (barTexture != null) Destroy(barTexture);
        }
    }
}
