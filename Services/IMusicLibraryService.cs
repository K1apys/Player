using System.Collections.Generic;
using MusicPlayer.Models;

namespace MusicPlayer.Services
{
    public interface IMusicLibraryService
    {
        List<Song> ScanFolder(string folderPath);
        List<Song> AllSongs { get; }
        void ClearLibrary();
    }
}