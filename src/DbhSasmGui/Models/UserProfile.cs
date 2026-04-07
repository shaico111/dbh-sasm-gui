namespace DbhSasmGui.Models;

/// <summary>One named preset: maps to Session Auto Save Manager CLI flags.</summary>
public sealed class UserProfile
{
    public string Name { get; set; } = "Default";

    /// <summary>Full path to SessionAutoSaveManager.exe or SessionAutoSaveManager.py</summary>
    public string LegacyToolPath { get; set; } = "";

    /// <summary>When true, launch with Python interpreter + script path instead of EXE.</summary>
    public bool UsePythonScript { get; set; }

    /// <summary>Optional; empty = try py -3 then python on PATH.</summary>
    public string PythonInterpreterPath { get; set; } = "";

    /// <summary>Optional full path to DetroitBecomeHuman.exe</summary>
    public string GameExePath { get; set; } = "";

    /// <summary>When true, pass -e with GameExePath. When false, omit -e (registry/CWD discovery).</summary>
    public bool PassGameExeArgument { get; set; }

    public string SessionName { get; set; } = "default";

    public int FrequencyMinutes { get; set; } = 5;

    /// <summary>0 = unlimited per legacy tool readme.</summary>
    public int MaxSaves { get; set; } = 50;

    public bool DebugOutput { get; set; }

    public bool TraceOutput { get; set; }

    /// <summary>Optional override for process working directory; empty = auto (game dir or legacy dir).</summary>
    public string WorkingDirectoryOverride { get; set; } = "";
}
