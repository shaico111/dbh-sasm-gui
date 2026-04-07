namespace DbhSasmGui.Services;

/// <summary>Mirrors NOTALLOWED in SessionAutoSaveManager.py for folder/session names.</summary>
public static class SessionNameValidator
{
    private static readonly HashSet<char> NotAllowed = new(": *?\"<>|\\/".ToCharArray());

    public static bool ContainsInvalidChars(string name) =>
        name.Any(c => NotAllowed.Contains(c));

    public static string? ValidateFolderOrSessionName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Name cannot be empty.";
        if (name.Contains("..", StringComparison.Ordinal))
            return "The sequence [..] is not allowed.";
        if (ContainsInvalidChars(name))
            return $"The following characters are not allowed: {string.Join(", ", NotAllowed.OrderBy(c => c))}";
        return null;
    }
}
