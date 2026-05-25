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

namespace MusicPlayer.ViewModels
{
    public class LibraryViewModel : BaseViewModel
    {
        private readonly IMusicLibraryService _library;

        private readonly string _scannedFoldersFile;

        public ObservableCollection<Song> AllSongs { get; set; }

        public ObservableCollection<Song> FilteredSongs { get; set; }

        private Song _selectedSong;

        public Song SelectedSong
        {
            get => _selectedSong;
            set
            {
                _selectedSong = value;
                OnPropertyChanged();
            }
        }

        private string _searchText = "";

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;

                FilterSongs();

                OnPropertyChanged();
            }
        }

        public string LibraryCount =>
            $"Всего треков: {AllSongs?.Count ?? 0}";

        public ICommand AddFolderCommand { get; set; }

        public ICommand RescanCommand { get; set; }

        public LibraryViewModel()
        {
            _library = new MusicLibraryService();

            AllSongs = new ObservableCollection<Song>();

            FilteredSongs =
                new ObservableCollection<Song>();

            string appDataPath =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "MusicPlayer");

            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            _scannedFoldersFile =
                Path.Combine(
                    appDataPath,
                    "scanned_folders.txt");

            AddFolderCommand =
                new RelayCommand(AddFolderMethod);

            RescanCommand =
                new RelayCommand(RescanMethod);

            LoadScannedFolders();
        }

        private void AddFolderMethod(object parameter)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Выберите папку с музыкой",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false
            };

            try
            {
                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string path = dialog.SelectedPath;

                    if (File.Exists(_scannedFoldersFile))
                    {
                        var existingFolders =
                            File.ReadAllLines(_scannedFoldersFile);

                        if (existingFolders.Contains(path))
                        {
                            MessageBox.Show(
                                "Эта папка уже добавлена.");

                            return;
                        }
                    }

                    var songs =
                        _library.ScanFolder(path);

                    foreach (Song song in songs)
                    {
                        bool alreadyExists =
                            AllSongs.Any(x =>
                                x.FilePath == song.FilePath);

                        if (!alreadyExists)
                        {
                            AllSongs.Add(song);
                        }
                    }

                    FilterSongs();

                    OnPropertyChanged(nameof(LibraryCount));

                    File.AppendAllText(
                        _scannedFoldersFile,
                        path + Environment.NewLine);
                }
            }
            finally
            {
                dialog.Dispose();
            }
        }

        private void RescanMethod(object parameter)
        {
            _library.ClearLibrary();

            AllSongs.Clear();

            FilteredSongs.Clear();

            LoadScannedFolders();

            OnPropertyChanged(nameof(LibraryCount));

            MessageBox.Show(
                "Библиотека пересканирована.");
        }

        private void LoadScannedFolders()
        {
            if (!File.Exists(_scannedFoldersFile))
                return;

            try
            {
                var folders =
                    File.ReadAllLines(_scannedFoldersFile);

                foreach (var folder in folders)
                {
                    if (Directory.Exists(folder))
                    {
                        var songs =
                            _library.ScanFolder(folder);

                        foreach (Song song in songs)
                        {
                            bool alreadyExists =
                                AllSongs.Any(x =>
                                    x.FilePath ==
                                    song.FilePath);

                            if (!alreadyExists)
                            {
                                AllSongs.Add(song);
                            }
                        }
                    }
                }

                FilterSongs();

                OnPropertyChanged(nameof(LibraryCount));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ошибка загрузки папок: {ex.Message}");
            }
        }

        public void FilterSongs()
        {
            FilteredSongs.Clear();

            var filtered =
                string.IsNullOrWhiteSpace(SearchText)
                    ? AllSongs
                    : AllSongs.Where(s =>
                        s.Title.ToLower().Contains(
                            SearchText.ToLower()) ||

                        s.Artist.ToLower().Contains(
                            SearchText.ToLower()));

            foreach (Song song in filtered)
            {
                FilteredSongs.Add(song);
            }
        }
    }
}