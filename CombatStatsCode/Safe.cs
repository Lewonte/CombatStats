namespace CombatStats.CombatStatsCode;

/// <summary>
/// The mod is informational, so no tracker or UI failure may ever break the game call it hooks into.
/// </summary>
internal static class Safe
{
    public static void Run(string what, Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            MainFile.Logger.Warn($"{what} failed: {exception.GetType().Name}: {exception.Message}");
        }
    }
}
