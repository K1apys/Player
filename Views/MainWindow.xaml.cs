using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MusicPlayer.ViewModels;
using MusicPlayer.Models;

namespace MusicPlayer.Views
{
    public partial class MainWindow : Window
    {
        private bool _isDraggingSlider = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void SongsGrid_MouseDoubleClick(
            object sender,
            MouseButtonEventArgs e)
        {
            MainViewModel vm =
                DataContext as MainViewModel;

            if (vm?.LibraryVM.SelectedSong != null)
            {
                vm.PlaybackVM.DoubleClickSongCommand.Execute(
                    vm.LibraryVM.SelectedSong);
            }
        }

        private void PlaylistSongsGrid_MouseDoubleClick(
            object sender,
            MouseButtonEventArgs e)
        {
            MainViewModel vm =
                DataContext as MainViewModel;

            var grid = sender as DataGrid;

            Song selectedSong =
                grid?.SelectedItem as Song;

            if (vm != null && selectedSong != null)
            {
                vm.PlaybackVM
                    .DoubleClickPlaylistSongCommand
                    .Execute(selectedSong);
            }
        }

        private void ProgressSlider_PreviewMouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            MainViewModel vm =
                DataContext as MainViewModel;

            Slider slider = sender as Slider;

            if (vm == null || slider == null)
                return;

            _isDraggingSlider = true;

            vm.PlaybackVM.StartDragging();

            double mouseX =
                e.GetPosition(slider).X;

            double width =
                slider.ActualWidth;

            if (width > 0)
            {
                double newValue =
                    mouseX / width;

                newValue =
                    Math.Max(0, Math.Min(1, newValue));

                slider.Value = newValue;

                vm.PlaybackVM
                    .SeekWhileDragging(newValue);
            }

            slider.CaptureMouse();

            e.Handled = true;
        }

        private void ProgressSlider_PreviewMouseLeftButtonUp(
            object sender,
            MouseButtonEventArgs e)
        {
            MainViewModel vm =
                DataContext as MainViewModel;

            Slider slider = sender as Slider;

            if (vm == null || slider == null)
                return;

            _isDraggingSlider = false;

            slider.ReleaseMouseCapture();

            vm.PlaybackVM
                .StopDragging(slider.Value);
        }

        private void ProgressSlider_PreviewMouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (!_isDraggingSlider)
                return;

            MainViewModel vm =
                DataContext as MainViewModel;

            Slider slider = sender as Slider;

            if (vm == null || slider == null)
                return;

            if (e.LeftButton ==
                MouseButtonState.Pressed)
            {
                double mouseX =
                    e.GetPosition(slider).X;

                double width =
                    slider.ActualWidth;

                if (width > 0)
                {
                    double newValue =
                        mouseX / width;

                    newValue =
                        Math.Max(0,
                        Math.Min(1, newValue));

                    slider.Value = newValue;

                    vm.PlaybackVM
                        .SeekWhileDragging(newValue);
                }
            }
        }
    }
}