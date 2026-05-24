using System;
using TagLib;
using System.ComponentModel;

namespace MusicPlayer.Models
{
    public class Song : INotifyPropertyChanged
    {
        public string FilePath { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string Genre { get; set; }
        public TimeSpan Duration { get; set; }
        public byte[] AlbumArt { get; set; }

        private bool _isPlaying;
        public bool IsPlaying
        {
            get { return _isPlaying; }
            set
            {
                _isPlaying = value;
                OnPropertyChanged(nameof(IsPlaying));
            }
        }

        public string DurationText => Duration.ToString(@"mm\:ss");

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public static Song FromFile(string path)
        {
            try
            {
                using (var file = TagLib.File.Create(path))
                {
                    Song song = new Song();
                    song.FilePath = path;
                    song.Title = string.IsNullOrEmpty(file.Tag.Title) ? System.IO.Path.GetFileNameWithoutExtension(path) : file.Tag.Title;
                    song.Artist = file.Tag.Performers != null && file.Tag.Performers.Length > 0 ? file.Tag.Performers[0] : "Unknown Artist";
                    song.Album = string.IsNullOrEmpty(file.Tag.Album) ? "Unknown Album" : file.Tag.Album;
                    song.Genre = file.Tag.Genres != null && file.Tag.Genres.Length > 0 ? file.Tag.Genres[0] : "Unknown";
                    song.Duration = file.Properties.Duration;
                    if (file.Tag.Pictures != null && file.Tag.Pictures.Length > 0)
                    {
                        song.AlbumArt = file.Tag.Pictures[0].Data.Data;
                    }
                    else
                    {
                        string folder = System.IO.Path.GetDirectoryName(path);

                        string[] coverFiles =
                        {
        System.IO.Path.Combine(folder, "cover.jpg"),
        System.IO.Path.Combine(folder, "folder.jpg"),
        System.IO.Path.Combine(folder, "front.jpg"),
        System.IO.Path.Combine(folder, "Cover.jpg"),
        System.IO.Path.Combine(folder, "Folder.jpg")
    };

                        foreach (string cover in coverFiles)
                        {
                            if (System.IO.File.Exists(cover))
                            {
                                song.AlbumArt = System.IO.File.ReadAllBytes(cover);
                                break;
                            }
                        }
                    }
                    return song;
                }
            }
            catch
            {
                return new Song { FilePath = path, Title = System.IO.Path.GetFileNameWithoutExtension(path), Artist = "Unknown", Duration = TimeSpan.Zero };
            }
        }
    }
}