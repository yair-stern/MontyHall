namespace MontyHall.Core.Tests;

/// <summary>Tests for restoring a game from saved state (the DB row constructor).</summary>
public class GameRestoreTests
{
    private static Game Restore(int carDoor, int? firstChoice, int? openedDoor, bool? switched) =>
        new(carDoor, firstChoice, openedDoor, switched, new Random(0));

    // ---- Valid states ----

    [Fact]
    public void Restore_NothingRecorded_IsLikeNewGame()
    {
        var game = Restore(carDoor: 2, firstChoice: null, openedDoor: null, switched: null);

        Assert.Equal(2, game.CarDoor);
        Assert.Null(game.FirstChoice);
        Assert.Null(game.OpenedDoor);
        Assert.Null(game.Switched);
    }

    [Fact]
    public void Restore_AfterFirstChoice_HostCanOpenGoatDoor()
    {
        var game = Restore(carDoor: 1, firstChoice: 2, openedDoor: null, switched: null);

        var opened = game.OpenGoatDoor();

        Assert.Equal(3, opened);
    }

    [Fact]
    public void Restore_AfterOpening_KeepsSavedOpenedDoor()
    {
        // Player chose the car, so the host had two goats. The saved door must be kept, not drawn again.
        var game = Restore(carDoor: 1, firstChoice: 1, openedDoor: 2, switched: null);

        game.RecordDecision(switchDoor: true);

        Assert.Equal(2, game.OpenedDoor);
        Assert.Equal(3, game.FinalDoor);
        Assert.False(game.Won);
    }

    [Fact]
    public void Restore_AfterOpening_OpenGoatDoorAgain_Throws()
    {
        var game = Restore(carDoor: 1, firstChoice: 1, openedDoor: 2, switched: null);

        Assert.Throws<InvalidOperationException>(() => game.OpenGoatDoor());
    }

    [Fact]
    public void Restore_Finished_ComputesResultAndRejectsNewDecision()
    {
        var game = Restore(carDoor: 3, firstChoice: 1, openedDoor: 2, switched: true);

        Assert.True(game.IsFinished);
        Assert.Equal(3, game.FinalDoor);
        Assert.True(game.Won);
        Assert.Throws<InvalidOperationException>(() => game.RecordDecision(false));
    }

    // ---- Inconsistent states ----

    [Theory]
    [InlineData(0, null, null)]
    [InlineData(4, null, null)]
    [InlineData(1, 0, null)]
    [InlineData(1, 4, null)]
    [InlineData(1, 2, 4)]
    public void Restore_DoorOutOfRange_Throws(int carDoor, int? firstChoice, int? openedDoor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Restore(carDoor, firstChoice, openedDoor, switched: null));
    }

    [Fact]
    public void Restore_OpenedDoorWithoutFirstChoice_Throws()
    {
        Assert.Throws<ArgumentException>(() => Restore(carDoor: 1, firstChoice: null, openedDoor: 2, switched: null));
    }

    [Fact]
    public void Restore_DecisionWithoutOpenedDoor_Throws()
    {
        Assert.Throws<ArgumentException>(() => Restore(carDoor: 1, firstChoice: 2, openedDoor: null, switched: true));
    }

    [Fact]
    public void Restore_OpenedDoorIsPlayersChoice_Throws()
    {
        Assert.Throws<ArgumentException>(() => Restore(carDoor: 1, firstChoice: 2, openedDoor: 2, switched: null));
    }

    [Fact]
    public void Restore_OpenedDoorIsCar_Throws()
    {
        Assert.Throws<ArgumentException>(() => Restore(carDoor: 1, firstChoice: 2, openedDoor: 1, switched: null));
    }
}
