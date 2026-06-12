using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

app.MapGet("/", () =>
{
    return Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
            <title>Hello World - .NET</title>
            <style>
                body { font-family: Arial, sans-serif; display: flex; justify-content: center; align-items: center; height: 100vh; margin: 0; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); }
                .container { text-align: center; color: white; }
                h1 { font-size: 3em; margin: 0; }
                p { font-size: 1.2em; margin-top: 10px; }
            </style>
        </head>
        <body>
            <div class="container">
                <h1>Hello World!</h1>
                <p>Welcome to .NET</p>
            </div>
        </body>
        </html>
        """, "text/html");
});

app.Run("http://localhost:5000");
