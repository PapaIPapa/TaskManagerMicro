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

        app.MapGet("/", () => "UsersService works");

        var users = new List<UserDto>();
        var nextId = 1;

        app.MapPost("/users", (string userName, string email) =>
        {
            var user = new UserDto(nextId++, userName, email);
            users.Add(user);
            return Results.Created($"/users/{user.Id}", user);
        });

        app.MapGet("/users/{id:int}", (int id) =>
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        app.Run();
    }
}

record UserDto(int Id, string UserName, string Email);
