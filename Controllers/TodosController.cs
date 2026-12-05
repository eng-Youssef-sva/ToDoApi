using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.DataAccass;
using ToDoApi.Models;

namespace ToDoApi.Controllers;

public class TodosController(ApplicationDbContext dbContext) : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await dbContext.ToDoItems
            .AsNoTracking()
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(cancellationToken);

        return View(items);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return item is null ? NotFound() : View(item);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateToDoItemRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateToDoItemRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Enter a task title.");
            return View(request);
        }

        var item = new ToDoItem
        {
            Title = request.Title.Trim(),
            Notes = request.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.ToDoItems.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return View(new UpdateToDoItemRequest
        {
            Title = item.Title,
            Notes = item.Notes,
            IsCompleted = item.IsCompleted
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateToDoItemRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Enter a task title.");
            return View(request);
        }

        var item = await dbContext.ToDoItems.FindAsync([id], cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        item.Title = request.Title.Trim();
        item.Notes = request.Notes?.Trim();
        item.IsCompleted = request.IsCompleted;
        await dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var item = await dbContext.ToDoItems.FindAsync([id], cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        dbContext.ToDoItems.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}

