using Inventario.BL;
using Inventario.DA;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Configure CORS so the frontend can call the API
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(corsPolicyBuilder =>
    {
        corsPolicyBuilder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext
    <AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
  .AddScoped
  <GestorInventario>();

// Force the app to listen on the same URLs used by launchSettings so the Vite proxy can connect
builder.WebHost.UseUrls("http://localhost:5211", "https://localhost:7243");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Apply CORS (default policy)
app.UseCors(
    builder=> builder
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod());

app.UseAuthorization();

app.MapControllers();

// Lightweight health endpoint so the frontend proxy can verify backend availability quickly
app.MapGet("/api/health", () => Results.Json(new { status = "ok" }));
 


app.Run();
