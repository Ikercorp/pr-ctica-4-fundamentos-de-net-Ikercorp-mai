using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;

namespace TodoListApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoController(TodoContext context) : ControllerBase
{
    // GET: api/Todo
    // Filtros opcionales: ?isCompleted=true  &title=tarea  &createdAt=2026-03-24
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems(
        [FromQuery] bool? isCompleted,
        [FromQuery] string? title,
        [FromQuery] DateTime? createdAt)
    {
        // Se construye la query de forma dinámica según los filtros enviados
        var query = context.TodoItems.AsQueryable();

        if (isCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == isCompleted.Value);

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(t => t.Title.Contains(title));

        if (createdAt.HasValue)
        {
            var date = createdAt.Value.Date;
            query = query.Where(t => t.CreatedAt.Date == date);
        }

        return await query.ToListAsync();
    }

    // GET: api/Todo/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(Guid id)
    {
        var todoItem = await context.TodoItems.FindAsync(id);

        if (todoItem == null)
            return NotFound();

        return todoItem;
    }

    // POST: api/Todo  — solo recibe título, descripción y estatus
    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(CreateTodoItemDto dto)
    {
        var todoItem = new TodoItem
        {
            Id          = Guid.NewGuid(),
            Title       = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow
        };

        context.TodoItems.Add(todoItem);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItem);
    }

    // PUT: api/Todo/5  — solo recibe título, descripción y estatus (sin ID ni fechas)
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(Guid id, UpdateTodoItemDto dto)
    {
        var todoItem = await context.TodoItems.FindAsync(id);

        if (todoItem == null)
            return NotFound();

        todoItem.Title       = dto.Title;
        todoItem.Description = dto.Description;
        todoItem.IsCompleted = dto.IsCompleted;
        todoItem.UpdatedAt   = DateTime.UtcNow;

        context.Entry(todoItem).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TodoItemExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // PATCH: api/Todo/5  — modifica solo los campos enviados
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchTodoItem(Guid id, PatchTodoItemDto dto)
    {
        var todoItem = await context.TodoItems.FindAsync(id);

        if (todoItem == null)
            return NotFound();

        if (dto.Title is not null)
            todoItem.Title = dto.Title;

        if (dto.Description is not null)
            todoItem.Description = dto.Description;

        if (dto.IsCompleted.HasValue)
            todoItem.IsCompleted = dto.IsCompleted.Value;

        todoItem.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Todo/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(Guid id)
    {
        var todoItem = await context.TodoItems.FindAsync(id);

        if (todoItem == null)
            return NotFound();

        context.TodoItems.Remove(todoItem);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private bool TodoItemExists(Guid id)
    {
        return context.TodoItems.Any(e => e.Id == id);
    }
}
