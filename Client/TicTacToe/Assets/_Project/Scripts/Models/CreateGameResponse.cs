namespace TicTacToe.Models
{
    public class CreateGameResponse
    {
        public GameDto Game { get; set; } = new();
        public PlayerDto Player { get; set; } = new();
    }
}
