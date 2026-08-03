namespace TicTacToe.Persistence
{
    /// <summary>
    /// Stores the current player's session information.
    /// </summary>
    public static class PlayerSession
    {
        public static string JoinCode { get; private set; } = string.Empty;

        public static string PlayerToken { get; private set; } = string.Empty;

        public static string PlayerName { get; private set; } = string.Empty;

        public static string PlayerSymbol { get; private set; } = string.Empty;

        public static void SetSession(
            string joinCode,
            string playerToken,
            string playerName,
            string playerSymbol)
        {
            JoinCode = joinCode;
            PlayerToken = playerToken;
            PlayerName = playerName;
            PlayerSymbol = playerSymbol;
        }

        public static void ClearMatchSession()
        {
            JoinCode = string.Empty;
            PlayerToken = string.Empty;
            PlayerSymbol = string.Empty;
            // Keeps PlayerName so user doesn't need to retype it when playing again
        }

        public static void Clear()
        {
            JoinCode = string.Empty;
            PlayerToken = string.Empty;
            PlayerName = string.Empty;
            PlayerSymbol = string.Empty;
        }
    }
}