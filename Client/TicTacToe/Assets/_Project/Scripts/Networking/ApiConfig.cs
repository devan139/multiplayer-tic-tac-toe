namespace TicTacToe.Networking
{
    /// <summary>
    /// Stores backend configuration.
    /// Change BaseUrl when testing on another device.
    /// </summary>
    public static class ApiConfig
    {
        // Local backend running on your PC.
        public const string BaseUrl = "http://localhost:5000";
        public const int TimeoutSeconds = 30;
    }
}
