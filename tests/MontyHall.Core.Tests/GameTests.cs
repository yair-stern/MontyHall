namespace MontyHall.Core.Tests;

public class GameTests
{
    // Every (carDoor, firstChoice) pair: 3 x 3 = 9 cases.
    public static TheoryData<int, int> AllCarAndChoicePairs()
    {
        var data = new TheoryData<int, int>();
        for (var car = 1; car <= Game.DoorCount; car++)
            for (var choice = 1; choice <= Game.DoorCount; choice++)
                data.Add(car, choice);
        return data;
    }

    private static Game GameAfterOpening(int carDoor, int firstChoice, int seed = 0)
    {
        var game = new Game(carDoor, new Random(seed));
        game.RecordFirstChoice(firstChoice);
        game.OpenGoatDoor();
        return game;
    }

    // ---- Creation ----

    [Fact]
    public void Start_PlacesCarBehindValidDoor()
    {
        for (var seed = 0; seed < 100; seed++)
        {
            var game = Game.Start(new Random(seed));
            Assert.InRange(game.CarDoor, 1, Game.DoorCount);
        }
    }

    [Fact]
    public void NewGame_HasNoChoicesAndNoResult()
    {
        var game = new Game(1, new Random(0));

        Assert.Null(game.FirstChoice);
        Assert.Null(game.OpenedDoor);
        Assert.Null(game.Switched);
        Assert.Null(game.FinalDoor);
        Assert.Null(game.Won);
        Assert.False(game.IsFinished);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(-1)]
    public void Constructor_InvalidCarDoor_Throws(int carDoor)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Game(carDoor, new Random(0)));
    }

    // ---- First choice ----

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(-1)]
    public void RecordFirstChoice_OutOfRange_Throws(int door)
    {
        var game = new Game(1, new Random(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.RecordFirstChoice(door));
    }

    [Fact]
    public void RecordFirstChoice_Twice_Throws()
    {
        var game = new Game(1, new Random(0));
        game.RecordFirstChoice(2);
        Assert.Throws<InvalidOperationException>(() => game.RecordFirstChoice(3));
    }

    // ---- Host opens a goat door ----

    [Fact]
    public void OpenGoatDoor_BeforeFirstChoice_Throws()
    {
        var game = new Game(1, new Random(0));
        Assert.Throws<InvalidOperationException>(() => game.OpenGoatDoor());
    }

    [Fact]
    public void OpenGoatDoor_Twice_Throws()
    {
        var game = GameAfterOpening(carDoor: 1, firstChoice: 2);
        Assert.Throws<InvalidOperationException>(() => game.OpenGoatDoor());
    }

    [Theory]
    [MemberData(nameof(AllCarAndChoicePairs))]
    public void OpenGoatDoor_NeverOpensPlayersDoorOrCar(int carDoor, int firstChoice)
    {
        for (var seed = 0; seed < 50; seed++)
        {
            var game = GameAfterOpening(carDoor, firstChoice, seed);

            Assert.NotEqual(firstChoice, game.OpenedDoor);
            Assert.NotEqual(carDoor, game.OpenedDoor);
            Assert.InRange(game.OpenedDoor!.Value, 1, Game.DoorCount);
        }
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(1, 3, 2)]
    [InlineData(2, 1, 3)]
    [InlineData(2, 3, 1)]
    [InlineData(3, 1, 2)]
    [InlineData(3, 2, 1)]
    public void OpenGoatDoor_PlayerChoseGoat_OpensTheOnlyOtherGoat(int carDoor, int firstChoice, int expectedOpened)
    {
        var game = new Game(carDoor, new Random(0));
        game.RecordFirstChoice(firstChoice);

        Assert.Equal(expectedOpened, game.OpenGoatDoor());
    }

    [Fact]
    public void OpenGoatDoor_PlayerChoseCar_HostPicksEitherGoat()
    {
        var opened = new HashSet<int>();
        for (var seed = 0; seed < 50; seed++)
            opened.Add(GameAfterOpening(carDoor: 1, firstChoice: 1, seed).OpenedDoor!.Value);

        Assert.Equal(new HashSet<int> { 2, 3 }, opened);
    }

    // ---- Decision and result ----

    [Fact]
    public void RecordDecision_BeforeFirstChoice_Throws()
    {
        var game = new Game(1, new Random(0));
        Assert.Throws<InvalidOperationException>(() => game.RecordDecision(true));
    }

    [Fact]
    public void RecordDecision_BeforeGoatDoorOpened_Throws()
    {
        var game = new Game(1, new Random(0));
        game.RecordFirstChoice(2);
        Assert.Throws<InvalidOperationException>(() => game.RecordDecision(true));
    }

    [Fact]
    public void RecordDecision_Twice_Throws()
    {
        var game = GameAfterOpening(carDoor: 1, firstChoice: 2);
        game.RecordDecision(true);
        Assert.Throws<InvalidOperationException>(() => game.RecordDecision(false));
    }

    [Theory]
    [MemberData(nameof(AllCarAndChoicePairs))]
    public void Stay_WinsOnlyIfFirstChoiceWasCar(int carDoor, int firstChoice)
    {
        var game = GameAfterOpening(carDoor, firstChoice);
        game.RecordDecision(switchDoor: false);

        Assert.True(game.IsFinished);
        Assert.False(game.Switched);
        Assert.Equal(firstChoice, game.FinalDoor);
        Assert.Equal(firstChoice == carDoor, game.Won);
    }

    [Theory]
    [MemberData(nameof(AllCarAndChoicePairs))]
    public void Switch_WinsOnlyIfFirstChoiceWasGoat(int carDoor, int firstChoice)
    {
        var game = GameAfterOpening(carDoor, firstChoice);
        game.RecordDecision(switchDoor: true);

        Assert.True(game.IsFinished);
        Assert.True(game.Switched);
        Assert.NotEqual(firstChoice, game.FinalDoor);
        Assert.NotEqual(game.OpenedDoor, game.FinalDoor);
        Assert.Equal(firstChoice != carDoor, game.Won);
    }
}
