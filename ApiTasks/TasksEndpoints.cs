

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiTasks
{
    public static class TasksEndpoints
    {
        public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app) 
        {
            app.MapGet("/tasks", async ([FromServices] AppDbContext db) =>
            await db.Tasks.ToListAsync()); // Endpoint para obter todas as tarefas

            app.MapGet("/tasks/{id}", async ([FromServices] AppDbContext db, [FromRoute] int id) =>
            {
                var task = await db.Tasks.FindAsync(id);
                return task is not null ? Results.Ok(task) : Results.NotFound();
            });

            app.MapPost("/tasks", async ([FromServices] AppDbContext db, [FromBody] TaskItem task) =>
            {
                db.Tasks.Add(task); // Adiciona a nova tarefa ao DbSet Tasks do contexto do banco de dados
                await db.SaveChangesAsync();
                return Results.Created($"/tasks/{task.Id}", task); // Retorna uma resposta HTTP 201 Created com a localização da nova tarefa criada
            });

            app.MapPut("/tasks/{id}", async ([FromServices] AppDbContext db, [FromBody] TaskItemDTO taskItemDTO, [FromRoute] int id, [FromServices] IMapper mapper) =>
            {
                var task = await db.Tasks.FindAsync(id);
                if (task is null) return Results.NotFound();

                mapper.Map(taskItemDTO, task); // Mapeia os dados atualizados para a tarefa existente

                //task.Title = updatedTask.Title; // Atualiza o título da tarefa
                //task.IsCompleted = updatedTask.IsCompleted; // Atualiza o status de conclusão da tarefa
                await db.SaveChangesAsync();
                return Results.NoContent(); // Retorna 204 No Content para indicar que a atualização foi bem-sucedida
            });

            app.MapDelete("/tasks/{id}", async ([FromServices] AppDbContext db, [FromRoute] int id) =>
            {
                var task = await db.Tasks.FindAsync(id);
                if (task is null) return Results.NotFound();

                db.Tasks.Remove(task); // Remove a tarefa do DbSet Tasks do contexto do banco de dados
                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            return app;
        }
    }
}
