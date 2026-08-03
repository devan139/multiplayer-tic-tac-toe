namespace TicTacToe.Server.DTOs;

public class MakeMoveDto
{
    public string PlayerToken { get; set; } = string.Empty;
    public int CellIndex { get; set; }
}
