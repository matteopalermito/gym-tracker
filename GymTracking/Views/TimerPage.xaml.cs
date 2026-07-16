using GymTracking.ViewModels;

namespace GymTracking.Views;

public partial class TimerPage : ContentPage
{
    private readonly TimerViewModel _viewModel;

    public TimerPage(TimerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.Initialize(Dispatcher);
    }
}
