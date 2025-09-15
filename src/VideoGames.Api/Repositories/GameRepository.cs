using Microsoft.EntityFrameworkCore;
using VideoGames.Api.Data;
using VideoGames.Api.Models;

public class GameRepository : Repository<Game>, IGameRepository
{
    public GameRepository(ApplicationDbContext db) : base(db) { }
    public async Task<IEnumerable<Game>> GetByGenreAsync(string genre)
    {
        return await _set.Where(g => g.Genre == genre).ToListAsync();
    }
}
