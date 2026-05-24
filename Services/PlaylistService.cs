using MusicPlayer.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace MusicPlayer.Services
{
    public class PlaylistService
    {
        private string _filePath;
        public ObservableCollection<Playlist> Playlists { get; set; }

        private class PlaylistSaveData
        {
            public string Name { get; set; }
            public List<string> Songs { get; set; }
        }

        public PlaylistService()
        {
            string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MusicPlayer");

            if (!Directory.Exists(appDataPath))
                Directory.CreateDirectory(appDataPath);

            _filePath = Path.Combine(appDataPath, "playlists.json");
            Playlists = new ObservableCollection<Playlist>();
            LoadPlaylists();
        }

        public void CreatePlaylist(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            if (Playlists.Any(p => p.Name == name)) return;
            Playlists.Add(new Playlist(name));
            SavePlaylists();
        }

        public void DeletePlaylist(Playlist playlist)
        {
            if (Playlists.Contains(playlist))
            {
                Playlists.Remove(playlist);
                SavePlaylists();
            }
        }

        public void AddSongToPlaylist(Playlist playlist, Song song)
        {
            if (playlist == null || song == null) return;
            if (!playlist.Songs.Any(s => s.FilePath == song.FilePath))
            {
                playlist.Songs.Add(song);
                SavePlaylists();
            }
        }

        public void RemoveSongFromPlaylist(Playlist playlist, Song song)
        {
            if (playlist == null || song == null) return;
            var toRemove = playlist.Songs.FirstOrDefault(s => s.FilePath == song.FilePath);
            if (toRemove != null)
            {
                playlist.Songs.Remove(toRemove);
                SavePlaylists();
            }
        }

        public void MoveSongInPlaylist(Playlist playlist, int oldIndex, int newIndex)
        {
            if (playlist == null || oldIndex < 0 || newIndex < 0) return;
            if (oldIndex >= playlist.Songs.Count || newIndex >= playlist.Songs.Count) return;
            if (oldIndex == newIndex) return;

            var song = playlist.Songs[oldIndex];
            playlist.Songs.RemoveAt(oldIndex);
            playlist.Songs.Insert(newIndex, song);
            SavePlaylists();
        }

        private void SavePlaylists()
        {
            try
            {
                var data = Playlists.Select(p => new PlaylistSaveData
                {
                    Name = p.Name,
                    Songs = p.Songs.Select(s => s.FilePath).ToList()
                }).ToList();

                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void LoadPlaylists()
        {
            if (!File.Exists(_filePath)) return;

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json)) return;

                var data = JsonConvert.DeserializeObject<List<PlaylistSaveData>>(json);
                if (data == null) return;

                Playlists.Clear();
                foreach (var p in data)
                {
                    if (string.IsNullOrWhiteSpace(p.Name)) continue;

                    Playlist playlist = new Playlist(p.Name);

                    if (p.Songs != null)
                    {
                        foreach (string path in p.Songs)
                        {
                            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                            {
                                playlist.Songs.Add(Song.FromFile(path));
                            }
                        }
                    }
                    Playlists.Add(playlist);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
                Playlists = new ObservableCollection<Playlist>();
            }
        }
    }
}