using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddHttpClient("UsersService", client =>
        {
            client.BaseAddress = new Uri("http://localhost:5001");
        });

        builder.Services.AddHttpClient("ProjectsService", client =>
        {
            client.BaseAddress = new Uri("http://localhost:5002");
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.MapGet("/", () => "TasksService works");

        var tasks = new List<TaskDto>();
        var nextId = 1;

        app.MapPost("/tasks", async (int projectId, int assigneeUserId, string title, string description, IHttpClientFactory httpClientFactory) =>
        {
            var projectsClient = httpClientFactory.CreateClient("ProjectsService");
            var projectResponse = await projectsClient.GetAsync($"/projects/{projectId}");
            if (!projectResponse.IsSuccessStatusCode)
            {
                return Results.BadRequest($"Project {projectId} not found");
            }

            var usersClient = httpClientFactory.CreateClient("UsersService");
            var userResponse = await usersClient.GetAsync($"/users/{assigneeUserId}");
            if (!userResponse.IsSuccessStatusCode)
            {
                return Results.BadRequest($"User {assigneeUserId} not found");
            }

            var task = new TaskDto(
                nextId++,
                projectId,
                assigneeUserId,
                title,
                description,
                Status: "New"
            );

            tasks.Add(task);

            return Results.Created($"/tasks/{task.Id}", task);
        });

        app.MapGet("/tasks/{id:int}", (int id) =>
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });

        app.MapGet("/tasks", () => tasks);

        app.Run();
    }
}

record TaskDto(
    int Id,
    int ProjectId,
    int AssigneeUserId,
    string Title,
    string Description,
    string Status
);
