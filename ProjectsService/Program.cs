using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.MapGet("/", () => "ProjectsService works");

        var projects = new List<ProjectDto>();
        var nextId = 1;

        app.MapPost("/projects", (string name, string description) =>
        {
            var project = new ProjectDto(nextId++, name, description);
            projects.Add(project);
            return Results.Created($"/projects/{project.Id}", project);
        });

        app.MapGet("/projects/{id:int}", (int id) =>
        {
            var project = projects.FirstOrDefault(p => p.Id == id);
            return project is null ? Results.NotFound() : Results.Ok(project);
        });

        app.Run();
    }
}

record ProjectDto(int Id, string Name, string Description);
