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
}
