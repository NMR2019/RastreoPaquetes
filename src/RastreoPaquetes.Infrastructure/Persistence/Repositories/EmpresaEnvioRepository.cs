using Microsoft.EntityFrameworkCore;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Domain.Entities;

namespace RastreoPaquetes.Infrastructure.Persistence.Repositories;
public class EmpresaEnvioRepository : IEmpresaEnvioRepository
{
    private readonly AppDbContext _context;
    public EmpresaEnvioRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<EmpresaEnvio?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        return await _context.EmpresasEnvio.FirstOrDefaultAsync(e => e.Codigo == codigo, cancellationToken);
    }
    public async Task<IReadOnlyCollection<EmpresaEnvio>> ObtenerTodasAsync(CancellationToken cancellationToken = default)
    {
        return await _context.EmpresasEnvio.AsNoTracking().ToListAsync(cancellationToken);
    }
}