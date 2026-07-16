using CommunityToolkit.Mvvm.ComponentModel;

namespace GymTracking.ViewModels;

/// <summary>
/// Lets the user switch between Light, Dark, or follow the system theme.
/// The choice is applied immediately and persisted between app launches.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private const string ThemePreferenceKey = "AppTheme";

    public List<string> ThemeOptions { get; } = new() { "System", "Light", "Dark" };

    [ObservableProperty]
    private string selectedTheme;

    public SettingsViewModel()
    {
        selectedTheme = Preferences.Default.Get(ThemePreferenceKey, "System");
        ApplyTheme(selectedTheme);
    }

    partial void OnSelectedThemeChanged(string value)
    {
        Preferences.Default.Set(ThemePreferenceKey, value);
        ApplyTheme(value);
    }

    private static void ApplyTheme(string theme)
    {
        if (Application.Current is null)
        {
            return;
        }

        Application.Current.UserAppTheme = theme switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }
}
