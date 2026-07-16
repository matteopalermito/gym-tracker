using GymTracking.Models;
using SQLite;

namespace GymTracking.Services;

/// <summary>
/// Handles all local SQLite persistence for fundamental lifts, their weekly progressions,
/// and accessory exercises with their logged entries.
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _connection;

    private static readonly (FundamentalLiftType Type, string Name)[] DefaultLifts =
    {
        (FundamentalLiftType.Squat, "Squat"),
        (FundamentalLiftType.Bench, "Bench"),
        (FundamentalLiftType.Deadlift, "Deadlift"),
        (FundamentalLiftType.Military, "Military Press"),
    };

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null)
        {
            return _connection;
        }

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "gymtracking.db3");
        _connection = new SQLiteAsyncConnection(dbPath);

        await _connection.CreateTableAsync<FundamentalLift>();
        await _connection.CreateTableAsync<FundamentalWeekEntry>();
        await _connection.CreateTableAsync<AccessoryExercise>();
        await _connection.CreateTableAsync<AccessoryLogEntry>();

        await SeedFundamentalLiftsAsync(_connection);

        return _connection;
    }

    private static async Task SeedFundamentalLiftsAsync(SQLiteAsyncConnection connection)
    {
        foreach (var (type, name) in DefaultLifts)
        {
            var existing = await connection.FindAsync<FundamentalLift>(type);
            if (existing is null)
            {
                await connection.InsertAsync(new FundamentalLift { Type = type, Name = name, OneRepMax = 0 });
            }
        }
    }

    // Fundamental lifts
    public async Task<List<FundamentalLift>> GetFundamentalLiftsAsync()
    {
        var conn = await GetConnectionAsync();
        return await conn.Table<FundamentalLift>().ToListAsync();
    }

    public async Task<FundamentalLift?> GetFundamentalLiftAsync(FundamentalLiftType type)
    {
        var conn = await GetConnectionAsync();
        return await conn.FindAsync<FundamentalLift>(type);
    }

    public async Task SaveFundamentalLiftAsync(FundamentalLift lift)
    {
        var conn = await GetConnectionAsync();
        await conn.UpdateAsync(lift);
    }

    // Fundamental week entries
    public async Task<List<FundamentalWeekEntry>> GetWeekEntriesAsync(FundamentalLiftType type)
    {
        var conn = await GetConnectionAsync();
        return await conn.Table<FundamentalWeekEntry>()
            .Where(e => e.LiftType == type)
            .OrderBy(e => e.Week)
            .ToListAsync();
    }

    public async Task SaveWeekEntryAsync(FundamentalWeekEntry entry)
    {
        var conn = await GetConnectionAsync();
        if (entry.Id == 0)
        {
            await conn.InsertAsync(entry);
        }
        else
        {
            await conn.UpdateAsync(entry);
        }
    }

    public async Task DeleteWeekEntryAsync(FundamentalWeekEntry entry)
    {
        var conn = await GetConnectionAsync();
        await conn.DeleteAsync(entry);
    }

    // Accessory exercises
    public async Task<List<AccessoryExercise>> GetAccessoryExercisesAsync()
    {
        var conn = await GetConnectionAsync();
        return await conn.Table<AccessoryExercise>().OrderBy(e => e.SortOrder).ToListAsync();
    }

    public async Task<int> SaveAccessoryExerciseAsync(AccessoryExercise exercise)
    {
        var conn = await GetConnectionAsync();
        if (exercise.Id == 0)
        {
            await conn.InsertAsync(exercise);
        }
        else
        {
            await conn.UpdateAsync(exercise);
        }

        return exercise.Id;
    }

    public async Task DeleteAccessoryExerciseAsync(AccessoryExercise exercise)
    {
        var conn = await GetConnectionAsync();
        await conn.Table<AccessoryLogEntry>().Where(l => l.ExerciseId == exercise.Id).DeleteAsync();
        await conn.DeleteAsync(exercise);
    }

    // Accessory log entries
    public async Task<List<AccessoryLogEntry>> GetLogEntriesAsync(int exerciseId)
    {
        var conn = await GetConnectionAsync();
        return await conn.Table<AccessoryLogEntry>()
            .Where(l => l.ExerciseId == exerciseId)
            .OrderByDescending(l => l.Date)
            .ToListAsync();
    }

    public async Task SaveLogEntryAsync(AccessoryLogEntry entry)
    {
        var conn = await GetConnectionAsync();
        if (entry.Id == 0)
        {
            await conn.InsertAsync(entry);
        }
        else
        {
            await conn.UpdateAsync(entry);
        }
    }

    public async Task DeleteLogEntryAsync(AccessoryLogEntry entry)
    {
        var conn = await GetConnectionAsync();
        await conn.DeleteAsync(entry);
    }
}
