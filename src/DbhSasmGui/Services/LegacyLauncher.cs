using System.Diagnostics;
using DbhSasmGui.Models;

namespace DbhSasmGui.Services;

public static class LegacyLauncher
{
    public sealed record LaunchResult(bool Ok, string? ErrorMessage);

    /// <summary>Builds argv for the legacy tool; does not start the process.</summary>
    public static void AppendLegacyArguments(ICollection<string> args, UserProfile profile)
    {
        if (profile.TraceOutput)
        {
            args.Add("-t");
        }
        else if (profile.DebugOutput)
        {
            args.Add("-d");
        }

        args.Add("-s");
        args.Add(profile.SessionName);

        args.Add("-f");
        args.Add(profile.FrequencyMinutes.ToString());

        args.Add("-m");
        args.Add(profile.MaxSaves.ToString());

        if (profile.PassGameExeArgument && !string.IsNullOrWhiteSpace(profile.GameExePath))
        {
            args.Add("-e");
            args.Add(profile.GameExePath.Trim());
        }
    }

    /// <summary>Minimal checks for smoke test (-h); legacy tool exits on help before parsing session.</summary>
    public static string? ValidateToolOnly(UserProfile profile)
    {
        if (string.IsNullOrWhiteSpace(profile.LegacyToolPath))
            return "Set the path to Session Auto Save Manager (EXE or .py).";

        var toolPath = profile.LegacyToolPath.Trim();
        if (!File.Exists(toolPath))
            return $"Legacy tool not found:{Environment.NewLine}{toolPath}";

        var ext = Path.GetExtension(toolPath);
        var isPy = ext.Equals(".py", StringComparison.OrdinalIgnoreCase);
        if (profile.UsePythonScript && !isPy)
            return "Python mode is on, but the selected file is not a .py script.";
        if (!profile.UsePythonScript && !ext.Equals(".exe", StringComparison.OrdinalIgnoreCase))
            return "EXE mode expects a .exe file, or enable Python script mode for .py.";

        if (profile.UsePythonScript)
        {
            var (interpreter, _) = ResolvePythonInterpreter(profile.PythonInterpreterPath);
            if (interpreter is null)
                return "Could not find Python (py -3 or python). Set the interpreter path in settings.";
        }

        return null;
    }

    public static string? ValidateProfile(UserProfile profile)
    {
        var toolErr = ValidateToolOnly(profile);
        if (toolErr is not null)
            return toolErr;

        var sessionErr = SessionNameValidator.ValidateFolderOrSessionName(profile.SessionName);
        if (sessionErr is not null)
            return $"Session name: {sessionErr}";

        if (profile.FrequencyMinutes < 1)
            return "Frequency must be at least 1 minute.";

        if (profile.MaxSaves < 0)
            return "Max saves cannot be negative (use 0 for unlimited).";

        if (profile.PassGameExeArgument)
        {
            if (string.IsNullOrWhiteSpace(profile.GameExePath))
                return "Pass game path is enabled but the game executable path is empty.";
            if (!File.Exists(profile.GameExePath.Trim()))
                return $"Game executable not found:{Environment.NewLine}{profile.GameExePath}";
        }

        return null;
    }

    public static string ResolveWorkingDirectory(UserProfile profile)
    {
        var o = profile.WorkingDirectoryOverride?.Trim();
        if (!string.IsNullOrEmpty(o) && Directory.Exists(o))
            return o;

        if (!string.IsNullOrWhiteSpace(profile.GameExePath))
        {
            var game = profile.GameExePath.Trim();
            if (File.Exists(game))
            {
                var dir = Path.GetDirectoryName(game);
                if (!string.IsNullOrEmpty(dir))
                    return dir;
            }
        }

        var tool = profile.LegacyToolPath.Trim();
        var toolDir = Path.GetDirectoryName(tool);
        if (!string.IsNullOrEmpty(toolDir) && Directory.Exists(toolDir))
            return toolDir;

        return Environment.CurrentDirectory;
    }

