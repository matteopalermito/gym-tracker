using GymTracking.Models;
using GymTracking.ViewModels;

namespace GymTracking.Views;

public partial class AccessoriesPage : ContentPage
{
    private readonly AccessoriesViewModel _viewModel;

    public AccessoriesPage(AccessoriesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.AppearingCommand.ExecuteAsync(null);
    }

    private async void OnExerciseSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not AccessoryExercise exercise)
        {
            return;
        }

        ExercisesCollectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ExerciseDetailPage), new Dictionary<string, object>
        {
            ["ExerciseId"] = exercise.Id,
            ["ExerciseName"] = exercise.Name
        });
    }
}
