namespace TodoListApi.Models;

// DTO para crear una tarea (POST) - sin ID ni fechas
public class CreateTodoItemDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
}

// DTO para actualización parcial (PATCH) - solo campos editables
public class PatchTodoItemDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? IsCompleted { get; set; }
}

// DTO para actualización completa (PUT) - sin ID ni fechas
public class UpdateTodoItemDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
}
