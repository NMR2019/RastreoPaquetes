using RastreoPaquetes.Application.DTOs;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Infrastructure.Seguimiento.Adapters;

public class DhlSeguimientoAdapter : IProveedorSeguimiento
{
    public string CodigoEmpresa => "DHL";
    public Task<IReadOnlyCollection<TransitoProveedorDto>> ObtenerHistorialAsync(string numeroSeguimiento, CancellationToken cancellationToken = default)
    {
        var historial = new List<TransitoProveedorDto>
        {
            new()
            {
                Estado = TransitoStatus.Registered,
                Ubicacion = "San Salvador",
                Descripcion = "DHL ha registrado el envio.",
                FechaEvento = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Estado = TransitoStatus.InTransit,
                Ubicacion = "Centro de Distribucion DHL",
                Descripcion = "El paquete se encuentra en tránsito.",
                FechaEvento = DateTime.UtcNow.AddDays(-1)
            }
        };

        return Task.FromResult<IReadOnlyCollection<TransitoProveedorDto>>(historial);
    }
}