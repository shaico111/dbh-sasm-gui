namespace DbhSasmGui.Models;

public sealed class AppSettings
{
    public string ActiveProfileName { get; set; } = "Default";

    public List<UserProfile> Profiles { get; set; } = new();
}
