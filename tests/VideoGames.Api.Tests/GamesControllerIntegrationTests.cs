using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using VideoGames.Api.Data;
using VideoGames.Api.DTOs;
using VideoGames.Api.Models;
using Xunit;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

    public class GamesControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public GamesControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace DbContext with InMemory for isolation
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (descriptor != null) services.Remove(descriptor);

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("IntegrationControllerTestsDb");
                    });

                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();

                    // seed one known entity
                    db.Games.Add(new Game { Title = "Seed Game", Genre = "Test", Rating = 42, Platform = "PC" });
                    db.SaveChanges();
                });
            });
        }

        [Fact]
        public async Task GetById_ReturnsOk_WithGame()
        {
            var client = _factory.CreateClient();
            // First get list to find id
            var listResp = await client.GetAsync("/api/games");
            listResp.EnsureSuccessStatusCode();
            var list = await listResp.Content.ReadFromJsonAsync<IEnumerable<GameReadDto>>();
            Assert.NotNull(list);
            var id = list!.First().Id;

            var resp = await client.GetAsync($"/api/games/{id}");
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            var game = await resp.Content.ReadFromJsonAsync<GameReadDto>();
            Assert.NotNull(game);
            Assert.Equal(id, game!.Id);
        }

        [Fact]
        public async Task Create_Update_Delete_Workflow()
        {
            var client = _factory.CreateClient();

            // Create
            var createDto = new GameCreateDto { Title = "NewGame", Genre = "Action", Rating = 75, Platform = "PC" };
            var createResp = await client.PostAsJsonAsync("/api/games", createDto);
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
            var created = await createResp.Content.ReadFromJsonAsync<GameReadDto>();
            Assert.NotNull(created);
            Assert.Equal("NewGame", created!.Title);

            // Update
            var updateDto = new GameUpdateDto { Title = "NewGame Updated", Genre = "Action", Rating = 80, Platform = "PC" };
            var putResp = await client.PutAsJsonAsync($"/api/games/{created.Id}", updateDto);
            Assert.Equal(HttpStatusCode.NoContent, putResp.StatusCode);

            // Get & verify update
            var getResp = await client.GetAsync($"/api/games/{created.Id}");
            getResp.EnsureSuccessStatusCode();
            var fetched = await getResp.Content.ReadFromJsonAsync<GameReadDto>();
            Assert.NotNull(fetched);
            Assert.Equal("NewGame Updated", fetched!.Title);

            // Delete
            var delResp = await client.DeleteAsync($"/api/games/{created.Id}");
            Assert.Equal(HttpStatusCode.NoContent, delResp.StatusCode);

            // Verify deleted
            var notFoundResp = await client.GetAsync($"/api/games/{created.Id}");
            Assert.Equal(HttpStatusCode.NotFound, notFoundResp.StatusCode);
        }
    }