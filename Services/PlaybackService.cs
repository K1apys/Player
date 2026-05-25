using System;
using System.Timers;
using NAudio.Wave;
using MusicPlayer.Models;

namespace MusicPlayer.Services
{
    public class PlaybackService : IPlaybackService, IDisposable
    {
        private AudioFileReader _audioFileReader;
        private WaveOutEvent _outputDevice;
        private Timer _timer;
        private Song _currentSong;
        private bool _disposed = false;
        private int _volume = 50;
        private bool _isManuallyStopped = false;
        private bool _isChangingTrack = false;

        public event Action<TimeSpan> PositionChanged;
        public event Action<TimeSpan> DurationChanged;
        public event Action<Song> SongChanged;
        public event Action<bool> IsPlayingChanged;
        public event Action PlaybackStopped;

        public bool IsPlaying => _outputDevice?.PlaybackState == PlaybackState.Playing;

        public int Volume
        {
            get => _volume;
            set
            {
                _volume = Math.Max(0, Math.Min(100, value));

                if (_audioFileReader != null)
                    _audioFileReader.Volume = _volume / 100f;
            }
        }

        public Song CurrentSong => _currentSong;

        public TimeSpan CurrentPosition =>
            _audioFileReader?.CurrentTime ?? TimeSpan.Zero;

        public TimeSpan CurrentDuration =>
            _audioFileReader?.TotalTime ?? TimeSpan.Zero;

        public PlaybackService()
        {
            try
            {
                _outputDevice = new WaveOutEvent();
                _timer = new Timer(200);

                _timer.Elapsed += (s, e) =>
                {
                    PositionChanged?.Invoke(CurrentPosition);
                };

                _timer.Start();

                _outputDevice.PlaybackStopped += (s, e) =>
                {
                    bool reachedEnd =
                        _audioFileReader != null &&
                        _audioFileReader.CurrentTime >=
                        _audioFileReader.TotalTime - TimeSpan.FromMilliseconds(500);

                    IsPlayingChanged?.Invoke(false);

                    if (reachedEnd &&
                        !_isManuallyStopped &&
                        !_isChangingTrack)
                    {
                        PlaybackStopped?.Invoke();
                    }

                    _isChangingTrack = false;
                    _isManuallyStopped = false;
                };
            }
            catch
            {
                _timer?.Dispose();
                _outputDevice?.Dispose();
                throw;
            }
        }

        public void Load(Song song)
        {
            if (song == null)
                throw new ArgumentNullException(nameof(song));

            _isChangingTrack = true;

            _outputDevice?.Stop();

            _audioFileReader?.Dispose();

            _currentSong = song;

            _audioFileReader = new AudioFileReader(song.FilePath)
            {
                Volume = _volume / 100f
            };

            _outputDevice.Init(_audioFileReader);

            DurationChanged?.Invoke(CurrentDuration);

            SongChanged?.Invoke(song);
        }

        public void Play()
        {
            if (_outputDevice == null)
                return;

            _isManuallyStopped = false;

            if (_outputDevice.PlaybackState == PlaybackState.Paused ||
                _outputDevice.PlaybackState == PlaybackState.Stopped)
            {
                _outputDevice.Play();
            }

            IsPlayingChanged?.Invoke(true);
        }

        public void Pause()
        {
            _outputDevice?.Pause();

            IsPlayingChanged?.Invoke(false);
        }

        public void Stop()
        {
            _isManuallyStopped = true;

            _outputDevice?.Stop();

            if (_audioFileReader != null)
            {
                _audioFileReader.Position = 0;
            }

            IsPlayingChanged?.Invoke(false);
        }

        public void SetVolume(int volumePercent)
        {
            Volume = volumePercent;
        }

        public void SetPosition(TimeSpan position)
        {
            if (_audioFileReader != null &&
                position >= TimeSpan.Zero &&
                position <= CurrentDuration)
            {
                _audioFileReader.CurrentTime = position;
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _timer?.Stop();

            _timer?.Dispose();

            _outputDevice?.Stop();

            _outputDevice?.Dispose();

            _audioFileReader?.Dispose();

            _disposed = true;
        }
    }
}