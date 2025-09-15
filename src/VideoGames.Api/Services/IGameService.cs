using VideoGames.Api.DTOs;

public interface IGameService
{
    Task<IEnumerable<GameReadDto>> GetAllAsync();
    Task<GameReadDto?> GetByIdAsync(int id);
    Task<GameReadDto> CreateAsync(GameCreateDto dto);
    Task<bool> UpdateAsync(int id, GameUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
