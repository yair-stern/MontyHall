using System.ComponentModel.DataAnnotations;

namespace MontyHall.Api.Dtos;

/// <summary>
/// Body of PATCH /api/games/current. Send exactly one field:
/// <c>{ "firstChoice": 2 }</c> for the first move, or <c>{ "switch": true }</c> for the decision.
/// </summary>
public class GameMoveRequest
{
    [Range(1, 3)]
    public int? FirstChoice { get; init; }

    public bool? Switch { get; init; }
}

/// <summary>Answer to the first move: the goat door the host opened.</summary>
public record OpenedDoorResponse(int OpenedDoor);

/// <summary>Answer to the decision: the game result and the cumulative statistics.</summary>
public record GameResultResponse(
    int CarDoor,
    int FinalDoor,
    bool Won,
    StatisticsResponse Statistics);

/// <summary>Cumulative statistics over all finished games. Win rates are fractions (0..1).</summary>
public record StatisticsResponse(
    int SwitchGames,
    int SwitchWins,
    double? SwitchWinRate,
    int StayGames,
    int StayWins,
    double? StayWinRate);
