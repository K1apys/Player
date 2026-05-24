using MusicPlayer.Models;
using MusicPlayer.Services;
using System.Collections.ObjectModel;

namespace MusicPlayer.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public PlaybackViewModel PlaybackVM { get; set; }

        public LibraryViewModel LibraryVM { get; set; }

        public PlaylistViewModel PlaylistVM { get; set; }

        public QueueViewModel QueueVM { get; set; }

        public ThemeViewModel ThemeVM { get; set; }

        public MainViewModel()
        {
            var playbackService =
                new PlaybackService();

            var playlistService =
                new PlaylistService();

            var allSongs =
                new ObservableCollection<Song>();

            PlaybackVM =
                new PlaybackViewModel(
                    playbackService,
                    allSongs,
                    playlistService.Playlists);

            LibraryVM =
                new LibraryViewModel();

            PlaylistVM =
                new PlaylistViewModel();

            QueueVM =
                new QueueViewModel(
                    playbackService);

            ThemeVM =
                new ThemeViewModel();

            PlaybackVM.AllSongs =
                LibraryVM.AllSongs;

            PlaybackVM.Playlists =
                PlaylistVM.Playlists;
        }
    }
}