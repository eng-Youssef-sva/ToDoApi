using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.DataAccass;
using ToDoApi.Models;

namespace ToDoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ToDoItem>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await dbContext.ToDoItems
            .AsNoTracking()
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ToDoItem>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ToDoItem>> Create(
        CreateToDoItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = new ToDoItem
        {
            Title = request.Title.Trim(),
            Notes = request.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.ToDoItems.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateToDoItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems.FindAsync([id], cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        item.Title = request.Title.Trim();
        item.Notes = request.Notes?.Trim();
        item.IsCompleted = request.IsCompleted;

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems.FindAsync([id], cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        dbContext.ToDoItems.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
