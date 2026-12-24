using MontyHall.Core;

namespace MontyHall.Api.Data;

/// <summary>
/// One row in the Games table. Nullable fields stay empty until that step of the game happens.
/// </summary>
public class GameRecord
{
    public int Id { get; set; }
    public int CarDoor { get; set; }
    public int? FirstChoice { get; set; }
    public int? OpenedDoor { get; set; }
    public bool? Switched { get; set; }
    public int? FinalDoor { get; set; }
    public bool? Won { get; set; }

    /// <summary>A row for a new game: car door drawn by the game rules, all other fields empty.</summary>
    public static GameRecord NewGame() => new() { CarDoor = Game.Start(Random.Shared).CarDoor };

    /// <summary>
    /// Creates a <see cref="Game"/> with the state saved in this row,
    /// so the game continues from the step where it stopped.
    /// Changes made to the returned game are not written back to this row.
    /// </summary>
    public Game ToGame() => new(CarDoor, FirstChoice, OpenedDoor, Switched, Random.Shared);
}
