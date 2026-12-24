using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MontyHall.Api.Data;
using MontyHall.Api.Dtos;
using MontyHall.Core;

namespace MontyHall.Api.Controllers;

[ApiController]
[Route("api/games")]
public class GamesController(MontyHallDbContext db, ILogger<GamesController> logger) : ControllerBase
{
    /// <summary>
    /// Plays the next move of the current game.
    /// First call: <c>{ "firstChoice": 2 }</c> returns the opened goat door.
    /// Second call: <c>{ "switch": true }</c> returns the result and the statistics, then a new game is prepared.
    /// </summary>
    [HttpPatch("current")]
    [ProducesResponseType<OpenedDoorResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<GameResultResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult PlayMove(GameMoveRequest request)
    {
        if (request.FirstChoice.HasValue == request.Switch.HasValue)
            return Problem("Send exactly one of 'firstChoice' or 'switch'.", statusCode: StatusCodes.Status400BadRequest);

        var record = GetOrCreateCurrentGame();
        var game = record.ToGame();

        try
        {
            if (request.FirstChoice is int door)
                return FirstMove(record, game, door);

            return Decision(record, game, request.Switch!.Value);
        }
        catch (InvalidOperationException ex)
        {
            // Steps sent in the wrong order (for example, a decision before the first choice).
            return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>
    /// First PATCH: records the player's door, lets the host open a goat door,
    /// saves both to the DB, and returns the opened door.
    /// </summary>
    private IActionResult FirstMove(GameRecord record, Game game, int door)
    {
        // a. Record the choice. b. Open a goat door.
        game.RecordFirstChoice(door);
        game.OpenGoatDoor();

        // Copy the state from the game, not from the request: Game is the source of truth.
        record.FirstChoice = game.FirstChoice;
        record.OpenedDoor = game.OpenedDoor;
        db.SaveChanges();

        return Ok(new OpenedDoorResponse(game.OpenedDoor!.Value));
    }

    /// <summary>
    /// Second PATCH: records switch or stay, saves the result to the DB,
    /// adds the next game, and returns the result with the statistics.
    /// </summary>
    private IActionResult Decision(GameRecord record, Game game, bool switchDoor)
    {
        // a. Record the decision. b. Compute the final door and the result.
        game.RecordDecision(switchDoor);

        // Copy the state from the game, not from the request: Game is the source of truth.
        record.Switched = game.Switched;
        record.FinalDoor = game.FinalDoor;
        record.Won = game.Won;

        // Prepare the next game.
        db.Games.Add(GameRecord.NewGame());
        db.SaveChanges();

        return Ok(new GameResultResponse(game.CarDoor, game.FinalDoor!.Value, game.Won!.Value, BuildStatistics()));
    }

    /// <summary>
    /// Returns the unfinished game in the DB. Exactly one is expected;
    /// any other count is logged as a warning and handled without failing.
    /// </summary>
    private GameRecord GetOrCreateCurrentGame()
    {
        var unfinished = db.Games.Where(g => g.Won == null).OrderBy(g => g.Id).ToList();

        if (unfinished.Count > 1)
            logger.LogWarning("Found {Count} unfinished games; expected one. Using the oldest.", unfinished.Count);

        if (unfinished.Count > 0)
            return unfinished[0];

        // Normally created at startup or after the previous game; this is a safety net.
        logger.LogWarning("No unfinished game found; expected one. Creating a new game.");
        var record = GameRecord.NewGame();
        db.Games.Add(record);
        db.SaveChanges();
        return record;
    }

    /// <summary>Counts all finished games in the DB with <see cref="GameStatistics"/>.</summary>
    private StatisticsResponse BuildStatistics()
    {
        var stats = new GameStatistics();
        foreach (var finished in db.Games.AsNoTracking().Where(g => g.Won != null))
            stats.Add(finished.ToGame());

        return new StatisticsResponse(
            stats.SwitchGames, stats.SwitchWins, stats.SwitchWinRate,
            stats.StayGames, stats.StayWins, stats.StayWinRate);
    }
}
