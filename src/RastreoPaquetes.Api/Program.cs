using Microsoft.EntityFrameworkCore;
using RastreoPaquetes.Infrastructure.Persistence;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Application.Services;
using RastreoPaquetes.Infrastructure.Seguimiento.Adapters;
using RastreoPaquetes.Infrastructure.Persistence.Repositories;
using RastreoPaquetes.Domain.Entities;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers().AddJsonOptions(options => {options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());});
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProveedorSeguimiento, DhlSeguimientoAdapter>();
builder.Services.AddScoped<IProveedorSeguimiento, FedExSeguimientoAdapter>();
builder.Services.AddScoped<SeguimientoService>();
builder.Services.AddScoped<IPaqueteRepository, PaqueteRepository>();
builder.Services.AddScoped<IEmpresaEnvioRepository, EmpresaEnvioRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();

    if (!await dbContext.EmpresasEnvio.AnyAsync(e => e.Codigo == "DHL"))
    {
        dbContext.EmpresasEnvio.Add(new EmpresaEnvio("DHL", "DHL"));
    }

    if (!await dbContext.EmpresasEnvio.AnyAsync(e => e.Codigo == "FEDEX"))
    {
        dbContext.EmpresasEnvio.Add(new EmpresaEnvio("FedEx", "FEDEX"));
    }

    await dbContext.SaveChangesAsync();

}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
