using Microsoft.Extensions.Logging;
using TicTacToe.Server.Domain;
using TicTacToe.Server.Repositories;

namespace TicTacToe.Server.Services;

public enum JoinResultType
{
    Success,
    GameNotFound,
    GameFullOrInProgress
}

public enum MoveResultType
{
    Success,
    GameNotFound,
    InvalidToken,
    NotYourTurn,
    CellOccupied,
    InvalidCellIndex,
    GameNotInProgress
}

public class GameService
{
    private readonly IGameRepository _repository;
    private readonly ILogger<GameService> _logger;

    public GameService(IGameRepository repository, ILogger<GameService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new Tic Tac Toe game instance initialized with Player X.
    /// </summary>
    /// <param name="playerName">The display name of the host player.</param>
    /// <returns>A tuple containing the created Game domain entity and Player X entity with secret token.</returns>
    public (Game Game, Player Player) CreateGame(string playerName)
    {
        var playerX = new Player
        {
            Name = string.IsNullOrWhiteSpace(playerName) ? "Player X" : playerName,
            Symbol = Mark.X
        };

        string joinCode;
        do
        {
            joinCode = JoinCodeGenerator.Generate();
        } while (_repository.GetByJoinCode(joinCode) != null);

        var game = new Game
        {
            JoinCode = joinCode,
            PlayerX = playerX,
            Status = GameStatus.WaitingForPlayers,
            CurrentTurn = Mark.X
        };

        _repository.Create(game);
        _logger.LogInformation("Game created with join code {JoinCode} by host player {PlayerName} ({PlayerId})", 
            joinCode, playerX.Name, playerX.Id);

        return (game, playerX);
    }

    /// <summary>
    /// Joins an existing game as Player O using a 6-character join code.
    /// </summary>
    /// <param name="joinCode">The 6-character alphanumeric join code of the game.</param>
    /// <param name="playerName">The display name of the joining player.</param>
    /// <returns>A tuple containing the JoinResultType status, Game entity, Player O entity, and error message if any.</returns>
    public (JoinResultType ResultType, Game? Game, Player? Player, string? ErrorMessage) JoinGame(string joinCode, string playerName)
    {
        var game = _repository.GetByJoinCode(joinCode);
        if (game == null)
        {
            _logger.LogWarning("Failed to join game: Game with join code {JoinCode} not found", joinCode);
            return (JoinResultType.GameNotFound, null, null, "Game not found with the specified join code.");
        }

        lock (game)
        {
            if (game.IsFull() || game.Status != GameStatus.WaitingForPlayers)
            {
                _logger.LogWarning("Failed to join game {JoinCode}: Game is full or already in progress (Status: {Status})", 
                    joinCode, game.Status);
                return (JoinResultType.GameFullOrInProgress, null, null, "Game is full or already in progress.");
            }

            var playerO = new Player
            {
                Name = string.IsNullOrWhiteSpace(playerName) ? "Player O" : playerName,
                Symbol = Mark.O
            };

            game.PlayerO = playerO;
            game.Status = GameStatus.InProgress;
            game.Version++;
            _repository.Update(game);

            _logger.LogInformation("Player {PlayerName} ({PlayerId}) joined game {JoinCode} as Player O. Game is now InProgress.", 
                playerO.Name, playerO.Id, joinCode);

            return (JoinResultType.Success, game, playerO, null);
        }
    }

    /// <summary>
    /// Retrieves the current game state by join code.
    /// </summary>
    /// <param name="joinCode">The 6-character alphanumeric join code.</param>
    /// <returns>The Game domain entity, or null if not found.</returns>
    public Game? GetGameByJoinCode(string joinCode)
    {
        return _repository.GetByJoinCode(joinCode);
    }

    /// <summary>
    /// Submits a player move to the specified cell index after validating player token and game state.
    /// </summary>
    /// <param name="joinCode">The 6-character alphanumeric join code.</param>
    /// <param name="playerToken">The secret authentication token of the player submitting the move.</param>
    /// <param name="cellIndex">The 0-indexed board cell position (0 to 8).</param>
    /// <returns>A tuple containing the MoveResultType status, updated Game entity, and error message if any.</returns>
    public (MoveResultType ResultType, Game? Game, string? ErrorMessage) MakeMove(string joinCode, string playerToken, int cellIndex)
    {
        var game = _repository.GetByJoinCode(joinCode);
        if (game == null)
        {
            _logger.LogWarning("Move failed: Game with join code {JoinCode} not found", joinCode);
            return (MoveResultType.GameNotFound, null, "Game not found.");
        }

        lock (game)
        {
            if (game.Status != GameStatus.InProgress)
            {
                _logger.LogWarning("Move failed in game {JoinCode}: Game is not in progress (Status: {Status})", 
                    joinCode, game.Status);
                return (MoveResultType.GameNotInProgress, game, "Game is not currently in progress.");
            }

            // 1. Authenticate Player Token
            var player = game.GetPlayerByToken(playerToken);
            if (player == null)
            {
                _logger.LogWarning("Move failed in game {JoinCode}: Invalid or unknown player token", joinCode);
                return (MoveResultType.InvalidToken, game, "Invalid player token.");
            }

            // 2. Validate Turn
            if (!game.IsPlayerTurn(playerToken))
            {
                _logger.LogWarning("Move failed in game {JoinCode}: Player {PlayerName} ({Symbol}) attempted move out of turn", 
                    joinCode, player.Name, player.Symbol);
                return (MoveResultType.NotYourTurn, game, "It is not your turn.");
            }

            // 3. Validate Cell Index bounds using array length
            if (cellIndex < 0 || cellIndex >= game.Board.Length)
            {
                _logger.LogWarning("Move failed in game {JoinCode}: Cell index {CellIndex} out of bounds (0..{MaxIndex})", 
                    joinCode, cellIndex, game.Board.Length - 1);
                return (MoveResultType.InvalidCellIndex, game, $"Invalid cell index. Must be between 0 and {game.Board.Length - 1}.");
            }

            // 4. Validate Cell Occupancy
            if (game.Board[cellIndex] != Mark.Empty)
            {
                _logger.LogWarning("Move failed in game {JoinCode}: Cell {CellIndex} already occupied by {Mark}", 
                    joinCode, cellIndex, game.Board[cellIndex]);
                return (MoveResultType.CellOccupied, game, "Cell is already occupied.");
            }

            // Apply move
            game.Board[cellIndex] = player.Symbol;
            game.Version++;

            _logger.LogInformation("Player {PlayerName} placed {Mark} at cell {CellIndex} in game {JoinCode} (v{Version})", 
                player.Name, player.Symbol, cellIndex, joinCode, game.Version);

            // Evaluate win/draw using Domain behavior
            if (game.CheckWin(player.Symbol))
            {
                game.Status = GameStatus.Finished;
                game.Winner = player.Symbol;
                _logger.LogInformation("Game {JoinCode} finished! Winner: {Winner} (Player {PlayerName})", 
                    joinCode, game.Winner, player.Name);
            }
            else if (game.IsBoardFull())
            {
                game.Status = GameStatus.Finished;
                game.Winner = null; // Draw
                _logger.LogInformation("Game {JoinCode} finished in a Draw!", joinCode);
            }
            else
            {
                game.CurrentTurn = player.Symbol == Mark.X ? Mark.O : Mark.X;
            }

            _repository.Update(game);
            return (MoveResultType.Success, game, null);
        }
    }
}
