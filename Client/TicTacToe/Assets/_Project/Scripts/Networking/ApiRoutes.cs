namespace TicTacToe.Networking
{
    /// <summary>
    /// Centralized API endpoints.
    /// </summary>
    public static class ApiRoutes
    {
        public const string Games = "/api/games";

        public static string Game(string joinCode) => $"{Games}/{joinCode}";
        public static string JoinGame(string joinCode) => $"{Games}/{joinCode}/join";
        public static string Move(string joinCode) => $"{Games}/{joinCode}/move";
    }
}