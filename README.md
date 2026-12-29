# Monty Hall

A small ASP.NET Core Web API that simulates the classic Monty Hall game. You play it round after round through Swagger. Every game is saved in SQLite, and every finished game returns the cumulative win rates for switching and for staying.

![Result of a finished game with cumulative statistics](docs/images/swagger-step2-response.png)

*After 21 games with switching and 3 with staying: switching won 62% of the time, staying won 33%.*

## The idea behind it

There are three doors: a car is behind one, and goats are behind the other two. The player picks a door. The host, who knows where the car is, then opens a goat door the player did not pick. The player can stay with the first choice or switch to the other closed door. The probability of winning is exactly 2/3 when switching and 1/3 when staying. In real play the observed rates come close to these values, but not exactly.

The puzzle is named after Monty Hall, host of the TV game show *Let's Make a Deal*.

The puzzle is famous because intuition says the odds are 50/50. That intuition is correct for a different game, one in which a friend who does not know where the car is opens a door at random. In about a third of those games the friend reveals the car, and the round ends at once. The games that reach the second stage are 50/50. In the host's game, the host has to avoid both the car and the player's door. That constraint is what makes switching worth it.

This version simulates the host's game only.

## Tech stack

- .NET 10, C#
- ASP.NET Core Web API (controllers)
- EF Core with SQLite
- Built-in OpenAPI document and Swagger UI
- xUnit

## Project structure

```
src/MontyHall.Core          Pure game logic: no web, no database
  Game.cs                   Rules: the first choice, the host opening a goat door, the decision, the result
  GameStatistics.cs         Win counts and win rates for switch and for stay
src/MontyHall.Api           Web API
  Controllers/GamesController.cs
  Data/                     GameRecord (a row in the Games table), DbContext
  Dtos/                     JSON request and response shapes
tests/MontyHall.Core.Tests  67 unit tests
docs/SPEC.md                The specification the project was built from
```

## Running it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project src/MontyHall.Api
```

Then open `http://localhost:5295/swagger`. The database file (`montyhall.db`) is created on first start.

Run the tests:

```
dotnet test
```

## How to play

A game is two calls to the same endpoint, `PATCH /api/games/current`.

To send a call in Swagger:

1. Click the `PATCH /api/games/current` row to expand it.
2. Click **Try it out**.
3. Replace the example in **Request body** with your JSON.
4. Click **Execute**. The answer appears below, under **Server response**.

**Step 1: pick a door.** The host then opens a goat door that you did not pick.

Request:
```json
{ "firstChoice": 1 }
```
Response: the door the host opened.
```json
{ "openedDoor": 3 }
```

**Step 2: switch or stay.** The server finishes the game and prepares a new one for the next round.

Request (`true` to switch, `false` to stay):
```json
{ "switch": true }
```
Response: the result of the game, and the statistics of all finished games.
```json
{
  "carDoor": 2,
  "finalDoor": 2,
  "won": true,
  "statistics": {
    "switchGames": 21, "switchWins": 13, "switchWinRate": 0.619,
    "stayGames": 3, "stayWins": 1, "stayWinRate": 0.333
  }
}
```

Win rates are fractions from 0 to 1 (0.619 means 61.9%). This follows the international standard for ratios (SI, ISO 80000-1). Showing them as percentages is left to the client.

### Errors

| Case | Status |
|---|---|
| `firstChoice` outside 1–3 | **400** Bad Request |
| Both fields sent, or neither | **400** Bad Request |
| Steps out of order, for example `switch` before `firstChoice` | **409** Conflict |
| Any HTTP method other than `PATCH` | **405** Method Not Allowed |

![409 Conflict: decision before the first choice](docs/images/swagger-error409.png)

<details>
<summary>More screenshots</summary>

Step 1, request and response:

![Step 1 request](docs/images/swagger-step1-request.png)
![Step 1 response](docs/images/swagger-step1-response.png)

Step 2, request:

![Step 2 request](docs/images/swagger-step2-request.png)

An invalid request, and its 400 response:

![Invalid request](docs/images/swagger-invalid-request.png)
![400 Bad Request](docs/images/swagger-error400.png)

</details>

## Design decisions

- **Pure logic first.** `MontyHall.Core` has no dependency on the web or the database. The rules were written and tested before the API existed.
- **Randomness is injected.** `Game` takes a `Random`, so tests can use a fixed seed. One test plays 10,000 seeded games and checks that switching wins about 2/3 of the time and staying about 1/3.
- **`Game` is the source of truth.** HTTP is stateless, so every request loads the database row, rebuilds a `Game` from it with a restore constructor, applies the move, and copies the new state back to the row. The restore constructor rejects inconsistent saved state. For example, an opened door that is the car or the player's own choice throws an exception.
- **The game exists before the guess.** The car's door is drawn and saved when the game is created, before the player picks. Anyone with access to the database can check that the software is not cheating.
- **400 compared with 409.** A request that is malformed gets 400. A well-formed request that does not fit the current state of the game gets 409.

## Known limitations

- **One endpoint, two response shapes.** The first move and the decision return different JSON. OpenAPI can list only one schema per status code, so Swagger documents only the decision's response. Splitting the endpoint into two (planned) fixes this. OpenAPI's `oneOf` would also work.
- **Single player.** There is one current game, and simultaneous requests are not handled. The API logs a warning if it finds more or fewer than one unfinished game.
- **Numbers sent as strings are accepted.** `"2"` is accepted as well as `2`. This is the ASP.NET Core default, so Swagger shows a `pattern` on numeric fields.

## Possible next steps

- Friend mode: the door is opened by someone who does not know where the car is. This version would include statistics for games that end early.
- Separate endpoints (`POST` to create a game, `PATCH` for moves, `GET` for statistics).
- A small client UI.
