using AutoMapper;
using VideoGames.Api.DTOs;
using VideoGames.Api.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Game, GameReadDto>();
        CreateMap<GameCreateDto, Game>();
        CreateMap<GameUpdateDto, Game>();
    }
}
