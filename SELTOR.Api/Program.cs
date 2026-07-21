using Microsoft.EntityFrameworkCore;
using SELTOR.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        application = "SELTOR API",
        status = "Running",
        environment = app.Environment.EnvironmentName,
        timestampUtc = DateTime.UtcNow
    });
})
.WithName("GetApiStatus");

app.Run();