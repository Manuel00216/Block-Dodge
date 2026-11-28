using TMPro;
using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private enum GameplaySound { Collect, Powerup, Impact, Clear, Revive }

        private const string SoundEffectsKey = "BlockDodge.Settings.SoundEffects";
        private const string VibrationKey = "BlockDodge.Settings.Vibration";
        private const string ControlHintsKey = "BlockDodge.Settings.ControlHints";
        private const string SteadyWarningsKey = "BlockDodge.Settings.SteadyWarnings";
        private const string KeepAwakeKey = "BlockDodge.Settings.KeepAwake";

        private bool soundEffectsEnabled;
        private bool vibrationEnabled;
        private bool controlHintsEnabled;
        private bool steadyWarnings;
        private bool keepScreenAwake;
        private GameObject controlHints;
        private TextMeshProUGUI leftControlHint;
        private TextMeshProUGUI rightControlHint;
        private AudioSource gameplayAudio;
        private AudioClip[] gameplayClips;

        private void LoadGameplaySettings()
        {
            soundEffectsEnabled = PlayerPrefs.GetInt(SoundEffectsKey, 1) == 1;
            vibrationEnabled = PlayerPrefs.GetInt(VibrationKey, 1) == 1;
            controlHintsEnabled = PlayerPrefs.GetInt(ControlHintsKey, 0) == 1;
            steadyWarnings = PlayerPrefs.GetInt(SteadyWarningsKey, 0) == 1;
            keepScreenAwake = PlayerPrefs.GetInt(KeepAwakeKey, 0) == 1;
            ApplyScreenAwakeSetting();
        }

        private void ShowSettings()
        {
            Time.timeScale = 1f;
            state = State.Settings;
            ClearRunObjects();
            ClearOverlay();
            overlay.GetComponent<UnityEngine.UI.Image>().color = new Color(0.045f, 0.107f, 0.10f);
            overlay.SetActive(true);
            RectTransform rect = overlay.GetComponent<RectTransform>();
            MakeText(rect, "SettingsTitle", "SETTINGS", 64, new Vector2(0.08f, 0.862f), new Vector2(0.92f, 0.95f));
            AddSettingRow(rect, 0, "SoundEffectsSetting", "Sound effects", "Hear pickups, hits and clears.", soundEffectsEnabled,
                () => ToggleGameplaySetting(ref soundEffectsEnabled, SoundEffectsKey, ApplySoundSetting));
            AddSettingRow(rect, 1, "VibrationSetting", "Vibration", "Feel impacts on your phone.", vibrationEnabled,
                () => ToggleGameplaySetting(ref vibrationEnabled, VibrationKey));
            AddSettingRow(rect, 2, "ControlHintsSetting", "Control hints", "Show left and right during play.", controlHintsEnabled,
                () => ToggleGameplaySetting(ref controlHintsEnabled, ControlHintsKey));
            AddSettingRow(rect, 3, "SteadyWarningsSetting", "Steady warnings", "Stop warning lights and rings from pulsing.", steadyWarnings,
                () => ToggleGameplaySetting(ref steadyWarnings, SteadyWarningsKey));
            AddSettingRow(rect, 4, "KeepAwakeSetting", "Keep screen awake", "Keep your display on in Block Dodge.", keepScreenAwake,
                () => ToggleGameplaySetting(ref keepScreenAwake, KeepAwakeKey, ApplyScreenAwakeSetting));
            MakeButton(rect, "SettingsBack", "BACK TO MENU", new Vector2(0.18f, 0.035f), new Vector2(0.82f, 0.105f), ShowMainMenu);
        }

        private void AddSettingRow(RectTransform parent, int row, string name, string title, string description,
            bool enabled, UnityEngine.Events.UnityAction onToggle)
        {
            float top = 0.825f - row * 0.137f;
            GameObject button = MakeButton(parent, name, null, new Vector2(0.07f, top - 0.112f), new Vector2(0.93f, top), onToggle);
            button.GetComponent<UnityEngine.UI.Image>().color = new Color(0.12f, 0.24f, 0.23f);
            var rect = button.GetComponent<RectTransform>();
            var label = MakeText(rect, "Name", title, 34, new Vector2(0.055f, 0.49f), new Vector2(0.75f, 0.88f));
            label.alignment = TextAlignmentOptions.MidlineLeft;
            var detail = MakeText(rect, "Description", description, 24, new Vector2(0.055f, 0.10f), new Vector2(0.79f, 0.49f));
            detail.alignment = TextAlignmentOptions.MidlineLeft;
            detail.color = new Color(0.78f, 0.88f, 0.85f);
            var status = MakeText(rect, "Status", enabled ? "ON" : "OFF", 30, new Vector2(0.80f, 0.12f), new Vector2(0.95f, 0.88f));
            status.color = enabled ? new Color(0.57f, 1f, 0.77f) : new Color(0.80f, 0.86f, 0.84f);
        }

        private void ToggleGameplaySetting(ref bool setting, string preferenceKey, System.Action apply = null)
        {
            setting = !setting;
            PlayerPrefs.SetInt(preferenceKey, setting ? 1 : 0);
            PlayerPrefs.Save();
            apply?.Invoke();
            ShowSettings();
        }

        private void ApplyScreenAwakeSetting()
        {
            Screen.sleepTimeout = keepScreenAwake ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
        }

        private void SetupControlHints(RectTransform parent)
        {
            controlHints = new GameObject("Control Hints", typeof(RectTransform));
            var rect = controlHints.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            leftControlHint = MakeText(rect, "Left Hint", "‹  HOLD LEFT", 30, new Vector2(0.06f, 0.045f), new Vector2(0.46f, 0.105f));
            rightControlHint = MakeText(rect, "Right Hint", "HOLD RIGHT  ›", 30, new Vector2(0.54f, 0.045f), new Vector2(0.94f, 0.105f));
            controlHints.SetActive(false);
        }

        private void LateUpdate()
        {
            bool visible = controlHintsEnabled && state == State.Playing;
            if (controlHints != null && controlHints.activeSelf != visible) controlHints.SetActive(visible);
        }

        private float WarningOpacity(float frequency)
        {
            return steadyWarnings ? 0.90f : 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(Time.time * frequency));
        }

        private static void SetWarningOpacity(GameObject warning, float opacity)
        {
            var renderer = warning.GetComponent<SpriteRenderer>();
            Color color = renderer.color;
            color.a = opacity;
            renderer.color = color;
        }

        private void SetupGameplayAudio()
        {
            if (FindFirstObjectByType<AudioListener>() == null) gameCamera.gameObject.AddComponent<AudioListener>();
            gameplayAudio = gameObject.AddComponent<AudioSource>();
            gameplayAudio.playOnAwake = false;
            gameplayAudio.spatialBlend = 0f;
            gameplayAudio.volume = 0.60f;
            gameplayClips = new AudioClip[]
            {
                SynthesizeCue("Collect", 0.060f, 660f, 880f),
                SynthesizeCue("Power-up", 0.070f, 440f, 660f, 990f),
                SynthesizeCue("Impact", 0.080f, 185f, 115f),
                SynthesizeCue("Clear", 0.090f, 523f, 659f, 784f, 1047f),
                SynthesizeCue("Revive", 0.085f, 330f, 495f, 740f)
            };
            gameplayAudio.mute = !soundEffectsEnabled;
        }

        private static AudioClip SynthesizeCue(string name, float noteLength, params float[] notes)
        {
            const int sampleRate = 24000;
            int noteSamples = Mathf.RoundToInt(noteLength * sampleRate);
            float[] pcm = new float[noteSamples * notes.Length];
            for (int note = 0; note < notes.Length; note++)
            {
                for (int sample = 0; sample < noteSamples; sample++)
                {
                    float time = sample / (float)sampleRate;
                    float envelope = Mathf.Clamp01(time / 0.008f) * Mathf.Clamp01((noteLength - time) / 0.018f);
                    float phase = 2f * Mathf.PI * notes[note] * time;
                    pcm[note * noteSamples + sample] = 0.24f * envelope * (Mathf.Sin(phase) + 0.18f * Mathf.Sin(phase * 2f));
                }
            }
            AudioClip clip = AudioClip.Create(name, pcm.Length, 1, sampleRate, false);
            clip.SetData(pcm, 0);
            return clip;
        }

        private void ApplySoundSetting()
        {
            gameplayAudio.mute = !soundEffectsEnabled;
            if (soundEffectsEnabled) PlayGameplaySound(GameplaySound.Collect);
            else gameplayAudio.Stop();
        }

        private void PlayGameplaySound(GameplaySound sound)
        {
            if (soundEffectsEnabled) gameplayAudio.PlayOneShot(gameplayClips[(int)sound]);
        }

        private void DestroyGameplayAudio()
        {
            if (gameplayClips == null) return;
            foreach (var clip in gameplayClips) Destroy(clip);
        }
    }
}
