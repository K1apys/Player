using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MusicPlayer.Models
{
    public class Playlist : INotifyPropertyChanged
    {
        private string _name;
        private ObservableCollection<Song> _songs;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public ObservableCollection<Song> Songs
        {
            get => _songs;
            set
            {
                _songs = value;
                OnPropertyChanged(nameof(Songs));
            }
        }

        public Playlist() => Songs = new ObservableCollection<Song>();
        public Playlist(string name) : this() => Name = name;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}