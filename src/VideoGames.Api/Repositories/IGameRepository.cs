using VideoGames.Api.Models;

public interface IGameRepository : IRepository<Game>
{
    Task<IEnumerable<Game>> GetByGenreAsync(string genre);
}
