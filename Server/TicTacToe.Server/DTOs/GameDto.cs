using TicTacToe.Server.Domain;

namespace TicTacToe.Server.DTOs;

public class GameDto
{
    public string JoinCode { get; set; } = string.Empty;
    public PublicPlayerDto? PlayerX { get; set; }
    public PublicPlayerDto? PlayerO { get; set; }
    public string[] Board { get; set; } = new string[9];
    public string Status { get; set; } = string.Empty;
    public string CurrentTurn { get; set; } = string.Empty;
    public string? Winner { get; set; }
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }

    public static GameDto FromGame(Game game)
    {
        return new GameDto
        {
            JoinCode = game.JoinCode,
            PlayerX = PublicPlayerDto.FromPlayer(game.PlayerX),
            PlayerO = PublicPlayerDto.FromPlayer(game.PlayerO),
            Board = game.Board.Select(m => m.ToString()).ToArray(),
            Status = game.Status.ToString(),
            CurrentTurn = game.CurrentTurn.ToString(),
            Winner = game.Winner?.ToString(),
            Version = game.Version,
            CreatedAt = game.CreatedAt
        };
    }
}
