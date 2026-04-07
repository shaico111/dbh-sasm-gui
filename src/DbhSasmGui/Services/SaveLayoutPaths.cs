namespace DbhSasmGui.Services;

public static class SaveLayoutPaths
{
    public static string? UserProfileRoot()
    {
        var p = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return string.IsNullOrEmpty(p) ? null : p;
    }

    public static string? QuanticDreamRoot()
    {
        var up = UserProfileRoot();
        if (up is null) return null;
        return Path.Combine(up, "Saved Games", "Quantic Dream");
    }

    public static string? AutosavesRoot()
    {
        var qd = QuanticDreamRoot();
        if (qd is null) return null;
        return Path.Combine(qd, "autosaves");
    }

    public static string? LiveSaveGameDirectory()
    {
        var qd = QuanticDreamRoot();
        if (qd is null) return null;
        return Path.Combine(qd, "Detroit Become Human");
    }

    public static string? SessionDirectory(string sessionName)
    {
        var root = AutosavesRoot();
        if (root is null || string.IsNullOrWhiteSpace(sessionName)) return null;
        return Path.Combine(root, sessionName);
    }

    /// <summary>Subfolder names under autosaves, oldest-first (creation time) to match legacy listdirbydate.</summary>
    public static IReadOnlyList<string> ListSessionNames()
    {
        var root = AutosavesRoot();
        if (root is null || !Directory.Exists(root))
            return Array.Empty<string>();

        return Directory.EnumerateDirectories(root)
            .Select(d => new DirectoryInfo(d))
            .OrderBy(di => di.CreationTimeUtc)
            .Select(di => di.Name)
            .ToList();
    }

    /// <summary>Checkpoint folder names under a session; creation order then reversed for display like legacy menu (newest first).</summary>
    public static IReadOnlyList<string> ListCheckpointNames(string sessionName)
    {
        var sessionDir = SessionDirectory(sessionName);
        if (sessionDir is null || !Directory.Exists(sessionDir))
            return Array.Empty<string>();

        var ordered = Directory.EnumerateDirectories(sessionDir)
            .Select(d => new DirectoryInfo(d))
            .OrderBy(di => di.CreationTimeUtc)
            .Select(di => di.Name)
            .ToList();

        ordered.Reverse();
        return ordered;
    }
}
