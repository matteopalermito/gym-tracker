using SQLite;

namespace GymTracking.Models;

/// <summary>
/// Represents one of the four main lifts (Squat, Bench, Deadlift, Military Press)
/// with its current one-rep max, used to auto-calculate progression loads.
/// </summary>
public class FundamentalLift
{
    [PrimaryKey]
    public FundamentalLiftType Type { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Current one-rep max (kg) used to calculate the weekly progression loads.
    /// </summary>
    public double OneRepMax { get; set; }
}
