using System.Windows;
using System.Windows.Controls;
using DbhSasmGui.Models;
using DbhSasmGui.Services;
using DbhSasmGui.Views;
using MessageBox = System.Windows.MessageBox;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using WinForms = System.Windows.Forms;

namespace DbhSasmGui;

public partial class MainWindow : Window
{
    private readonly UserSettingsStore _store = new();
    private AppSettings _settings = null!;
    private bool _suspendProfileSync;
    private string? _priorProfileName;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        _settings = _store.Load();
        _suspendProfileSync = true;
        ProfileCombo.Items.Clear();
        foreach (var name in _settings.Profiles.Select(p => p.Name).OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
            ProfileCombo.Items.Add(name);

        var active = _settings.Profiles.Any(p => p.Name == _settings.ActiveProfileName)
            ? _settings.ActiveProfileName
            : _settings.Profiles[0].Name;
        ProfileCombo.SelectedItem = active;
        _settings.ActiveProfileName = active;

        var profile = GetProfileByName(active);
        ProfileToUi(profile);
        UpdatePythonControlsEnabled();
        SyncUnlimitedUiFromProfile();

        _suspendProfileSync = false;
        _priorProfileName = active;
        RefreshDiskLists();
        SetStatus("Settings loaded.");
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        try
        {
            SaveCurrentProfileFromUi();
            _store.Save(_settings);
        }
        catch
        {
            // ignore on shutdown
        }
    }

    private UserProfile GetProfileByName(string name) =>
        _settings.Profiles.First(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

    private void ProfileCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suspendProfileSync)
            return;

        var newName = ProfileCombo.SelectedItem as string;
        if (string.IsNullOrEmpty(newName))
            return;

        if (!string.IsNullOrEmpty(_priorProfileName))
        {
            try
            {
                var prev = GetProfileByName(_priorProfileName);
                UiToProfile(prev);
            }
            catch
            {
                // ignore
            }
        }

        _settings.ActiveProfileName = newName;
        _priorProfileName = newName;
        _store.Save(_settings);

