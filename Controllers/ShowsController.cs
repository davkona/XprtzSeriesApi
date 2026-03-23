using Microsoft.AspNetCore.Mvc;
using XprtzSeriesApi.Models;
using XprtzSeriesApi.Services;

namespace XprtzSeriesApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShowsController : ControllerBase
{
    private readonly IShowService _service;

    public ShowsController(IShowService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int page, DateOnly premiered)
    {
        var response = await _service.GetAllAsync(page, premiered);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var show = await _service.GetAsync(id);
        if (show == null) 
        {
            return NotFound();
        }

        return Ok(show);
    }

    [HttpGet("search/{name}")]
    public async Task<IActionResult> GetByName(string name)
    {
        var shows = await _service.GetByNameAsync(name);
        if (shows.Count == 0) 
        {
            return NotFound();
        }

        return Ok(shows);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ShowDTO show, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(show, cancellationToken);
        return Ok(created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Show show)
    {
        var updated = await _service.UpdateAsync(id, show);
        if (!updated) 
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        
        if (!deleted) 
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpGet("genres")]
    public async Task<IActionResult> GetGenres()
    {
        var response = await _service.GetGenresAsync();
        return Ok(response);
    }
}
