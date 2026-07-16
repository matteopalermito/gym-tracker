using GymTracking.ViewModels;

namespace GymTracking.Views;

public partial class FundamentalDetailPage : ContentPage
{
    public FundamentalDetailPage(FundamentalDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
