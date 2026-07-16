using SQLite;

namespace GymTracking.Models;

/// <summary>
/// A complementary/accessory exercise added by the user (e.g. Leg extension, Bicep curl).
/// </summary>
public class AccessoryExercise
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Order in which the exercise appears in the list.</summary>
    public int SortOrder { get; set; }
}
