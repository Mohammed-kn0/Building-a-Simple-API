using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using System;
using System.Linq;
using System.Text.Json;



var builder = WebApplication.CreateBuilder(args);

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


// 1) Error handling middleware
// Catches unhandled exceptions and returns a simple JSON error.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception)
    {
        if (!context.Response.HasStarted)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var error = new { error = "Internal server error." };
            await context.Response.WriteAsync(JsonSerializer.Serialize(error));
        }
    }
});

// 2) Simple validation middleware
// Blocks unsafe input for API routes.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        var input = context.Request.Query["input"].ToString();

        if (!string.IsNullOrEmpty(input) && !input.All(char.IsLetterOrDigit))
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            var error = new { error = "Invalid input." };
            await context.Response.WriteAsync(JsonSerializer.Serialize(error));
            return;
        }
    }

    await next();
});

// 3) Logging middleware
// Logs request method, path, and final response status.
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});

app.MapGet("/api/test/error", () =>
{
    throw new Exception("Test exception");
});


// Root path
app.MapGet("/", () => "Welcome to Blogs Management API");

app.MapControllers();
app.Run();