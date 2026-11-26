namespace MontyHall.Core.Tests;

public class GameStatisticsTests
{
    private const int SimulatedGames = 10_000;
    private const int Seed = 12345;

    private static Game PlayFinishedGame(Random random, bool switchDoor)
    {
        var game = Game.Start(random);
        game.RecordFirstChoice(random.Next(1, Game.DoorCount + 1));
        game.OpenGoatDoor();
        game.RecordDecision(switchDoor);
        return game;
    }

    [Fact]
    public void NewStatistics_HasNoGamesAndNoRates()
    {
        var stats = new GameStatistics();

        Assert.Equal(0, stats.SwitchGames);
        Assert.Equal(0, stats.StayGames);
        Assert.Null(stats.SwitchWinRate);
        Assert.Null(stats.StayWinRate);
    }

    [Fact]
    public void Add_CountsSwitchAndStayGamesSeparately()
    {
        var stats = new GameStatistics();

        // Car behind door 1, player picks door 1: switching loses, staying wins.
        var switchedLoss = new Game(1, new Random(0));
        switchedLoss.RecordFirstChoice(1);
        switchedLoss.OpenGoatDoor();
        switchedLoss.RecordDecision(switchDoor: true);

        var stayedWin = new Game(1, new Random(0));
        stayedWin.RecordFirstChoice(1);
        stayedWin.OpenGoatDoor();
        stayedWin.RecordDecision(switchDoor: false);

        stats.Add(switchedLoss);
        stats.Add(stayedWin);

        Assert.Equal(1, stats.SwitchGames);
        Assert.Equal(0, stats.SwitchWins);
        Assert.Equal(1, stats.StayGames);
        Assert.Equal(1, stats.StayWins);
        Assert.Equal(0.0, stats.SwitchWinRate);
        Assert.Equal(1.0, stats.StayWinRate);
    }

    [Fact]
    public void Add_UnfinishedGame_Throws()
    {
        var stats = new GameStatistics();
        var game = new Game(1, new Random(0));

        Assert.Throws<ArgumentException>(() => stats.Add(game));
    }

    [Fact]
    public void Add_NullGame_Throws()
    {
        var stats = new GameStatistics();

        Assert.Throws<ArgumentNullException>(() => stats.Add(null!));
    }

    [Fact]
    public void Simulation_SwitchWinsAboutTwoThirds_AndStayWinsAboutOneThird()
    {
        var random = new Random(Seed);
        var stats = new GameStatistics();

        for (var i = 0; i < SimulatedGames; i++)
            stats.Add(PlayFinishedGame(random, switchDoor: i % 2 == 0));

        Assert.Equal(SimulatedGames / 2, stats.SwitchGames);
        Assert.Equal(SimulatedGames / 2, stats.StayGames);
        Assert.InRange(stats.SwitchWinRate!.Value, 2.0 / 3 - 0.02, 2.0 / 3 + 0.02);
        Assert.InRange(stats.StayWinRate!.Value, 1.0 / 3 - 0.02, 1.0 / 3 + 0.02);
    }
}
