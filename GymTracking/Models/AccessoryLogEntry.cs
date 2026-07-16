using SQLite;

namespace GymTracking.Models;

/// <summary>
/// A single logged configuration for an accessory exercise: sets, reps, weight used,
/// and whether that weight should stay the same, go up, or go down next time.
/// </summary>
public class AccessoryLogEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ExerciseId { get; set; }

    public int Sets { get; set; }

    public int Reps { get; set; }

    /// <summary>Weight used (kg). Free text is supported via <see cref="Note"/> for cases like 12+12.</summary>
    public double Weight { get; set; }

    public PerformanceStatus Status { get; set; } = PerformanceStatus.Ok;

    /// <summary>Optional free-text note, e.g. "12+12" for dumbbell pairs, or extra comments.</summary>
    public string? Note { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;
}
