using Microsoft.EntityFrameworkCore;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Domain.Entities;

namespace RastreoPaquetes.Infrastructure.Persistence.Repositories;

public class PaqueteRepository : IPaqueteRepository
{
    private readonly AppDbContext _context;
    public PaqueteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Paquete?> ObtenerPorSeguimientoAsync(string numeroSeguimiento, string codigoEmpresa, CancellationToken cancellationToken = default)
    {
        return await _context.Paquetes.Include(p => p.EmpresaEnvio).Include(p => p.HistorialTransitos).FirstOrDefaultAsync(p => p.NumeroSeguimiento == numeroSeguimiento && p.EmpresaEnvio.Codigo == codigoEmpresa, cancellationToken);
    }

    public async Task AgregarAsync(Paquete paquete, CancellationToken cancellationToken = default)
    {
        await _context.Paquetes.AddAsync(paquete, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarAsync(Paquete paquete, CancellationToken cancellationToken = default)
    {
        _context.Paquetes.Update(paquete);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Paquete?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Paquetes.Include(p => p.EmpresaEnvio).Include(p => p.HistorialTransitos).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}