        var next = GetProfileByName(newName);
        ProfileToUi(next);
        UpdatePythonControlsEnabled();
        SyncUnlimitedUiFromProfile();
    }

    private void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        SaveCurrentProfileFromUi();
        _store.Save(_settings);
        SetStatus("Settings saved.");
    }

    private void SaveCurrentProfileFromUi()
    {
        if (ProfileCombo.SelectedItem is not string name)
            return;
        var p = GetProfileByName(name);
        UiToProfile(p);
    }

    private void UiToProfile(UserProfile p)
    {
        p.LegacyToolPath = LegacyToolPathBox.Text.Trim();
        p.UsePythonScript = UsePythonScriptCheck.IsChecked == true;
        p.PythonInterpreterPath = PythonPathBox.Text.Trim();
        p.GameExePath = GameExePathBox.Text.Trim();
        p.PassGameExeArgument = PassGameExeCheck.IsChecked == true;
        p.SessionName = string.IsNullOrWhiteSpace(SessionNameBox.Text) ? "default" : SessionNameBox.Text.Trim();
        p.FrequencyMinutes = int.TryParse(FrequencyBox.Text, out var f) ? f : 5;
        if (UnlimitedSavesCheck.IsChecked == true)
            p.MaxSaves = 0;
        else
            p.MaxSaves = int.TryParse(MaxSavesBox.Text, out var m) ? m : 50;
        p.DebugOutput = DebugCheck.IsChecked == true;
        p.TraceOutput = TraceCheck.IsChecked == true;
        p.WorkingDirectoryOverride = WorkingDirBox.Text.Trim();
    }

    private void ProfileToUi(UserProfile p)
    {
        LegacyToolPathBox.Text = p.LegacyToolPath;
        UsePythonScriptCheck.IsChecked = p.UsePythonScript;
        PythonPathBox.Text = p.PythonInterpreterPath;
        GameExePathBox.Text = p.GameExePath;
        PassGameExeCheck.IsChecked = p.PassGameExeArgument;
        SessionNameBox.Text = p.SessionName;
        FrequencyBox.Text = p.FrequencyMinutes.ToString();
        MaxSavesBox.Text = p.MaxSaves.ToString();
        UnlimitedSavesCheck.IsChecked = p.MaxSaves < 1;
        DebugCheck.IsChecked = p.DebugOutput;
        TraceCheck.IsChecked = p.TraceOutput;
        WorkingDirBox.Text = p.WorkingDirectoryOverride;
    }

    private void SyncUnlimitedUiFromProfile()
    {
        var p = CurrentProfile();
        var unlimited = p.MaxSaves < 1;
        UnlimitedSavesCheck.IsChecked = unlimited;
        MaxSavesBox.IsEnabled = !unlimited;
        if (unlimited)
            MaxSavesBox.Text = "0";
    }

    private UserProfile CurrentProfile() => GetProfileByName(_settings.ActiveProfileName);

    private void UnlimitedSavesCheck_Changed(object sender, RoutedEventArgs e)
    {
        if (_suspendProfileSync)
            return;
        var on = UnlimitedSavesCheck.IsChecked == true;
        MaxSavesBox.IsEnabled = !on;
        if (on)
            MaxSavesBox.Text = "0";
    }

    private void MaxSavesBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suspendProfileSync)
            return;
        if (UnlimitedSavesCheck.IsChecked == true)
            return;
    }

    private void DebugTrace_Changed(object sender, RoutedEventArgs e)
    {
        if (_suspendProfileSync)
            return;
        if (sender == TraceCheck && TraceCheck.IsChecked == true)
            DebugCheck.IsChecked = false;
        else if (sender == DebugCheck && DebugCheck.IsChecked == true)
            TraceCheck.IsChecked = false;
    }

    private void UsePythonScriptCheck_Changed(object sender, RoutedEventArgs e)
    {
        UpdatePythonControlsEnabled();
    }

    private void UpdatePythonControlsEnabled()
    {
        PythonPathBox.IsEnabled = UsePythonScriptCheck.IsChecked == true;
    }

    private void NewProfile_Click(object sender, RoutedEventArgs e)
    {
        SaveCurrentProfileFromUi();
        var dlg = new SimplePromptDialog("New profile", "Profile name:", "");
        dlg.Owner = this;
        if (dlg.ShowDialog() != true || string.IsNullOrWhiteSpace(dlg.ResultText))
            return;

        var name = dlg.ResultText.Trim();
        if (_settings.Profiles.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(this, "A profile with that name already exists.", "Duplicate", MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        var err = SessionNameValidator.ValidateFolderOrSessionName(name);
        if (err is not null)
        {
            MessageBox.Show(this, err, "Invalid profile name", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var clone = CloneProfile(CurrentProfile(), name);
        _settings.Profiles.Add(clone);
        _suspendProfileSync = true;
        ProfileCombo.Items.Add(name);
        ProfileCombo.SelectedItem = name;
        _settings.ActiveProfileName = name;
        _priorProfileName = name;
        ProfileToUi(clone);
        UpdatePythonControlsEnabled();
        SyncUnlimitedUiFromProfile();
        _suspendProfileSync = false;
        _store.Save(_settings);
        SetStatus($"Profile \"{name}\" created.");
    }

    private static UserProfile CloneProfile(UserProfile source, string newName) => new()
    {
        Name = newName,
        LegacyToolPath = source.LegacyToolPath,
        UsePythonScript = source.UsePythonScript,
        PythonInterpreterPath = source.PythonInterpreterPath,
        GameExePath = source.GameExePath,
        PassGameExeArgument = source.PassGameExeArgument,
        SessionName = source.SessionName,
        FrequencyMinutes = source.FrequencyMinutes,
        MaxSaves = source.MaxSaves,
        DebugOutput = source.DebugOutput,
        TraceOutput = source.TraceOutput,
        WorkingDirectoryOverride = source.WorkingDirectoryOverride,
    };

    private void DeleteProfile_Click(object sender, RoutedEventArgs e)
    {
        if (ProfileCombo.SelectedItem is not string name)
            return;
        if (_settings.Profiles.Count <= 1)
        {
            MessageBox.Show(this, "Cannot delete the last profile.", "Profiles", MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show(this, $"Delete profile \"{name}\"?", "Confirm", MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        SaveCurrentProfileFromUi();
        var toRemove = GetProfileByName(name);
        _settings.Profiles.Remove(toRemove);

        _suspendProfileSync = true;
        ProfileCombo.Items.Remove(name);
        var next = _settings.Profiles[0].Name;
        ProfileCombo.SelectedItem = next;
        _settings.ActiveProfileName = next;
        _priorProfileName = next;
        ProfileToUi(GetProfileByName(next));
        UpdatePythonControlsEnabled();
        SyncUnlimitedUiFromProfile();
        _suspendProfileSync = false;

        _store.Save(_settings);
        SetStatus($"Profile \"{name}\" deleted.");
    }

    private void BrowseLegacyTool_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Session Auto Save Manager",
            Filter = "Executable or script|*.exe;*.py|Programs (*.exe)|*.exe|Python (*.py)|*.py|All files|*.*",
        };
        if (dlg.ShowDialog() == true)
            LegacyToolPathBox.Text = dlg.FileName;
    }

    private void BrowsePython_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Python interpreter",
            Filter = "Executable (*.exe)|*.exe|All files|*.*",
        };
        if (dlg.ShowDialog() == true)
            PythonPathBox.Text = dlg.FileName;
    }

    private void BrowseGameExe_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Detroit: Become Human",
            Filter = "DetroitBecomeHuman.exe|DetroitBecomeHuman.exe|Programs (*.exe)|*.exe|All files|*.*",
        };
        if (dlg.ShowDialog() == true)
            GameExePathBox.Text = dlg.FileName;
    }

    private void BrowseWorkingDir_Click(object sender, RoutedEventArgs e)
    {
        using var fbd = new WinForms.FolderBrowserDialog
        {
            Description = "Working directory for the legacy tool process",
            UseDescriptionForTitle = true,
        };
        if (!string.IsNullOrWhiteSpace(WorkingDirBox.Text) && Directory.Exists(WorkingDirBox.Text))
            fbd.SelectedPath = WorkingDirBox.Text;
        if (fbd.ShowDialog() == WinForms.DialogResult.OK)
            WorkingDirBox.Text = fbd.SelectedPath;
    }

    private void GuessLegacyNextToGame_Click(object sender, RoutedEventArgs e)
    {
        var game = GameExePathBox.Text.Trim();
        if (string.IsNullOrEmpty(game) || !File.Exists(game))
        {
            MessageBox.Show(this, "Set a valid game executable path first.", "Next to game", MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var dir = Path.GetDirectoryName(game);
        if (string.IsNullOrEmpty(dir))
            return;

        var candidate = Path.Combine(dir, "SessionAutoSaveManager.exe");
        if (File.Exists(candidate))
        {
            LegacyToolPathBox.Text = candidate;
            UsePythonScriptCheck.IsChecked = false;
            UpdatePythonControlsEnabled();
            SetStatus("Legacy EXE path set next to game.");
            return;
        }

        var py = Path.Combine(dir, "src", "SessionAutoSaveManager.py");
        if (File.Exists(py))
        {
            LegacyToolPathBox.Text = py;
            UsePythonScriptCheck.IsChecked = true;
            UpdatePythonControlsEnabled();
            SetStatus("Legacy script path set (src\\SessionAutoSaveManager.py).");
            return;
        }

        MessageBox.Show(this,
            "Could not find SessionAutoSaveManager.exe or src\\SessionAutoSaveManager.py next to the game exe.",
            "Next to game", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Launch_Click(object sender, RoutedEventArgs e)
    {
        SaveCurrentProfileFromUi();
        _store.Save(_settings);

        var p = CurrentProfile();
        var result = LegacyLauncher.TryStart(p, out var cmd);
        LastCommandText.Text = cmd ?? "";
        LastCommandText.Visibility = Visibility.Visible;

        if (!result.Ok)
        {
            MessageBox.Show(this, result.ErrorMessage ?? "Launch failed.", "Launch", MessageBoxButton.OK,
                MessageBoxImage.Warning);
            SetStatus("Launch failed.");
            return;
        }

        SetStatus("Launched legacy tool (separate console window).");
    }

    private void TestHelp_Click(object sender, RoutedEventArgs e)
    {
        SaveCurrentProfileFromUi();
        _store.Save(_settings);

        var p = CurrentProfile();
        var result = LegacyLauncher.TrySmokeTest(p, out var cmd);
        LastCommandText.Text = cmd ?? "";
        LastCommandText.Visibility = Visibility.Visible;

        if (!result.Ok)
        {
            MessageBox.Show(this, result.ErrorMessage ?? "Test failed.", "Test", MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        SetStatus("Started legacy tool with -h (help).");
    }

    private void RefreshDisk_Click(object sender, RoutedEventArgs e) => RefreshDiskLists();

    private void RefreshDiskLists()
    {
        var up = SaveLayoutPaths.UserProfileRoot();
        if (string.IsNullOrEmpty(up))
        {
            SessionsList.ItemsSource = null;
            CheckpointsList.ItemsSource = null;
            SetStatus("USERPROFILE not set; cannot list saves.");
            return;
        }

        var sessions = SaveLayoutPaths.ListSessionNames();
        SessionsList.ItemsSource = sessions;
        CheckpointsList.ItemsSource = null;

        var sessionFromProfile = CurrentProfile().SessionName;
        if (sessions.Any(s => string.Equals(s, sessionFromProfile, StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var item in SessionsList.Items)
            {
                if (item is string s && string.Equals(s, sessionFromProfile, StringComparison.OrdinalIgnoreCase))
                {
                    SessionsList.SelectedItem = item;
                    break;
                }
            }
        }

        SetStatus($"Listed {sessions.Count} session folder(s).");
    }

    private void SessionsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SessionsList.SelectedItem is not string session)
        {
            CheckpointsList.ItemsSource = null;
            return;
        }

        CheckpointsList.ItemsSource = SaveLayoutPaths.ListCheckpointNames(session);
    }

    private void OpenAutosaves_Click(object sender, RoutedEventArgs e)
    {
        var path = SaveLayoutPaths.AutosavesRoot();
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
        {
            MessageBox.Show(this, "Autosaves folder does not exist yet. Launch the legacy tool once or create the folder.",
                "Explorer", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        FileExplorer.OpenFolder(path);
    }

    private void OpenLiveSave_Click(object sender, RoutedEventArgs e)
    {
        var path = SaveLayoutPaths.LiveSaveGameDirectory();
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
        {
            MessageBox.Show(this, "Live save folder not found. Start the game at least once.", "Explorer",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        FileExplorer.OpenFolder(path);
    }

    private void OpenSessionFolder_Click(object sender, RoutedEventArgs e)
    {
        if (SessionsList.SelectedItem is not string session)
        {
            MessageBox.Show(this, "Select a session.", "Explorer", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var path = SaveLayoutPaths.SessionDirectory(session);
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
            return;
        FileExplorer.OpenFolder(path);
    }

    private void OpenCheckpointFolder_Click(object sender, RoutedEventArgs e)
    {
        if (SessionsList.SelectedItem is not string session)
        {
            MessageBox.Show(this, "Select a session.", "Explorer", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (CheckpointsList.SelectedItem is not string cp)
        {
            MessageBox.Show(this, "Select a checkpoint folder.", "Explorer", MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var sessionDir = SaveLayoutPaths.SessionDirectory(session);
        if (sessionDir is null)
            return;
        var path = Path.Combine(sessionDir, cp);
        if (!Directory.Exists(path))
            return;
        FileExplorer.OpenFolder(path);
    }

    private void RenameCheckpoint_Click(object sender, RoutedEventArgs e)
    {
        if (SessionsList.SelectedItem is not string session)
        {
            MessageBox.Show(this, "Select a session.", "Rename", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (CheckpointsList.SelectedItem is not string cp)
        {
            MessageBox.Show(this, "Select a checkpoint folder.", "Rename", MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var dlg = new SimplePromptDialog("Rename checkpoint", "New folder name:", cp);
        dlg.Owner = this;
        if (dlg.ShowDialog() != true || string.IsNullOrWhiteSpace(dlg.ResultText))
            return;

        var err = SaveFolderOperations.RenameCheckpoint(session, cp, dlg.ResultText.Trim());
        if (err is not null)
        {
            MessageBox.Show(this, err, "Rename", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        RefreshDiskLists();
        SetStatus("Checkpoint renamed.");
    }

    private void DuplicateSession_Click(object sender, RoutedEventArgs e)
    {
        if (SessionsList.SelectedItem is not string session)
        {
            MessageBox.Show(this, "Select a session to duplicate.", "Duplicate session", MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        var dlg = new SimplePromptDialog("Duplicate session", "New session folder name:", session + "_copy");
        dlg.Owner = this;
        if (dlg.ShowDialog() != true || string.IsNullOrWhiteSpace(dlg.ResultText))
            return;

        var err = SaveFolderOperations.DuplicateSessionFolder(session, dlg.ResultText.Trim());
        if (err is not null)
        {
            MessageBox.Show(this, err, "Duplicate session", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        RefreshDiskLists();
        SetStatus("Session folder duplicated.");
    }

    private void SetStatus(string text) => StatusText.Text = text;
}
