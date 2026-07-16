using GymTracking.Services;
using GymTracking.ViewModels;
using GymTracking.Views;
using Microsoft.Extensions.Logging;

namespace GymTracking
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<DatabaseService>();

            builder.Services.AddTransient<FundamentalsViewModel>();
            builder.Services.AddTransient<FundamentalsPage>();

            builder.Services.AddTransient<FundamentalDetailViewModel>();
            builder.Services.AddTransient<FundamentalDetailPage>();

            builder.Services.AddTransient<AccessoriesViewModel>();
            builder.Services.AddTransient<AccessoriesPage>();

            builder.Services.AddTransient<ExerciseDetailViewModel>();
            builder.Services.AddTransient<ExerciseDetailPage>();

            builder.Services.AddTransient<TimerViewModel>();
            builder.Services.AddTransient<TimerPage>();

            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<SettingsPage>();

            return builder.Build();
        }
    }
}
