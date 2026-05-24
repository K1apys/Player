using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MusicPlayer.Models;

namespace MusicPlayer.Services
{
    public class MusicLibraryService : IMusicLibraryService
    {
        private List<Song> _allSongs = new List<Song>();
        public List<Song> AllSongs => _allSongs;

        public List<Song> ScanFolder(string folderPath)
        {
            List<Song> songs = new List<Song>();
            string[] supportedExtensions = { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".m4a", ".wma", ".opus", ".wv", ".aiff", ".aif", ".dsf", ".dff", ".ape", ".mp2", ".ac3" };

            try
            {
                foreach (string file in Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories))
                {
                    string ext = Path.GetExtension(file).ToLower();
                    if (supportedExtensions.Contains(ext))
                    {
                        if (!_allSongs.Any(s => s.FilePath == file))
                        {
                            Song song = Song.FromFile(file);
                            songs.Add(song);
                        }
                    }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}"); }

            _allSongs.AddRange(songs);
            return songs;
        }

        public void ClearLibrary()
        {
            _allSongs.Clear();
        }
    }
}