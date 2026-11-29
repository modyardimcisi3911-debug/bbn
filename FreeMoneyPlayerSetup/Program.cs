using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;

namespace FreeMoneyPlayerSetup;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            string installFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Free Money Player");
            Directory.CreateDirectory(installFolder);
            string playerPath = Path.Combine(installFolder, "FreeMoneyPlayer.exe");
            ExtractResource("PlayerBinary", playerPath);
            CreateDesktopShortcut(playerPath);
            MessageBox.Show("Free Money Player has been installed. A desktop shortcut was created.", "Installation complete", MessageBoxButton.OK, MessageBoxImage.Information);
            Process.Start(new ProcessStartInfo(playerPath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Installation could not finish:\n{ex.Message}", "Free Money Player Setup", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void ExtractResource(string name, string destination)
    {
        using Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream(name) ?? throw new InvalidOperationException($"Missing installer resource: {name}");
        using FileStream target = File.Create(destination);
        source.CopyTo(target);
    }

    private static void CreateDesktopShortcut(string playerPath)
    {
        string shortcutPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Free Money Player.lnk");
        Type shellType = Type.GetTypeFromProgID("WScript.Shell") ?? throw new InvalidOperationException("Windows shortcut service is unavailable.");
        dynamic shell = Activator.CreateInstance(shellType)!;
        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        shortcut.TargetPath = playerPath;
        shortcut.WorkingDirectory = Path.GetDirectoryName(playerPath)!;
        shortcut.IconLocation = playerPath;
        shortcut.Description = "Free Money Player";
        shortcut.Save();
    }
}
