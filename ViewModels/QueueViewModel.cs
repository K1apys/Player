using MusicPlayer.Models;
using MusicPlayer.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MusicPlayer.ViewModels
{
    public class QueueViewModel : BaseViewModel
    {
        private readonly IPlaybackService _playback;

        private int _currentQueueIndex = -1;

        public ObservableCollection<Song> Queue { get; set; }

        public ObservableCollection<Song> OriginalQueue { get; set; }

        public int NowPlayingCount => Queue.Count;

        public ICommand RemoveFromQueueCommand { get; set; }

        public ICommand ClearQueueCommand { get; set; }

        public QueueViewModel(IPlaybackService playback)
        {
            _playback = playback;

            Queue = new ObservableCollection<Song>();
            Queue.CollectionChanged += (s, e) => OnPropertyChanged(nameof(NowPlayingCount));

            OriginalQueue =
                new ObservableCollection<Song>();

            RemoveFromQueueCommand =
                new RelayCommand(RemoveFromQueueMethod);

            ClearQueueCommand =
                new RelayCommand(ClearQueueMethod);
        }

        public void SetCurrentIndex(int index)
        {
            _currentQueueIndex = index;
        }

        public int GetCurrentIndex()
        {
            return _currentQueueIndex;
        }

        private void RemoveFromQueueMethod(
            object parameter)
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
                        {
                            _currentQueueIndex =
                                Queue.Count - 1;
                        }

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

                OnPropertyChanged(
                    nameof(NowPlayingCount));
            }
        }

        private void ClearQueueMethod(
            object parameter)
        {
            Queue.Clear();

            _currentQueueIndex = -1;

            _playback.Stop();

            OnPropertyChanged(
                nameof(NowPlayingCount));
        }
    }
}