using Microsoft.Extensions.DependencyInjection;

namespace GymTracking
{
    public partial class App : Application
    {
        private const string ThemePreferenceKey = "AppTheme";

        public App()
        {
            InitializeComponent();
            ApplySavedTheme();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        /// <summary>
        /// Re-applies the user's saved theme choice on every app launch, since
        /// UserAppTheme otherwise resets to Unspecified (system) each time the process starts.
        /// </summary>
        private static void ApplySavedTheme()
        {
            var saved = Preferences.Default.Get(ThemePreferenceKey, "System");
            Current!.UserAppTheme = saved switch
            {
                "Light" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };
        }
    }
}