using AutoMapper;
using VideoGames.Api.DTOs;
using VideoGames.Api.Models;

public class GameService : IGameService
{
    private readonly IGameRepository _repo;
    private readonly IMapper _mapper;
    public GameService(IGameRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    public async Task<IEnumerable<GameReadDto>> GetAllAsync()
    {
        var entities = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<GameReadDto>>(entities);
    }

    public async Task<GameReadDto?> GetByIdAsync(int id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e is null ? null : _mapper.Map<GameReadDto>(e);
    }

    public async Task<GameReadDto> CreateAsync(GameCreateDto dto)
    {
        var entity = _mapper.Map<Game>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<GameReadDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, GameUpdateDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return false;
        _mapper.Map(dto, existing);
        _repo.Update(existing);
        await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return false;
        _repo.Delete(existing);
        await _repo.SaveChangesAsync();
        return true;
    }
}
