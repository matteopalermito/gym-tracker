namespace GymTracking.Services;

/// <summary>
/// Provides %1RM lookup based on reps and target RPE (Rate of Perceived Exertion),
/// using the widely used RPE/%1RM chart (reps 1-12, RPE 6.0-10.0 in 0.5 steps).
/// Used to auto-calculate the working weight for the fundamental lifts
/// (Squat, Bench, Deadlift, Military Press) from the current one-rep max.
/// </summary>
public static class RpeTableService
{
    // Columns are RPE 10, 9.5, 9, 8.5, 8, 7.5, 7, 6.5, 6 (percent of 1RM).
    private static readonly double[] RpeColumns = { 10, 9.5, 9, 8.5, 8, 7.5, 7, 6.5, 6 };

    // Row index = reps - 1 (reps 1 to 12).
    private static readonly double[][] PercentTable =
    {
        new[] { 100.0, 97.8, 95.5, 93.9, 92.2, 90.7, 89.2, 87.8, 86.3 }, // 1 rep
        new[] { 95.5, 93.9, 92.2, 90.7, 89.2, 87.8, 86.3, 85.0, 83.7 },  // 2 reps
        new[] { 92.2, 90.7, 89.2, 87.8, 86.3, 85.0, 83.7, 82.4, 81.1 },  // 3 reps
        new[] { 89.2, 87.8, 86.3, 85.0, 83.7, 82.4, 81.1, 80.0, 78.9 },  // 4 reps
        new[] { 86.3, 85.0, 83.7, 82.4, 81.1, 80.0, 78.9, 77.6, 76.2 },  // 5 reps
        new[] { 83.7, 82.4, 81.1, 80.0, 78.9, 77.6, 76.2, 75.1, 73.9 },  // 6 reps
        new[] { 81.1, 80.0, 78.9, 77.6, 76.2, 75.1, 73.9, 72.6, 71.4 },  // 7 reps
        new[] { 78.9, 77.6, 76.2, 75.1, 73.9, 72.6, 71.4, 70.3, 69.4 },  // 8 reps
        new[] { 76.2, 75.1, 73.9, 72.6, 71.4, 70.3, 69.4, 68.5, 67.5 },  // 9 reps
        new[] { 73.9, 72.6, 71.4, 70.3, 69.4, 68.5, 67.5, 66.7, 65.7 },  // 10 reps
        new[] { 71.4, 70.3, 69.4, 68.5, 67.5, 66.7, 65.7, 65.0, 64.3 },  // 11 reps
        new[] { 70.3, 69.4, 68.5, 67.5, 66.7, 65.7, 65.0, 64.3, 63.4 },  // 12 reps
    };

    /// <summary>
    /// Returns the percentage of 1RM (0-100) for the given number of reps and target RPE.
    /// Reps are clamped to [1, 12] and RPE to [6, 10], with linear interpolation between
    /// the closest table entries when the exact value isn't in the chart.
    /// </summary>
    public static double GetPercentOf1Rm(int reps, double rpe)
    {
        reps = Math.Clamp(reps, 1, 12);
        rpe = Math.Clamp(rpe, 6, 10);

        var row = PercentTable[reps - 1];

        // RpeColumns is descending (10 -> 6). Find the two bracketing columns.
        for (var i = 0; i < RpeColumns.Length - 1; i++)
        {
            var highRpe = RpeColumns[i];
            var lowRpe = RpeColumns[i + 1];

            if (rpe <= highRpe && rpe >= lowRpe)
            {
                if (Math.Abs(highRpe - lowRpe) < 0.0001)
                {
                    return row[i];
                }

                var t = (rpe - lowRpe) / (highRpe - lowRpe);
                return row[i + 1] + (t * (row[i] - row[i + 1]));
            }
        }

        return rpe >= RpeColumns[0] ? row[0] : row[^1];
    }

    /// <summary>
    /// Calculates the working weight (kg) from the one-rep max, reps and target RPE,
    /// rounded to the nearest 2.5 kg for practical loading in the gym.
    /// </summary>
    public static double CalculateWeight(double oneRepMax, int reps, double rpe)
    {
        var percent = GetPercentOf1Rm(reps, rpe);
        var raw = oneRepMax * percent / 100.0;
        return RoundToNearest(raw, 2.5);
    }

    private static double RoundToNearest(double value, double step)
    {
        return Math.Round(value / step, MidpointRounding.AwayFromZero) * step;
    }
}
