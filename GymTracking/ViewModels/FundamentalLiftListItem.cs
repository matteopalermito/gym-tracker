using CommunityToolkit.Mvvm.ComponentModel;
using GymTracking.Models;

namespace GymTracking.ViewModels;

/// <summary>
/// Display item for a fundamental lift shown in the Fundamentals list page.
/// </summary>
public partial class FundamentalLiftListItem : ObservableObject
{
    public FundamentalLiftType Type { get; set; }

    public string Name { get; set; } = string.Empty;

    [ObservableProperty]
    private double oneRepMax;
}
