using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracking.Models;
using GymTracking.Services;

namespace GymTracking.ViewModels;

/// <summary>
/// Shows the 4 fundamental lifts (Squat, Bench, Deadlift, Military) with their
/// current one-rep max, letting the user open each one's monthly progression.
/// </summary>
public partial class FundamentalsViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    public ObservableCollection<FundamentalLiftListItem> Lifts { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    public FundamentalsViewModel(DatabaseService database)
    {
        _database = database;
    }

    [RelayCommand]
    public async Task AppearingAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var lifts = await _database.GetFundamentalLiftsAsync();

            Lifts.Clear();
            foreach (var lift in lifts.OrderBy(GetSortIndex))
            {
                Lifts.Add(new FundamentalLiftListItem
                {
                    Type = lift.Type,
                    Name = lift.Name,
                    OneRepMax = lift.OneRepMax
                });
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private static async Task OpenLiftAsync(FundamentalLiftListItem item)
    {
        if (item is null)
        {
            return;
        }

        await Shell.Current.GoToAsync($"{nameof(Views.FundamentalDetailPage)}?LiftType={item.Type}");
    }

    private static int GetSortIndex(FundamentalLift lift) => lift.Type switch
    {
        FundamentalLiftType.Squat => 0,
        FundamentalLiftType.Bench => 1,
        FundamentalLiftType.Deadlift => 2,
        FundamentalLiftType.Military => 3,
        _ => 99
    };
}
