using System.Threading.Tasks;
using TicTacToe.Models;

namespace TicTacToe.Networking
{
    /// <summary>
    /// Tic Tac Toe specific API wrapper.
    /// </summary>
    public class GameApiService
    {
        public static GameApiService Instance { get; } = new();

        private readonly ApiClient _apiClient = new();

        private GameApiService()
        {
        }

        public Task<CreateGameResponse> CreateGameAsync(string playerName)
        {
            var request = new CreateGameRequest
            {
                PlayerName = playerName
            };

            return _apiClient.PostAsync<CreateGameRequest, CreateGameResponse>(
                ApiRoutes.Games,
                request);
        }

        public Task<JoinGameResponse> JoinGameAsync(
            string joinCode,
            string playerName)
        {
            var request = new JoinGameRequest
            {
                PlayerName = playerName
            };

            return _apiClient.PostAsync<JoinGameRequest, JoinGameResponse>(
                ApiRoutes.JoinGame(joinCode),
                request);
        }

        public Task<GameDto> GetGameAsync(string joinCode)
        {
            return _apiClient.GetAsync<GameDto>(
                ApiRoutes.Game(joinCode));
        }

        public Task<GameDto> MakeMoveAsync(string joinCode, string playerToken, int cellIndex)
        {
            var request = new MakeMoveRequest
            {
                PlayerToken = playerToken,
                CellIndex = cellIndex
            };

            return _apiClient.PostAsync<MakeMoveRequest, GameDto>(
                ApiRoutes.Move(joinCode),
                request);
        }
    }
}
