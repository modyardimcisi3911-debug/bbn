using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace HavaNagilaPlayer;

public partial class MainWindow : Window
{
    private readonly MediaPlayer player = new();
    private readonly DispatcherTimer clock = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private readonly System.Collections.ObjectModel.ObservableCollection<Song> songs = new();
    private bool isLoaded;
    private string? loadedSong;

    public MainWindow()
    {
        InitializeComponent();
        string audioFolder = Path.Combine(AppContext.BaseDirectory, "Audio");
        if (Directory.Exists(audioFolder))
            foreach (string path in Directory.GetFiles(audioFolder, "*.mp3").OrderBy(Path.GetFileName))
                songs.Add(new Song(path));
        SongPicker.ItemsSource = songs;
        SongPicker.SelectedIndex = 0;
        player.MediaOpened += (_, _) => UpdateTime();
        player.MediaEnded += (_, _) => { player.Stop(); StatusText.Text = "Finished"; };
        Closed += (_, _) => player.Close();
        clock.Tick += (_, _) => UpdateTime();
        clock.Start();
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
    private void RewindButton_Click(object sender, RoutedEventArgs e) { if (!isLoaded) return; player.Position = player.Position > TimeSpan.FromSeconds(10) ? player.Position - TimeSpan.FromSeconds(10) : TimeSpan.Zero; StatusText.Text = "Rewound 10 seconds"; }
    private void SkipButton_Click(object sender, RoutedEventArgs e) { if (!isLoaded) return; player.Position += TimeSpan.FromSeconds(5); StatusText.Text = "Skipped 5 seconds"; }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog picker = new() { Filter = "MP3 files (*.mp3)|*.mp3", Multiselect = true };
        if (picker.ShowDialog() != true) return;
        foreach (string path in picker.FileNames.Where(path => songs.All(song => song.Path != path))) songs.Add(new Song(path));
        SongPicker.SelectedItem = songs.Last();
        StatusText.Text = "Added local MP3";
    }

    private void SongPicker_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (isLoaded) { player.Stop(); isLoaded = false; loadedSong = null; }
        StatusText.Text = "Press the star to play";
    }
    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => player.Volume = e.NewValue;
    private void UpdateTime()
    {
        TimeSpan current = player.Position;
        TimeSpan total = player.NaturalDuration.HasTimeSpan ? player.NaturalDuration.TimeSpan : TimeSpan.Zero;
        TimeText.Text = $"{current:m\\:ss} / {total:m\\:ss}";
    }
    private sealed record Song(string Path) { public override string ToString() => System.IO.Path.GetFileNameWithoutExtension(Path); }
}
