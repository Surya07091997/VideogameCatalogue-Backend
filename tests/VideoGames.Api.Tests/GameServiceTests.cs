using Xunit;
using Microsoft.EntityFrameworkCore;
using VideoGames.Api.Data;
using VideoGames.Api.Models;
using AutoMapper;
using VideoGames.Api.DTOs;
using System.Threading.Tasks;
using System;

public class GameServiceTests
{
    private IMapper CreateMapper()
    {
        var config = new MapperConfiguration(static cfg => cfg.AddProfile<MappingProfile>());
        return config.CreateMapper();
    }

    [Fact]
    public async Task CreateAndGetGame_Works()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);
        var repo = new GameRepository(context);
        var mapper = CreateMapper();
        var service = new GameService(repo, mapper);

        var dto = new GameCreateDto { Title = "UnitTest Game", Genre = "Indie", Rating = 80, Platform = "PC" };
        var created = await service.CreateAsync(dto);
        var fetched = await service.GetByIdAsync(created.Id);

        Assert.NotNull(fetched);
        Assert.Equal("UnitTest Game", fetched!.Title);
    }
}
