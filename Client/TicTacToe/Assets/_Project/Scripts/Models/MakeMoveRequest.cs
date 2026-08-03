namespace TicTacToe.Models
{
    public class MakeMoveRequest
    {
        public string PlayerToken { get; set; } = string.Empty;
        public int CellIndex { get; set; }
    }
}
