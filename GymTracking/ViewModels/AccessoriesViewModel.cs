using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracking.Models;
using GymTracking.Services;

namespace GymTracking.ViewModels;

/// <summary>
/// Shows the list of accessory (complementary) exercises, letting the user
/// add new ones, remove existing ones, and open each to log a new set/rep/weight entry.
/// </summary>
public partial class AccessoriesViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    public ObservableCollection<AccessoryExercise> Exercises { get; } = new();

    [ObservableProperty]
    private string newExerciseName = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public AccessoriesViewModel(DatabaseService database)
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
            var exercises = await _database.GetAccessoryExercisesAsync();
            Exercises.Clear();
            foreach (var exercise in exercises)
            {
                Exercises.Add(exercise);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddExerciseAsync()
    {
        var name = NewExerciseName?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        var exercise = new AccessoryExercise
        {
            Name = name,
            SortOrder = Exercises.Count
        };

        await _database.SaveAccessoryExerciseAsync(exercise);
        Exercises.Add(exercise);
        NewExerciseName = string.Empty;
    }

    [RelayCommand]
    private async Task RemoveExerciseAsync(AccessoryExercise exercise)
    {
        if (exercise is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlert(
            "Remove exercise",
            $"Remove \"{exercise.Name}\" and all its history?",
            "Remove",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        await _database.DeleteAccessoryExerciseAsync(exercise);
        Exercises.Remove(exercise);
    }

    [RelayCommand]
    private static async Task OpenExerciseAsync(AccessoryExercise exercise)
    {
        if (exercise is null)
        {
            return;
        }

        await Shell.Current.GoToAsync(nameof(Views.ExerciseDetailPage), new Dictionary<string, object>
        {
            ["ExerciseId"] = exercise.Id,
            ["ExerciseName"] = exercise.Name
        });
    }
}
