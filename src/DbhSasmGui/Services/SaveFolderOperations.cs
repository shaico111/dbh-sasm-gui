namespace DbhSasmGui.Services;

public static class SaveFolderOperations
{
    public static string? RenameCheckpoint(string sessionName, string checkpointFolderName, string newName)
    {
        var err = SessionNameValidator.ValidateFolderOrSessionName(newName);
        if (err is not null)
            return err;

        var sessionDir = SaveLayoutPaths.SessionDirectory(sessionName);
        if (sessionDir is null || !Directory.Exists(sessionDir))
            return "Session folder not found.";

        var src = Path.Combine(sessionDir, checkpointFolderName);
        if (!Directory.Exists(src))
            return "Checkpoint folder not found.";

        var dst = Path.Combine(sessionDir, newName);
        if (Directory.Exists(dst))
            return $"A folder named \"{newName}\" already exists.";

        try
        {
            Directory.Move(src, dst);
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string? DuplicateSessionFolder(string sourceSessionName, string newSessionName)
    {
        var err = SessionNameValidator.ValidateFolderOrSessionName(newSessionName);
        if (err is not null)
            return err;

        var root = SaveLayoutPaths.AutosavesRoot();
        if (root is null || !Directory.Exists(root))
            return "Autosaves folder does not exist yet.";

        var src = Path.Combine(root, sourceSessionName);
        if (!Directory.Exists(src))
            return "Source session folder not found.";

        var dst = Path.Combine(root, newSessionName);
        if (Directory.Exists(dst))
            return $"A session named \"{newSessionName}\" already exists.";

        try
        {
            CopyDirectoryRecursive(src, dst);
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    private static void CopyDirectoryRecursive(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            var name = Path.GetFileName(file);
            File.Copy(file, Path.Combine(destDir, name), overwrite: false);
        }

        foreach (var sub in Directory.GetDirectories(sourceDir))
        {
            var name = Path.GetFileName(sub);
            CopyDirectoryRecursive(sub, Path.Combine(destDir, name));
        }
    }
}
