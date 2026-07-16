using SQLite;

namespace GymTracking.Models;

/// <summary>
/// One row of a fundamental lift's monthly progression (e.g. W1: 4x3 @9 RPE).
/// The working weight is calculated automatically from the lift's one-rep max
/// using the %1RM-by-RPE table, but can be overridden manually.
/// </summary>
public class FundamentalWeekEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public FundamentalLiftType LiftType { get; set; }

    /// <summary>Week number within the block, 1 to 4.</summary>
    public int Week { get; set; }

    public int Sets { get; set; }

    public int Reps { get; set; }

    /// <summary>Target RPE (Rate of Perceived Exertion), typically 6-10.</summary>
    public double Rpe { get; set; } = 9;

    /// <summary>
    /// Calculated working weight (kg), rounded to the nearest 2.5 kg.
    /// Stored so the user can manually override it if needed.
    /// </summary>
    public double CalculatedWeight { get; set; }

    /// <summary>True when the user manually overrode the calculated weight.</summary>
    public bool IsManualOverride { get; set; }
}
