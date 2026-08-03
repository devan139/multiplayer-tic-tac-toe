using Microsoft.AspNetCore.Diagnostics;
using TicTacToe.Server.Repositories;
using TicTacToe.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MVC Controllers and Services
builder.Services.AddControllers();
builder.Services.AddSingleton<IGameRepository, InMemoryGameRepository>();
builder.Services.AddSingleton<GameService>();

var app = builder.Build();

// Global Exception Handler Middleware (Returns 500 JSON payload on unhandled exceptions)
app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var exceptionFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        var exception = exceptionFeature?.Error;

        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(exception, "Unhandled exception occurred while processing request path: {Path}", 
            context.Request.Path);

        await context.Response.WriteAsJsonAsync(new
        {
            message = "An unexpected server error occurred."
        });
    });
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();