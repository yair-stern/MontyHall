namespace MontyHall.Core;

/// <summary>
/// One round of the classic Monty Hall game (host mode).
/// Doors are numbered 1..3. Flow: create -> RecordFirstChoice -> OpenGoatDoor -> RecordDecision.
/// </summary>
public sealed class Game
{
    public const int DoorCount = 3;

    private readonly Random _random;

    public int CarDoor { get; }
    public int? FirstChoice { get; private set; }
    public int? OpenedDoor { get; private set; }
    public bool? Switched { get; private set; }

    public bool IsFinished => Switched.HasValue;

    /// <summary>
    /// The door the player ends on: the first choice, or the other closed door if they switched.
    /// Null until the decision is recorded.
    /// </summary>
    public int? FinalDoor
    {
        get
        {
            if (!Switched.HasValue)
                return null;
            if (!Switched.Value)
                return FirstChoice;
            return AllDoors().Single(d => d != FirstChoice && d != OpenedDoor);
        }
    }

    /// <summary>Whether the player won. Null until the decision is recorded.</summary>
    public bool? Won
    {
        get
        {
            if (FinalDoor is not int finalDoor)
                return null;
            return finalDoor == CarDoor;
        }
    }

    /// <summary>
    /// Creates a new game with a known car door.
    /// The random source is used only when the host has two goats to choose from.
    /// </summary>
    public Game(int carDoor, Random random)
        : this(carDoor, firstChoice: null, openedDoor: null, switched: null, random)
    {
    }

    /// <summary>
    /// Restores a game at any step from saved state (for example, a DB row).
    /// Null fields mean that step has not happened yet. Inconsistent state throws.
    /// </summary>
    public Game(int carDoor, int? firstChoice, int? openedDoor, bool? switched, Random random)
    {
        EnsureValidDoor(carDoor, nameof(carDoor));

        if (firstChoice is int first)
            EnsureValidDoor(first, nameof(firstChoice));

        if (openedDoor is int opened)
        {
            if (!firstChoice.HasValue)
                throw new ArgumentException("A door cannot be opened before the first choice.", nameof(openedDoor));
            EnsureValidDoor(opened, nameof(openedDoor));
            if (opened == firstChoice || opened == carDoor)
                throw new ArgumentException("The opened door must be a goat door the player did not choose.", nameof(openedDoor));
        }

        if (switched.HasValue && !openedDoor.HasValue)
            throw new ArgumentException("A decision cannot be made before a goat door is opened.", nameof(switched));

        CarDoor = carDoor;
        FirstChoice = firstChoice;
        OpenedDoor = openedDoor;
        Switched = switched;
        _random = random;
    }

    /// <summary>Creates a new game with the car behind a random door.</summary>
    public static Game Start(Random random) =>
        new(random.Next(1, DoorCount + 1), random);

    /// <summary>Records the player's first choice.</summary>
    public void RecordFirstChoice(int door)
    {
        EnsureValidDoor(door, nameof(door));
        if (FirstChoice.HasValue)
            throw new InvalidOperationException("First door was already chosen.");

        FirstChoice = door;
    }

    /// <summary>
    /// Opens a goat door that the player did not choose and returns its number.
    /// The host never opens the player's door or the car door.
    /// Requires <see cref="RecordFirstChoice"/> to have been called first.
    /// </summary>
    public int OpenGoatDoor()
    {
        if (!FirstChoice.HasValue)
            throw new InvalidOperationException("First door must be chosen before opening a goat door.");
        if (OpenedDoor.HasValue)
            throw new InvalidOperationException("A goat door was already opened.");

        var goatDoors = AllDoors()
            .Where(d => d != FirstChoice.Value && d != CarDoor)
            .ToArray();

        // Player picked the car: two goats left, the host picks one at random.
        // Player picked a goat: only one goat left, the host must open it.
        var opened = goatDoors[_random.Next(goatDoors.Length)];

        OpenedDoor = opened;
        return opened;
    }

    /// <summary>
    /// Records the player's decision to switch (true) or stay (false).
    /// The result is available afterwards through <see cref="FinalDoor"/> and <see cref="Won"/>.
    /// </summary>
    public void RecordDecision(bool switchDoor)
    {
        if (!FirstChoice.HasValue)
            throw new InvalidOperationException("First door must be chosen before deciding.");
        if (!OpenedDoor.HasValue)
            throw new InvalidOperationException("A goat door must be opened before deciding.");
        if (IsFinished)
            throw new InvalidOperationException("Game is already finished.");

        Switched = switchDoor;
    }

    private static IEnumerable<int> AllDoors() => Enumerable.Range(1, DoorCount);

    private static void EnsureValidDoor(int door, string paramName)
    {
        if (door < 1 || door > DoorCount)
            throw new ArgumentOutOfRangeException(paramName, door, $"Door must be between 1 and {DoorCount}.");
    }
}
