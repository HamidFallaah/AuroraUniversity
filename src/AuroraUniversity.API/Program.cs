using AuroraUniversity.Application.Mapping;
using AuroraUniversity.Application.Parsing;
using AuroraUniversity.Application.Progression;
using AuroraUniversity.Application.Scheduling;
using AuroraUniversity.Domain.Entities;
using AuroraUniversity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQL Server
var conn = builder.Configuration.GetConnectionString("Default")!;
builder.Services.AddDbContext<AuroraDbContext>(opt =>
    opt.UseSqlServer(conn));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// App services
builder.Services.AddSingleton<UniversityCodeParser>();
builder.Services.AddSingleton<SeminarAllocator>();
builder.Services.AddSingleton<ProgressionService>();

var app = builder.Build();

// Seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuroraDbContext>();
    await DbInitializer.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Minimal API Endpoints
app.MapGet("/", () => Results.Redirect("/swagger"));

// Simple endpoints for demo
app.MapGet("/students", async (AuroraDbContext db) =>
{
    var list = await db.Students.AsNoTracking().ToListAsync();
    return Results.Ok(list.Select(s => s.ToDto()));
});

app.MapGet("/modules", async (AuroraDbContext db) =>
{
    var list = await db.Modules.Include(m => m.SeminarGroups).AsNoTracking().ToListAsync();
    return Results.Ok(list.Select(m => m.ToDto()));
});

app.MapPost("/parse-id", (UniversityCodeParser parser, string id) =>
{
    try
    {
        var parsed = parser.Parse(id);
        return Results.Ok(parsed);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

// HamidFallah: This API is intentionally minimal. Focus is on clean domain + app services and solid tests.
