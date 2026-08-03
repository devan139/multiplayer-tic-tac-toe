namespace TicTacToe.Server.Domain;

public class Game
{
    public Guid GameId { get; set; } = Guid.NewGuid();
    public string JoinCode { get; set; } = string.Empty;
    public Player? PlayerX { get; set; }
    public Player? PlayerO { get; set; }
    public Mark[] Board { get; set; } = new Mark[9];
    public GameStatus Status { get; set; } = GameStatus.WaitingForPlayers;
    public Mark CurrentTurn { get; set; } = Mark.X;
    public Mark? Winner { get; set; }
    public int Version { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsFull() => PlayerX != null && PlayerO != null;

    public bool IsBoardFull() => Board.All(cell => cell != Mark.Empty);

    public Player? GetPlayerByToken(string token)
    {
        if (PlayerX != null && PlayerX.Token.Equals(token, StringComparison.OrdinalIgnoreCase))
            return PlayerX;
        if (PlayerO != null && PlayerO.Token.Equals(token, StringComparison.OrdinalIgnoreCase))
            return PlayerO;
        return null;
    }

    public bool IsPlayerTurn(string token)
    {
        var player = GetPlayerByToken(token);
        return player != null && player.Symbol == CurrentTurn;
    }

    public bool CheckWin(Mark mark)
    {
        int[][] winPatterns =
        [
            [0, 1, 2], [3, 4, 5], [6, 7, 8], // Rows
            [0, 3, 6], [1, 4, 7], [2, 5, 8], // Columns
            [0, 4, 8], [2, 4, 6]             // Diagonals
        ];

        return winPatterns.Any(p => Board[p[0]] == mark && Board[p[1]] == mark && Board[p[2]] == mark);
    }
}
