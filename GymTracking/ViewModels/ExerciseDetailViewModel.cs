using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracking.Models;
using GymTracking.Services;

namespace GymTracking.ViewModels;

/// <summary>
/// Detail view model for a single accessory exercise: lets the user log a new
/// set/rep/weight configuration with an Ok/Up/Down status, and browse past entries
/// so they know what they did last time (even across different routines).
/// </summary>
public partial class ExerciseDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _database;

    public ObservableCollection<AccessoryLogEntry> History { get; } = new();

    public List<PerformanceStatus> StatusOptions { get; } = Enum.GetValues<PerformanceStatus>().ToList();

    [ObservableProperty]
    private int exerciseId;

    [ObservableProperty]
    private string exerciseName = string.Empty;

    [ObservableProperty]
    private int newSets = 3;

    [ObservableProperty]
    private int newReps = 10;

    [ObservableProperty]
    private double newWeight;

    [ObservableProperty]
    private PerformanceStatus newStatus = PerformanceStatus.Ok;

    [ObservableProperty]
    private string? newNote;

    public ExerciseDetailViewModel(DatabaseService database)
    {
        _database = database;
    }

    /// <summary>
    /// Receives the exercise id/name directly as typed values, avoiding string-based
    /// query parameter conversion that is unreliable under Release/trimmed builds.
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ExerciseId", out var idValue) && idValue is int id)
        {
            ExerciseId = id;
        }

        if (query.TryGetValue("ExerciseName", out var nameValue) && nameValue is string name)
        {
            ExerciseName = name;
        }

        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var entries = await _database.GetLogEntriesAsync(ExerciseId);
        History.Clear();
        foreach (var entry in entries)
        {
            History.Add(entry);
        }

        // Pre-fill the new entry form with the most recent values as a starting point.
        var last = entries.FirstOrDefault();
        if (last is not null)
        {
            NewSets = last.Sets;
            NewReps = last.Reps;
            NewWeight = last.Weight;
        }
    }

    [RelayCommand]
    private async Task AddEntryAsync()
    {
        var entry = new AccessoryLogEntry
        {
            ExerciseId = ExerciseId,
            Sets = NewSets,
            Reps = NewReps,
            Weight = NewWeight,
            Status = NewStatus,
            Note = string.IsNullOrWhiteSpace(NewNote) ? null : NewNote.Trim(),
            Date = DateTime.Now
        };

        await _database.SaveLogEntryAsync(entry);
        History.Insert(0, entry);
        NewNote = string.Empty;
    }

    [RelayCommand]
    private async Task RemoveEntryAsync(AccessoryLogEntry entry)
    {
        if (entry is null)
        {
            return;
        }

        await _database.DeleteLogEntryAsync(entry);
        History.Remove(entry);
    }
}
