using Microsoft.EntityFrameworkCore;
using RastreoPaquetes.Infrastructure.Persistence;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Application.Services;
using RastreoPaquetes.Infrastructure.Seguimiento.Adapters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProveedorSeguimiento, DhlSeguimientoAdapter>();
builder.Services.AddScoped<IProveedorSeguimiento, FedExSeguimientoAdapter>();

builder.Services.AddScoped<SeguimientoService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
