using System.Collections.Concurrent;
using TicTacToe.Server.Domain;

namespace TicTacToe.Server.Repositories;

public class InMemoryGameRepository : IGameRepository
{
    private readonly ConcurrentDictionary<Guid, Game> _gamesById = new();
    private readonly ConcurrentDictionary<string, Guid> _joinCodeToId = new(StringComparer.OrdinalIgnoreCase);

    public Game Create(Game game)
    {
        _gamesById[game.GameId] = game;
        _joinCodeToId[game.JoinCode] = game.GameId;
        return game;
    }

    public Game? GetById(Guid id)
    {
        _gamesById.TryGetValue(id, out var game);
        return game;
    }

    public Game? GetByJoinCode(string joinCode)
    {
        if (_joinCodeToId.TryGetValue(joinCode, out var id))
        {
            return GetById(id);
        }
        return null;
    }

    public void Update(Game game)
    {
        _gamesById[game.GameId] = game;
    }
}