    public static LaunchResult TryStart(UserProfile profile, out string? displayCommand)
    {
        displayCommand = null;
        var err = ValidateProfile(profile);
        if (err is not null)
            return new LaunchResult(false, err);

        var toolPath = profile.LegacyToolPath.Trim();
        var psi = new ProcessStartInfo
        {
            WorkingDirectory = ResolveWorkingDirectory(profile),
            UseShellExecute = false,
            CreateNoWindow = false,
        };

        if (profile.UsePythonScript)
        {
            var (interpreter, interpreterArgs) = ResolvePythonInterpreter(profile.PythonInterpreterPath);
            if (interpreter is null)
                return new LaunchResult(false, "Could not find Python (py -3 or python). Set the interpreter path in settings.");

            psi.FileName = interpreter;
            foreach (var a in interpreterArgs)
                psi.ArgumentList.Add(a);
            psi.ArgumentList.Add(toolPath);
        }
        else
        {
            psi.FileName = toolPath;
        }

        AppendLegacyArguments(psi.ArgumentList, profile);

        displayCommand = $"{psi.FileName} {string.Join(" ", psi.ArgumentList.Select(QuoteIfNeeded))}";

        try
        {
            Process.Start(psi);
            return new LaunchResult(true, null);
        }
        catch (Exception ex)
        {
            return new LaunchResult(false, ex.Message);
        }
    }

    private static string QuoteIfNeeded(string arg) =>
        arg.Contains(' ', StringComparison.Ordinal) || arg.Contains('"', StringComparison.Ordinal)
            ? $"\"{arg.Replace("\"", "\\\"", StringComparison.Ordinal)}\""
            : arg;

    /// <summary>Returns executable path and prefix args (e.g. -3 for py launcher).</summary>
    private static (string? Path, string[] PrefixArgs) ResolvePythonInterpreter(string? configured)
    {
        var c = configured?.Trim();
        if (!string.IsNullOrEmpty(c) && File.Exists(c))
            return (c, Array.Empty<string>());

        foreach (var candidate in new[] { "py.exe", "py", "python.exe", "python" })
        {
            var full = FindOnPath(candidate);
            if (full is null) continue;
            if (candidate.StartsWith("py", StringComparison.OrdinalIgnoreCase))
                return (full, new[] { "-3" });
            return (full, Array.Empty<string>());
        }

        return (null, Array.Empty<string>());
    }

    private static string? FindOnPath(string fileName)
    {
        var pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathEnv)) return null;

        var names = new List<string> { fileName };
        if (!fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            names.Add(fileName + ".exe");

        foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var name in names)
            {
                try
                {
                    var full = Path.Combine(dir.Trim(), name);
                    if (File.Exists(full)) return full;
                }
                catch
                {
                    // ignore bad path segments
                }
            }
        }

        return null;
    }

    /// <summary>Smoke test: run legacy tool with -h (prints help and exits).</summary>
    public static LaunchResult TrySmokeTest(UserProfile profile, out string? displayCommand)
    {
        displayCommand = null;
        var err = ValidateToolOnly(profile);
        if (err is not null)
            return new LaunchResult(false, err);

        var toolPath = profile.LegacyToolPath.Trim();
        var psi = new ProcessStartInfo
        {
            WorkingDirectory = ResolveWorkingDirectory(profile),
            UseShellExecute = false,
            CreateNoWindow = false,
        };

        if (profile.UsePythonScript)
        {
            var (interpreter, interpreterArgs) = ResolvePythonInterpreter(profile.PythonInterpreterPath);
            if (interpreter is null)
                return new LaunchResult(false, "Could not find Python interpreter.");

            psi.FileName = interpreter;
            foreach (var a in interpreterArgs)
                psi.ArgumentList.Add(a);
            psi.ArgumentList.Add(toolPath);
        }
        else
        {
            psi.FileName = toolPath;
        }

        psi.ArgumentList.Add("-h");

        displayCommand = $"{psi.FileName} {string.Join(" ", psi.ArgumentList.Select(QuoteIfNeeded))}";

        try
        {
            Process.Start(psi);
            return new LaunchResult(true, null);
        }
        catch (Exception ex)
        {
            return new LaunchResult(false, ex.Message);
        }
    }
}
