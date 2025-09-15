using Microsoft.AspNetCore.Mvc;
using VideoGames.Api.DTOs;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGameService _service;
    public GamesController(IGameService service) { _service = service; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameReadDto>>> Get() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<GameReadDto>> Get(int id)
    {
        var g = await _service.GetByIdAsync(id);
        return g == null ? NotFound() : Ok(g);
    }

    [HttpPost]
    public async Task<IActionResult> Create(GameCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, GameUpdateDto dto)
    {
        var ok = await _service.UpdateAsync(id, dto);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
