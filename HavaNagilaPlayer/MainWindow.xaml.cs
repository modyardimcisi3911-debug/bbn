using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace HavaNagilaPlayer;

public partial class MainWindow : Window
{
    private readonly MediaPlayer player = new();
    private bool isLoaded;
    private string? loadedSong;

    public MainWindow()
    {
        InitializeComponent();
        string audioFolder = Path.Combine(AppContext.BaseDirectory, "Audio");
        if (Directory.Exists(audioFolder))
        {
            SongPicker.ItemsSource = Directory.GetFiles(audioFolder, "*.mp3").OrderBy(Path.GetFileName).Select(path => new Song(path)).ToList();
            SongPicker.SelectedIndex = 0;
        }
        player.MediaEnded += (_, _) => { player.Stop(); StatusText.Text = "Finished"; };
        Closed += (_, _) => player.Close();
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        Song? selectedSong = SongPicker.SelectedItem as Song;
        if (selectedSong is null) { StatusText.Text = "No MP3 files were found."; return; }
        if (!isLoaded || loadedSong != selectedSong.Path)
        {
            player.Open(new Uri(selectedSong.Path));
            isLoaded = true;
            loadedSong = selectedSong.Path;
        }
        player.Play();
        StatusText.Text = "Playing";
    }

    private void PauseButton_Click(object sender, RoutedEventArgs e) { player.Pause(); StatusText.Text = "Paused"; }
    private void StopButton_Click(object sender, RoutedEventArgs e) { player.Stop(); player.Position = TimeSpan.Zero; StatusText.Text = "Stopped"; }

    private void RewindButton_Click(object sender, RoutedEventArgs e)
    {
        if (!isLoaded) return;
        player.Position = player.Position > TimeSpan.FromSeconds(10) ? player.Position - TimeSpan.FromSeconds(10) : TimeSpan.Zero;
        StatusText.Text = "Rewound 10 seconds";
    }

    private void SongPicker_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (isLoaded) { player.Stop(); isLoaded = false; loadedSong = null; }
        StatusText.Text = "Press the star to play";
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => player.Volume = e.NewValue;

    private sealed record Song(string Path)
    {
        public override string ToString() => System.IO.Path.GetFileNameWithoutExtension(Path);
    }
}
