using RastreoPaquetes.Domain.Entities;

namespace RastreoPaquetes.Application.Interfaces;

public interface IPaqueteRepository
{
    Task<Paquete?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Paquete?> ObtenerPorSeguimientoAsync(string numeroSeguimiento, string codigoEmpresa, CancellationToken cancellationToken = default);
    Task AgregarAsync(Paquete paquete, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Paquete paquete, CancellationToken cancellationToken = default);
}