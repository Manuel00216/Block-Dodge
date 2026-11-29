using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private enum GameplaySound { Collect, Powerup, Impact, Clear, Revive, MenuTap, MenuWelcome }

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
            musicEnabled = PlayerPrefs.GetInt(MusicKey, 1) == 1;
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
            RectTransform rect = overlay.GetComponent<RectTransform>();
            BeginThemedSubpage(rect, "SETTINGS");
            AddSettingRow(rect, 0, "SoundEffectsSetting", "Sound effects", "Hear menu and gameplay cues.", soundEffectsEnabled,
                () => ToggleGameplaySetting(ref soundEffectsEnabled, SoundEffectsKey, ApplySoundSetting), () => soundEffectsEnabled);
            AddSettingRow(rect, 1, "MusicSetting", "Music", "Hear background music during play.", musicEnabled,
                () => ToggleGameplaySetting(ref musicEnabled, MusicKey, UpdateMissionMusic), () => musicEnabled);
            AddSettingRow(rect, 2, "VibrationSetting", "Vibration", "Feel impacts on your phone.", vibrationEnabled,
                () => ToggleGameplaySetting(ref vibrationEnabled, VibrationKey), () => vibrationEnabled);
            AddSettingRow(rect, 3, "ControlHintsSetting", "Control hints", "Show left and right during play.", controlHintsEnabled,
                () => ToggleGameplaySetting(ref controlHintsEnabled, ControlHintsKey), () => controlHintsEnabled);
            AddSettingRow(rect, 4, "SteadyWarningsSetting", "Steady warnings", "Stop warning lights and rings from pulsing.", steadyWarnings,
                () => ToggleGameplaySetting(ref steadyWarnings, SteadyWarningsKey), () => steadyWarnings);
            AddSettingRow(rect, 5, "KeepAwakeSetting", "Keep screen awake", "Keep your display on in Block Dodge.", keepScreenAwake,
                () => ToggleGameplaySetting(ref keepScreenAwake, KeepAwakeKey, ApplyScreenAwakeSetting), () => keepScreenAwake);
            MakeSubpageFooter(rect, "SettingsBack", ShowMainMenu);
        }

        private void AddSettingRow(RectTransform parent, int row, string name, string title, string description,
            bool enabled, UnityEngine.Events.UnityAction onToggle, System.Func<bool> isOn)
        {
            float top = 0.835f - row * 0.114f;
            var card = MakeSubpageCard(parent, name, new Vector2(0.06f, top - 0.101f), new Vector2(0.94f, top),
                new Color32(35, 122, 116, 255), new Color32(13, 45, 61, 255), onToggle);
            var rect = card.Face;
            var label = MakeMenuLabel(rect, "Name", title, 29, MenuCream,
                new Vector2(0.065f, 0.50f), new Vector2(0.70f, 0.90f), true);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            var detail = MakeText(rect, "Description", description, 21,
                new Vector2(0.065f, 0.10f), new Vector2(0.72f, 0.49f));
            detail.alignment = TextAlignmentOptions.MidlineLeft;
            detail.color = new Color32(188, 208, 211, 255);

            var track = MakeMenuSurface(rect, "Switch Track", enabled
                ? new Color32(29, 132, 117, 255)
                : new Color32(67, 84, 104, 255));
            track.rectTransform.anchorMin = track.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            track.rectTransform.pivot = new Vector2(1f, 0.5f);
            track.rectTransform.sizeDelta = new Vector2(64f, 31f);
            track.rectTransform.anchoredPosition = new Vector2(-13f, 0f);

            var status = MakeMenuLabel(rect, "Status", enabled ? "ON" : "OFF", 23,
                enabled ? new Color32(116, 239, 191, 255) : new Color32(189, 199, 207, 255),
                new Vector2(0.705f, 0.08f), new Vector2(0.84f, 0.92f));
            var knobObject = new GameObject("Switch Knob", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            knobObject.transform.SetParent(track.rectTransform, false);
            var knob = knobObject.GetComponent<RectTransform>();
            knob.anchorMin = knob.anchorMax = new Vector2(1f, 0.5f);
            knob.pivot = new Vector2(0.5f, 0.5f);
            knob.sizeDelta = new Vector2(23f, 23f);
            knob.anchoredPosition = new Vector2(enabled ? -17f : -47f, 0f);
            var knobImage = knobObject.GetComponent<Image>();
            knobImage.sprite = menuCardSprite;
            knobImage.color = MenuCream;
            knobImage.raycastTarget = false;

            pageToggles.Add(new MenuToggle { Status = status, Knob = knob, Track = track, IsOn = isOn, Position = enabled ? 1f : 0f });
        }

        private void ToggleGameplaySetting(ref bool setting, string preferenceKey, System.Action apply = null)
        {
            setting = !setting;
            PlayerPrefs.SetInt(preferenceKey, setting ? 1 : 0);
            PlayerPrefs.Save();
            apply?.Invoke();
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
            UpdateMissionPlayUi();
            UpdateMissionArt();
            UpdateEndlessArt();
            UpdateEndlessUi();
            UpdateMissionMusic();
            bool visible = controlHintsEnabled && state == State.Playing && (endlessMode ? !EndlessNoticeVisible : missionTipRemaining <= 0f);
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
                SynthesizeCue("Revive", 0.085f, 330f, 495f, 740f),
                SynthesizeCue("Menu Tap", 0.058f, 620f),
                SynthesizeCue("Menu Welcome", 0.082f, 392f, 523f, 659f)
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
