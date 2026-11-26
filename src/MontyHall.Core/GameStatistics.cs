namespace MontyHall.Core;

/// <summary>
/// Accumulates win counts for finished games, split by the player's decision (switch or stay).
/// </summary>
public sealed class GameStatistics
{
    public int SwitchGames { get; private set; }
    public int SwitchWins { get; private set; }
    public int StayGames { get; private set; }
    public int StayWins { get; private set; }

    /// <summary>Win rate (0..1) when the player switched, or null if no such games were added.</summary>
    public double? SwitchWinRate => Rate(SwitchWins, SwitchGames);

    /// <summary>Win rate (0..1) when the player stayed, or null if no such games were added.</summary>
    public double? StayWinRate => Rate(StayWins, StayGames);

    /// <summary>Adds a finished game to the statistics.</summary>
    public void Add(Game game)
    {
        ArgumentNullException.ThrowIfNull(game);
        if (!game.IsFinished || game.Won is not bool won || game.Switched is not bool switched)
            throw new ArgumentException("Game must be finished before it can be counted.", nameof(game));

        if (switched)
        {
            SwitchGames++;
            if (won)
                SwitchWins++;
        }
        else
        {
            StayGames++;
            if (won)
                StayWins++;
        }
    }

    private static double? Rate(int wins, int games) =>
        games == 0 ? null : (double)wins / games;
}
