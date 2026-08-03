using System;

namespace TicTacToe.Models
{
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
    }
}
