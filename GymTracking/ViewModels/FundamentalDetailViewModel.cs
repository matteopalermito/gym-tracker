using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracking.Models;
using GymTracking.Services;

namespace GymTracking.ViewModels;

/// <summary>
/// Detail page view model for a single fundamental lift: lets the user set the
/// one-rep max and edit the W1-W4 progression, whose weight is auto-calculated
/// from the 1RM using the RPE table.
/// </summary>
public partial class FundamentalDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _database;
    private FundamentalLift? _lift;

    public ObservableCollection<FundamentalWeekRowViewModel> Weeks { get; } = new();

    [ObservableProperty]
    private FundamentalLiftType liftType;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private double oneRepMax;

    public FundamentalDetailViewModel(DatabaseService database)
    {
        _database = database;
    }

    /// <summary>
    /// Receives the selected lift type directly as a typed object, avoiding the
    /// string-based query parameter conversion that requires reflection-based
    /// TypeConverters (unreliable under Release/trimmed builds).
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("LiftType", out var value) && value is FundamentalLiftType type)
        {
            LiftType = type;
            _ = LoadAsync();
        }
    }

    partial void OnOneRepMaxChanged(double value)
    {
        if (_lift is null)
        {
            return;
        }

        _lift.OneRepMax = value;
        _ = _database.SaveFundamentalLiftAsync(_lift);

        foreach (var week in Weeks)
        {
            week.Recalculate(value);
        }
    }

    private async Task LoadAsync()
    {
        _lift = await _database.GetFundamentalLiftAsync(LiftType);
        if (_lift is null)
        {
            return;
        }

        Title = _lift.Name;
        oneRepMax = _lift.OneRepMax;
        OnPropertyChanged(nameof(OneRepMax));

        var entries = await _database.GetWeekEntriesAsync(LiftType);
        if (entries.Count == 0)
        {
            entries = CreateDefaultWeeks(LiftType);
            foreach (var entry in entries)
            {
                await _database.SaveWeekEntryAsync(entry);
            }
        }

        Weeks.Clear();
        foreach (var entry in entries.OrderBy(e => e.Week))
        {
            var row = new FundamentalWeekRowViewModel(entry, this);
            row.Recalculate(_lift.OneRepMax);
            Weeks.Add(row);
        }
    }

    public async Task SaveRowAsync(FundamentalWeekRowViewModel row)
    {
        await _database.SaveWeekEntryAsync(row.Entry);
    }

    /// <summary>
    /// Default 4-week progression: W1 4x3@9, W2 4x1@9, W3 4x2@8, W4 4x1@9 (deload/test).
    /// </summary>
    private static List<FundamentalWeekEntry> CreateDefaultWeeks(FundamentalLiftType type) => new()
    {
        new FundamentalWeekEntry { LiftType = type, Week = 1, Sets = 4, Reps = 3, Rpe = 9 },
        new FundamentalWeekEntry { LiftType = type, Week = 2, Sets = 4, Reps = 1, Rpe = 9 },
        new FundamentalWeekEntry { LiftType = type, Week = 3, Sets = 4, Reps = 2, Rpe = 8 },
        new FundamentalWeekEntry { LiftType = type, Week = 4, Sets = 4, Reps = 1, Rpe = 9 },
    };
}
