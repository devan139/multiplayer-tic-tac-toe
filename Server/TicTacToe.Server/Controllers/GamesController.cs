using Microsoft.AspNetCore.Mvc;
using TicTacToe.Server.DTOs;
using TicTacToe.Server.Services;

namespace TicTacToe.Server.Controllers;

/// <summary>
/// Handles REST API requests for Tic Tac Toe multiplayer game sessions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly GameService _gameService;

    public GamesController(GameService gameService)
    {
        _gameService = gameService;
    }

    /// <summary>
    /// Creates a new game session and returns the host player's secret authentication token.
    /// </summary>
    /// <param name="dto">The creation payload containing host player name.</param>
    [HttpPost]
    public IActionResult CreateGame([FromBody] CreateGameDto dto)
    {
        var (game, player) = _gameService.CreateGame(dto.PlayerName);
        return CreatedAtAction(nameof(GetGame), new { joinCode = game.JoinCode }, new
        {
            Game = GameDto.FromGame(game),
            Player = PlayerDto.FromPlayer(player)
        });
    }

    /// <summary>
    /// Gets the current public state of a game session by join code.
    /// </summary>
    /// <param name="joinCode">The 6-character alphanumeric join code.</param>
    [HttpGet("{joinCode}")]
    public IActionResult GetGame(string joinCode)
    {
        var game = _gameService.GetGameByJoinCode(joinCode);
        if (game == null)
        {
            return NotFound(new { Message = "Game not found." });
        }

        return Ok(GameDto.FromGame(game));
    }

    /// <summary>
    /// Joins an existing game session as Player O and returns the joining player's secret token.
    /// </summary>
    /// <param name="joinCode">The 6-character alphanumeric join code.</param>
    /// <param name="dto">The join payload containing opponent player name.</param>
    [HttpPost("{joinCode}/join")]
    public IActionResult JoinGame(string joinCode, [FromBody] JoinGameDto dto)
    {
        var (resultType, game, player, errorMessage) = _gameService.JoinGame(joinCode, dto.PlayerName);
        return resultType switch
        {
            JoinResultType.Success => Ok(new
            {
                Game = GameDto.FromGame(game!),
                Player = PlayerDto.FromPlayer(player!)
            }),
            JoinResultType.GameNotFound => NotFound(new { Message = errorMessage }),
            JoinResultType.GameFullOrInProgress => Conflict(new { Message = errorMessage }),
            _ => BadRequest(new { Message = errorMessage })
        };
    }

    /// <summary>
    /// Submits a move for a game cell index (0..8) authenticated by secret player token.
    /// </summary>
    /// <param name="joinCode">The 6-character alphanumeric join code.</param>
    /// <param name="dto">The move payload containing player token and target cell index.</param>
    [HttpPost("{joinCode}/move")]
    public IActionResult MakeMove(string joinCode, [FromBody] MakeMoveDto dto)
    {
        var (resultType, game, errorMessage) = _gameService.MakeMove(joinCode, dto.PlayerToken, dto.CellIndex);
        return resultType switch
        {
            MoveResultType.Success => Ok(GameDto.FromGame(game!)),
            MoveResultType.GameNotFound => NotFound(new { Message = errorMessage }),
            MoveResultType.InvalidToken => Unauthorized(new { Message = errorMessage }),
            MoveResultType.NotYourTurn => Conflict(new { Message = errorMessage }),
            MoveResultType.CellOccupied => Conflict(new { Message = errorMessage }),
            MoveResultType.GameNotInProgress => Conflict(new { Message = errorMessage }),
            MoveResultType.InvalidCellIndex => BadRequest(new { Message = errorMessage }),
            _ => BadRequest(new { Message = errorMessage })
        };
    }
}
