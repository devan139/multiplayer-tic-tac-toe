using TicTacToe.Server.Domain;

namespace TicTacToe.Server.DTOs;

public class PlayerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;

    public static PlayerDto FromPlayer(Player player)
    {
        return new PlayerDto
        {
            Id = player.Id,
            Name = player.Name,
            Token = player.Token,
            Symbol = player.Symbol.ToString()
        };
    }
}
