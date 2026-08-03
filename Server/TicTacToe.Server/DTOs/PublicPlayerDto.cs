using TicTacToe.Server.Domain;

namespace TicTacToe.Server.DTOs;

public class PublicPlayerDto
{
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;

    public static PublicPlayerDto? FromPlayer(Player? player)
    {
        if (player == null) return null;

        return new PublicPlayerDto
        {
            Name = player.Name,
            Symbol = player.Symbol.ToString()
        };
    }
}
