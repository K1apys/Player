using MusicPlayer.Models;
using MusicPlayer.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MusicPlayer.ViewModels
{
    public class PlaybackViewModel : BaseViewModel
    {
        private readonly IPlaybackService _playback;

        private int _currentQueueIndex = -1;

        private enum RepeatMode
        {
            NoRepeat,
            RepeatOne,
            RepeatAll
        }

        private RepeatMode _repeatMode = RepeatMode.NoRepeat;

        private bool _isShuffle;
        private bool _isDragging;

        private TimeSpan _previewPosition = TimeSpan.Zero;

        private double _progress;

        private int _volume = 50;

        private string _nowPlayingText = "Ничего не играет";

        private ImageSource _currentAlbumArt;

        public ObservableCollection<Song> Queue { get; set; }

        public ObservableCollection<Song> OriginalQueue { get; set; }

        public ObservableCollection<Song> AllSongs { get; set; }

        public ObservableCollection<Playlist> Playlists { get; set; }

        private ObservableCollection<Song> _playlistSongs;

        public ObservableCollection<Song> PlaylistSongs
        {
            get => _playlistSongs;
            set
            {
                _playlistSongs = value;
                OnPropertyChanged();
            }
        }

        private Playlist _selectedPlaylist;

        public Playlist SelectedPlaylist
        {
            get => _selectedPlaylist;
            set
            {
                _selectedPlaylist = value;
                OnPropertyChanged();

                PlaylistSongs = value == null
                    ? null
                    : new ObservableCollection<Song>(value.Songs);
            }
        }

        public double Progress
        {
            get => _progress;
            set
            {
                if (Math.Abs(_progress - value) > 0.0001)
                {
                    _progress = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Volume
        {
            get => _volume;
            set
            {
                _volume = value;

                if (_playback != null)
                    _playback.Volume = value;

                OnPropertyChanged();
            }
        }

        public string NowPlayingText
        {
            get => _nowPlayingText;
            set
            {
                _nowPlayingText = value;
                OnPropertyChanged();
            }
        }

        public ImageSource CurrentAlbumArt
        {
            get => _currentAlbumArt;
            set
            {
                _currentAlbumArt = value;
                OnPropertyChanged();
            }
        }

        public string CurrentTime
        {
            get
            {
                if (_isDragging)
                    return _previewPosition.ToString(@"mm\:ss");

                return _playback?.CurrentPosition.ToString(@"mm\:ss") ?? "00:00";
            }
        }

        public string TotalDuration =>
            _playback?.CurrentDuration.ToString(@"mm\:ss") ?? "00:00";

        public int NowPlayingCount => Queue.Count;

        public Brush RepeatButtonColor
        {
            get
            {
                if (_repeatMode == RepeatMode.RepeatOne)
                    return new SolidColorBrush(Colors.Green);

                if (_repeatMode == RepeatMode.RepeatAll)
                    return new SolidColorBrush(Colors.Orange);

                return new SolidColorBrush(Colors.Gray);
            }
        }

        public Brush ShuffleButtonColor =>
            _isShuffle
                ? new SolidColorBrush(Colors.Green)
                : new SolidColorBrush(Colors.Gray);

        public ICommand PlayCommand { get; set; }

        public ICommand PauseCommand { get; set; }

        public ICommand StopCommand { get; set; }

        public ICommand NextCommand { get; set; }

        public ICommand PreviousCommand { get; set; }

        public ICommand DoubleClickSongCommand { get; set; }

        public ICommand DoubleClickPlaylistSongCommand { get; set; }

        public ICommand ShuffleCommand { get; set; }

        public ICommand RepeatCommand { get; set; }

        public ICommand RemoveFromQueueCommand { get; set; }

        public ICommand ClearQueueCommand { get; set; }

        public PlaybackViewModel(
            IPlaybackService playback,
            ObservableCollection<Song> allSongs,
            ObservableCollection<Playlist> playlists)
        {
            _playback = playback;

            AllSongs = allSongs;
            Playlists = playlists;

            Queue = new ObservableCollection<Song>();
            OriginalQueue = new ObservableCollection<Song>();

            PlayCommand = new RelayCommand(PlayMethod);
            PauseCommand = new RelayCommand(PauseMethod);
            StopCommand = new RelayCommand(StopMethod);

            NextCommand = new RelayCommand(PlayNextMethod);
            PreviousCommand = new RelayCommand(PlayPreviousMethod);

            DoubleClickSongCommand = new RelayCommand(PlaySongMethod);
            DoubleClickPlaylistSongCommand = new RelayCommand(PlayPlaylistSongMethod);

            ShuffleCommand = new RelayCommand(ShuffleMethod);
            RepeatCommand = new RelayCommand(RepeatMethod);

            RemoveFromQueueCommand = new RelayCommand(RemoveFromQueueMethod);
            ClearQueueCommand = new RelayCommand(ClearQueueMethod);

            _playback.PositionChanged += OnPositionChanged;
            _playback.SongChanged += OnSongChanged;

            _playback.PlaybackStopped += () =>
            {
                Application.Current.Dispatcher.Invoke(OnPlaybackStopped);
            };

            _playback.DurationChanged += d =>
            {
                OnPropertyChanged(nameof(TotalDuration));
            };
        }

        public void StartDragging()
        {
            _isDragging = true;
        }

        public void StopDragging(double finalValue)
        {
            _isDragging = false;

            if (_playback != null &&
                _playback.CurrentDuration.TotalSeconds > 0)
            {
                _playback.SetPosition(
                    TimeSpan.FromSeconds(
                        finalValue *
                        _playback.CurrentDuration.TotalSeconds));

                _progress = finalValue;

                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(CurrentTime));
            }
        }

        public void SeekWhileDragging(double value)
        {
            if (_isDragging)
            {
                _progress = value;

                if (_playback != null &&
                    _playback.CurrentDuration.TotalSeconds > 0)
                {
                    _previewPosition =
                        TimeSpan.FromSeconds(
                            value *
                            _playback.CurrentDuration.TotalSeconds);
                }

                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(CurrentTime));
            }
        }

        private void OnPositionChanged(TimeSpan position)
        {
            if (!_isDragging)
            {
                double total = _playback.CurrentDuration.TotalSeconds;

                if (total > 0)
                {
                    double newProgress =
                        position.TotalSeconds / total;

                    if (Math.Abs(_progress - newProgress) > 0.005)
                    {
                        _progress = newProgress;
                        OnPropertyChanged(nameof(Progress));
                    }
                }
            }

            OnPropertyChanged(nameof(CurrentTime));
        }

        private void OnSongChanged(Song song)
        {
            _isDragging = false;

            ClearAllPlayingStates();

            if (song != null)
            {
                song.IsPlaying = true;

                NowPlayingText =
                    $"{song.Title} - {song.Artist}";

                LoadAlbumArt(song);
            }
            else
            {
                NowPlayingText = "Ничего не играет";
                CurrentAlbumArt = null;
            }

            _progress = 0;

            OnPropertyChanged(nameof(Progress));

            if (SelectedPlaylist != null)
            {
                PlaylistSongs =
                    new ObservableCollection<Song>(
                        SelectedPlaylist.Songs);
            }

            OnPropertyChanged(nameof(TotalDuration));
            OnPropertyChanged(nameof(CurrentTime));
            OnPropertyChanged(nameof(NowPlayingCount));
        }

        private void LoadAlbumArt(Song song)
        {
            if (song.AlbumArt != null &&
                song.AlbumArt.Length > 0)
            {
                try
                {
                    var img = new BitmapImage();

                    img.BeginInit();
                    img.StreamSource =
                        new MemoryStream(song.AlbumArt);
                    img.CacheOption =
                        BitmapCacheOption.OnLoad;
                    img.EndInit();

                    img.Freeze();

                    CurrentAlbumArt = img;
                }
                catch
                {
                    CurrentAlbumArt = null;
                }
            }
            else
            {
                CurrentAlbumArt = null;
            }
        }

        private void ClearAllPlayingStates()
        {
            foreach (var song in AllSongs)
                song.IsPlaying = false;

            if (PlaylistSongs != null)
            {
                foreach (var song in PlaylistSongs)
                    song.IsPlaying = false;
            }

            foreach (var playlist in Playlists)
            {
                foreach (var song in playlist.Songs)
                    song.IsPlaying = false;
            }
        }

        private void OnPlaybackStopped()
        {
            if (Queue.Count == 0)
                return;

            switch (_repeatMode)
            {
                case RepeatMode.RepeatOne:

                    if (_currentQueueIndex >= 0 &&
                        _currentQueueIndex < Queue.Count)
                    {
                        _playback.Load(
                            Queue[_currentQueueIndex]);

                        _playback.Play();
                    }

                    break;

                case RepeatMode.RepeatAll:

                    _currentQueueIndex++;

                    if (_currentQueueIndex >= Queue.Count)
                        _currentQueueIndex = 0;

                    _playback.Load(
                        Queue[_currentQueueIndex]);

                    _playback.Play();

                    break;

                default:

                    if (_currentQueueIndex + 1 < Queue.Count)
                    {
                        PlayNextMethod(null);
                    }

                    break;
            }
        }

        private void PlayNextMethod(object parameter)
        {
            if (Queue.Count == 0)
                return;

            _currentQueueIndex =
                (_currentQueueIndex + 1) % Queue.Count;

            _playback.Load(Queue[_currentQueueIndex]);
            _playback.Play();
        }

        private void PlayPreviousMethod(object parameter)
        {
            if (Queue.Count == 0)
                return;

            _currentQueueIndex =
                (_currentQueueIndex - 1 + Queue.Count) %
                Queue.Count;

            _playback.Load(Queue[_currentQueueIndex]);
            _playback.Play();
        }

        private void PlayMethod(object parameter)
        {
            _playback.Play();
        }

        private void PauseMethod(object parameter)
        {
            _playback.Pause();
        }

        private void StopMethod(object parameter)
        {
            _playback.Stop();
        }

        private void PlaySongMethod(object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            Queue.Clear();
            OriginalQueue.Clear();

            foreach (var item in AllSongs)
                Queue.Add(item);

            _currentQueueIndex = Queue.IndexOf(song);

            if (_currentQueueIndex == -1)
                _currentQueueIndex = 0;

            _playback.Load(song);
            _playback.Play();

            OnPropertyChanged(nameof(NowPlayingCount));
        }

        private void PlayPlaylistSongMethod(object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            if (SelectedPlaylist == null)
                return;

            Queue.Clear();
            OriginalQueue.Clear();

            foreach (var item in SelectedPlaylist.Songs)
                Queue.Add(item);

            _currentQueueIndex = Queue.IndexOf(song);

            if (_currentQueueIndex == -1)
                _currentQueueIndex = 0;

            _playback.Load(song);
            _playback.Play();

            OnPropertyChanged(nameof(NowPlayingCount));
        }

        private void ShuffleMethod(object parameter)
        {
            if (Queue.Count == 0)
                return;

            if (!_isShuffle)
            {
                OriginalQueue.Clear();

                foreach (var song in Queue)
                    OriginalQueue.Add(song);

                Random rnd = new Random();

                var shuffledQueue =
                    Queue.OrderBy(x => rnd.Next()).ToList();

                Queue.Clear();

                foreach (var song in shuffledQueue)
                    Queue.Add(song);

                if (_playback.CurrentSong != null)
                {
                    _currentQueueIndex =
                        Queue.IndexOf(_playback.CurrentSong);
                }

                if (_currentQueueIndex == -1)
                    _currentQueueIndex = 0;

                _isShuffle = true;
            }
            else
            {
                Queue.Clear();

                foreach (var song in OriginalQueue)
                    Queue.Add(song);

                if (_playback.CurrentSong != null)
                {
                    _currentQueueIndex =
                        Queue.IndexOf(_playback.CurrentSong);
                }

                if (_currentQueueIndex == -1)
                    _currentQueueIndex = 0;

                _isShuffle = false;
            }

            OnPropertyChanged(nameof(ShuffleButtonColor));
            OnPropertyChanged(nameof(NowPlayingCount));
        }

        private void RepeatMethod(object parameter)
        {
            switch (_repeatMode)
            {
                case RepeatMode.NoRepeat:
                    _repeatMode = RepeatMode.RepeatOne;
                    break;

                case RepeatMode.RepeatOne:
                    _repeatMode = RepeatMode.RepeatAll;
                    break;

                case RepeatMode.RepeatAll:
                    _repeatMode = RepeatMode.NoRepeat;
                    break;
            }

            OnPropertyChanged(nameof(RepeatButtonColor));
        }

        private void RemoveFromQueueMethod(object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            int index = Queue.IndexOf(song);

            if (index >= 0)
            {
                Queue.RemoveAt(index);

                if (index < _currentQueueIndex)
                {
                    _currentQueueIndex--;
                }
                else if (index == _currentQueueIndex)
                {
                    if (Queue.Count > 0)
                    {
                        if (_currentQueueIndex >= Queue.Count)
                            _currentQueueIndex =
                                Queue.Count - 1;

                        _playback.Load(
                            Queue[_currentQueueIndex]);

                        _playback.Play();
                    }
                    else
                    {
                        _playback.Stop();
                        _currentQueueIndex = -1;
                    }
                }

                OnPropertyChanged(nameof(NowPlayingCount));
            }
        }

        private void ClearQueueMethod(object parameter)
        {
            Queue.Clear();

            _currentQueueIndex = -1;

            _playback.Stop();

            OnPropertyChanged(nameof(NowPlayingCount));
        }
    }
}