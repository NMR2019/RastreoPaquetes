using System.Collections.ObjectModel;
using RastreoPaquetes.Application.DTOs;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Infrastructure.Seguimiento.Adapters;

public class FedExSeguimientoAdapter : IProveedorSeguimiento
{
    public string CodigoEmpresa => "FEDEX";
    public  Task<IReadOnlyCollection<TransitoProveedorDto>> ObtenerHistorialAsync(string numeroSeguimiento, CancellationToken cancellationToken = default)
    {
        var historial = new List<TransitoProveedorDto>
        {
            new()
            {
                Estado = TransitoStatus.Registered,
                Ubicacion = "Miami, Estados Unidos",
                Descripcion = "FedEx ha recibido la información del envío",
                FechaEvento = new DateTime(2026, 12, 9, 9, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Estado = TransitoStatus.InTransit,
                Ubicacion = "Centro de distribución de FedEx",
                Descripcion = "El paquete esta siendo transportado",
                FechaEvento = new DateTime(2026, 12, 10, 11, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Estado = TransitoStatus.OutForDelivery,
                Ubicacion = "San Salvador",
                Descripcion = "El paquete salio para entrega",
                FechaEvento = new DateTime(2026, 12, 12, 8, 0, 0, DateTimeKind.Utc)
            }
        };

        return Task.FromResult<IReadOnlyCollection<TransitoProveedorDto>>(historial);
    }
}