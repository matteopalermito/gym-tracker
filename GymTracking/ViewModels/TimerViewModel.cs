using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace GymTracking.ViewModels;

/// <summary>
/// A simple visual rest timer (no sound) with quick preset durations,
/// start/pause/reset controls, and a manually adjustable duration.
/// </summary>
public partial class TimerViewModel : ObservableObject, IDisposable
{
    private IDispatcherTimer? _timer;

    [ObservableProperty]
    private int totalSeconds = 90;

    [ObservableProperty]
    private int remainingSeconds = 90;

    [ObservableProperty]
    private bool isRunning;

    public string TimeDisplay => TimeSpan.FromSeconds(Math.Max(RemainingSeconds, 0)).ToString(@"mm\:ss");

    public double Progress => TotalSeconds <= 0 ? 0 : Math.Clamp((double)RemainingSeconds / TotalSeconds, 0, 1);

    partial void OnRemainingSecondsChanged(int value)
    {
        OnPropertyChanged(nameof(TimeDisplay));
        OnPropertyChanged(nameof(Progress));
    }

    partial void OnTotalSecondsChanged(int value)
    {
        OnPropertyChanged(nameof(Progress));
    }

    public void Initialize(IDispatcher dispatcher)
    {
        if (_timer is not null)
        {
            return;
        }

        _timer = dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTick;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (RemainingSeconds <= 0)
        {
            Pause();
            return;
        }

        RemainingSeconds--;
    }

    [RelayCommand]
    private void SetPreset(string secondsText)
    {
        if (!int.TryParse(secondsText, out var seconds))
        {
            return;
        }

        Pause();
        TotalSeconds = seconds;
        RemainingSeconds = seconds;
    }

    [RelayCommand]
    private void StartOrPause()
    {
        if (IsRunning)
        {
            Pause();
        }
        else
        {
            Start();
        }
    }

    private void Start()
    {
        if (RemainingSeconds <= 0)
        {
            RemainingSeconds = TotalSeconds;
        }

        _timer?.Start();
        IsRunning = true;
    }

    private void Pause()
    {
        _timer?.Stop();
        IsRunning = false;
    }

    [RelayCommand]
    private void Reset()
    {
        Pause();
        RemainingSeconds = TotalSeconds;
    }

    public void Dispose()
    {
        if (_timer is not null)
        {
            _timer.Tick -= OnTick;
            _timer.Stop();
        }
    }
}
