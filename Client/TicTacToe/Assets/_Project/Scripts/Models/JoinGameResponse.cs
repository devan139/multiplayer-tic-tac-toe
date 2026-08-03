namespace TicTacToe.Models
{
    public class JoinGameResponse
    {
        public GameDto Game { get; set; } = new();
        public PlayerDto Player { get; set; } = new();
    }
}
