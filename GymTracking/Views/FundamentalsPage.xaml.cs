using GymTracking.ViewModels;

namespace GymTracking.Views;

public partial class FundamentalsPage : ContentPage
{
    private readonly FundamentalsViewModel _viewModel;

    public FundamentalsPage(FundamentalsViewModel viewModel)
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

    private async void OnLiftSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not FundamentalLiftListItem item)
        {
            return;
        }

        LiftsCollectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(FundamentalDetailPage), new Dictionary<string, object>
        {
            ["LiftType"] = item.Type
        });
    }
}
