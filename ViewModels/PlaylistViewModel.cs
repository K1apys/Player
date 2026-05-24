using MusicPlayer.Models;
using MusicPlayer.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace MusicPlayer.ViewModels
{
    public class PlaylistViewModel : BaseViewModel
    {
        private readonly PlaylistService _playlistService;

        public ObservableCollection<Playlist> Playlists { get; set; }

        private Playlist _selectedPlaylist;

        public Playlist SelectedPlaylist
        {
            get => _selectedPlaylist;
            set
            {
                _selectedPlaylist = value;

                OnPropertyChanged();

                PlaylistSongs =
                    value == null
                    ? null
                    : new ObservableCollection<Song>(
                        value.Songs);
            }
        }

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

        private string _newPlaylistName = "";

        public string NewPlaylistName
        {
            get => _newPlaylistName;
            set
            {
                _newPlaylistName = value;
                OnPropertyChanged();
            }
        }

        public ICommand CreatePlaylistCommand { get; set; }

        public ICommand DeletePlaylistCommand { get; set; }

        public ICommand AddToPlaylistCommand { get; set; }

        public ICommand RemoveSongFromPlaylistCommand { get; set; }

        public ICommand MoveSongUpInPlaylistCommand { get; set; }

        public ICommand MoveSongDownInPlaylistCommand { get; set; }

        public PlaylistViewModel()
        {
            _playlistService = new PlaylistService();

            Playlists = _playlistService.Playlists;

            CreatePlaylistCommand =
                new RelayCommand(CreatePlaylistMethod);

            DeletePlaylistCommand =
                new RelayCommand(DeletePlaylistMethod);

            AddToPlaylistCommand =
                new RelayCommand(AddToPlaylistMethod);

            RemoveSongFromPlaylistCommand =
                new RelayCommand(RemoveSongFromPlaylistMethod);

            MoveSongUpInPlaylistCommand =
                new RelayCommand(MoveSongUpInPlaylistMethod);

            MoveSongDownInPlaylistCommand =
                new RelayCommand(MoveSongDownInPlaylistMethod);
        }

        private void CreatePlaylistMethod(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NewPlaylistName))
                return;

            _playlistService.CreatePlaylist(
                NewPlaylistName);

            NewPlaylistName = "";

            OnPropertyChanged(nameof(NewPlaylistName));
        }

        private void DeletePlaylistMethod(object parameter)
        {
            if (SelectedPlaylist != null)
            {
                _playlistService.DeletePlaylist(
                    SelectedPlaylist);

                PlaylistSongs = null;
            }
        }

        private void AddToPlaylistMethod(object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            if (SelectedPlaylist == null)
            {
                MessageBox.Show(
                    "Выберите плейлист в левой панели");

                return;
            }

            bool alreadyExists =
                SelectedPlaylist.Songs.Contains(song);

            if (alreadyExists)
            {
                MessageBox.Show(
                    "Трек уже есть в плейлисте");

                return;
            }

            _playlistService.AddSongToPlaylist(
                SelectedPlaylist,
                song);

            PlaylistSongs =
                new ObservableCollection<Song>(
                    SelectedPlaylist.Songs);
        }

        private void RemoveSongFromPlaylistMethod(
            object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            if (SelectedPlaylist == null)
                return;

            _playlistService.RemoveSongFromPlaylist(
                SelectedPlaylist,
                song);

            PlaylistSongs =
                new ObservableCollection<Song>(
                    SelectedPlaylist.Songs);
        }

        private void MoveSongUpInPlaylistMethod(
            object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            if (SelectedPlaylist == null)
                return;

            int index =
                SelectedPlaylist.Songs.IndexOf(song);

            if (index > 0)
            {
                _playlistService.MoveSongInPlaylist(
                    SelectedPlaylist,
                    index,
                    index - 1);

                PlaylistSongs =
                    new ObservableCollection<Song>(
                        SelectedPlaylist.Songs);
            }
        }

        private void MoveSongDownInPlaylistMethod(
            object parameter)
        {
            Song song = parameter as Song;

            if (song == null)
                return;

            if (SelectedPlaylist == null)
                return;

            int index =
                SelectedPlaylist.Songs.IndexOf(song);

            if (index >= 0 &&
                index < SelectedPlaylist.Songs.Count - 1)
            {
                _playlistService.MoveSongInPlaylist(
                    SelectedPlaylist,
                    index,
                    index + 1);

                PlaylistSongs =
                    new ObservableCollection<Song>(
                        SelectedPlaylist.Songs);
            }
        }
    }
}