using System.Diagnostics;

namespace DbhSasmGui.Services;

public static class FileExplorer
{
    public static void OpenFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            return;

        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = path,
            UseShellExecute = true,
        });
    }
}
