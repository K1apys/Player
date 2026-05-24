using System;
using MusicPlayer.Models;

namespace MusicPlayer.Services
{
    public interface IPlaybackService
    {
        event Action<TimeSpan> PositionChanged;
        event Action<TimeSpan> DurationChanged;
        event Action<Song> SongChanged;
        event Action<bool> IsPlayingChanged;
        event Action PlaybackStopped;

        void Load(Song song);
        void Play();
        void Pause();
        void Stop();
        void SetVolume(int volume);
        void SetPosition(TimeSpan position);

        bool IsPlaying { get; }
        int Volume { get; set; }
        Song CurrentSong { get; }
        TimeSpan CurrentPosition { get; }
        TimeSpan CurrentDuration { get; }
    }
}