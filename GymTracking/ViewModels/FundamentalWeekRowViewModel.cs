using CommunityToolkit.Mvvm.ComponentModel;
using GymTracking.Models;
using GymTracking.Services;

namespace GymTracking.ViewModels;

/// <summary>
/// One editable row of the W1-W4 progression grid for a fundamental lift.
/// The weight is auto-calculated from the lift's one-rep max unless manually overridden.
/// </summary>
public partial class FundamentalWeekRowViewModel : ObservableObject
{
    private readonly FundamentalDetailViewModel _parent;

    public FundamentalWeekRowViewModel(FundamentalWeekEntry entry, FundamentalDetailViewModel parent)
    {
        _parent = parent;
        Entry = entry;
        week = entry.Week;
        sets = entry.Sets;
        reps = entry.Reps;
        rpe = entry.Rpe;
        calculatedWeight = entry.CalculatedWeight;
        isManualOverride = entry.IsManualOverride;
    }

    public FundamentalWeekEntry Entry { get; }

    [ObservableProperty]
    private int week;

    [ObservableProperty]
    private int sets;

    [ObservableProperty]
    private int reps;

    [ObservableProperty]
    private double rpe;

    [ObservableProperty]
    private double calculatedWeight;

    [ObservableProperty]
    private bool isManualOverride;

    partial void OnSetsChanged(int value) => SyncAndRecalculate();
    partial void OnRepsChanged(int value) => SyncAndRecalculate();
    partial void OnRpeChanged(double value) => SyncAndRecalculate();

    partial void OnCalculatedWeightChanged(double value)
    {
        Entry.CalculatedWeight = value;
        _ = _parent.SaveRowAsync(this);
    }

    /// <summary>Recalculates the weight from the current 1RM unless the user manually overrode it.</summary>
    public void Recalculate(double oneRepMax)
    {
        if (!IsManualOverride)
        {
            CalculatedWeight = RpeTableService.CalculateWeight(oneRepMax, Reps, Rpe);
        }
    }

    public void SetManualWeight(double weight)
    {
        IsManualOverride = true;
        Entry.IsManualOverride = true;
        CalculatedWeight = weight;
    }

    public void ResetToAuto(double oneRepMax)
    {
        IsManualOverride = false;
        Entry.IsManualOverride = false;
        Recalculate(oneRepMax);
    }

    private void SyncAndRecalculate()
    {
        Entry.Sets = Sets;
        Entry.Reps = Reps;
        Entry.Rpe = Rpe;
        Recalculate(_parent.OneRepMax);
        _ = _parent.SaveRowAsync(this);
    }
}
