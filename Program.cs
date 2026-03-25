using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar el servicio de base de datos en memoria
builder.Services.AddDbContext<TodoContext>(opt =>
    opt.UseInMemoryDatabase("TodoList"));

// 2. Agregar el servicio de Controladores al contenedor de dependencias
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. Mapear las rutas de los controladores
app.MapControllers();

app.Run();
