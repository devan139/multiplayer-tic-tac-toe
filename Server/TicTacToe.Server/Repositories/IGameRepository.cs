using TicTacToe.Server.Domain;

namespace TicTacToe.Server.Repositories;

public interface IGameRepository
{
    Game Create(Game game);
    Game? GetById(Guid id);
    Game? GetByJoinCode(string joinCode);
    void Update(Game game);
}
