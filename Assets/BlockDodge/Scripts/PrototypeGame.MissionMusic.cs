using UnityEngine;

namespace BlockDodge
{
    public sealed partial class PrototypeGame
    {
        private const string MusicKey = "BlockDodge.Settings.Music";
        private static readonly string[] MissionMusicTracks = { "Jungle", "IceLand", "Desert", "Volcano" };
        private AudioSource missionMusic;
        private int missionMusicWorld = -1;
        private bool missionMusicPaused;
        private bool musicEnabled;

        private void SetupMissionMusic()
        {
            missionMusic = gameObject.AddComponent<AudioSource>();
            missionMusic.playOnAwake = false;
            missionMusic.loop = true;
            missionMusic.spatialBlend = 0f;
            missionMusic.volume = 0.26f;
        }

        private void UpdateMissionMusic()
        {
            int world = -1;
            if (musicEnabled)
            {
                if (MissionStageVisible) world = levelIndex / LevelsPerWorld;
                else if (EndlessStageVisible) world = MissionMusicTracks.Length;
            }
            if (world != missionMusicWorld)
            {
                missionMusic.Stop();
                missionMusicWorld = world;
                missionMusicPaused = false;
                missionMusic.clip = world switch
                {
                    < 0 => null,
                    var track when track == MissionMusicTracks.Length => Resources.Load<AudioClip>(EndlessGameplayResources + "NeonVoid"),
                    _ => Resources.Load<AudioClip>(MissionResources + "Music/" + MissionMusicTracks[world])
                };
                if (missionMusic.clip != null) missionMusic.Play();
            }
            if (world < 0 || missionMusic.clip == null) return;
            bool pause = state == State.Paused;
            if (missionMusicPaused == pause) return;
            missionMusicPaused = pause;
            if (pause) missionMusic.Pause();
            else missionMusic.UnPause();
        }
    }
}
