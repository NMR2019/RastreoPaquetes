using RastreoPaquetes.Application.DTOs;
using RastreoPaquetes.Domain.Entities;

namespace RastreoPaquetes.Application.Interfaces;

public interface IProveedorSeguimiento
{
    string CodigoEmpresa {get;}
    Task<IReadOnlyCollection<TransitoProveedorDto>> ObtenerHistorialAsync(string numeroSeguimiento, CancellationToken cancellationToken = default);
}