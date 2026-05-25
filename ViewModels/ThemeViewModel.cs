using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace MusicPlayer.ViewModels
{
    public class ThemeViewModel : BaseViewModel
    {
        private bool _isDarkTheme = true;

        public string ThemeButtonText =>
            _isDarkTheme
                ? "Светлая тема"
                : "Тёмная тема";

        public ICommand ToggleThemeCommand { get; set; }

        public ThemeViewModel()
        {
            ToggleThemeCommand =
                new RelayCommand(ToggleThemeMethod);

            ApplyTheme();
        }

        private void ToggleThemeMethod(
            object parameter)
        {
            _isDarkTheme = !_isDarkTheme;

            ApplyTheme();

            OnPropertyChanged(
                nameof(ThemeButtonText));
        }

        private void ApplyTheme()
        {
            if (Application.Current == null ||
                Application.Current.Resources == null)
                return;

            var resources =
                Application.Current.Resources
                    .MergedDictionaries;

            resources.Clear();

            resources.Add(
                new ResourceDictionary
                {
                    Source =
                        new Uri(
                            _isDarkTheme
                                ? "/MusicPlayer;component/Themes/DarkTheme.xaml"
                                : "/MusicPlayer;component/Themes/LightTheme.xaml",
                            UriKind.RelativeOrAbsolute)
                });
        }
    }
}