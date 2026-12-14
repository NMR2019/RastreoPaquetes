using RastreoPaquetes.Domain.Entities;

namespace RastreoPaquetes.Application.Interfaces;

public interface IEmpresaEnvioRepository
{
    Task<EmpresaEnvio?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<EmpresaEnvio>> ObtenerTodasAsync(CancellationToken cancellationToken = default);
}