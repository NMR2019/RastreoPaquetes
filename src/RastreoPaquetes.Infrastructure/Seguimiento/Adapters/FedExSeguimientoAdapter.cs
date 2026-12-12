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
                FechaEvento = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                Estado = TransitoStatus.InTransit,
                Ubicacion = "Centro de distribución de FedEx",
                Descripcion = "El paquete esta siendo transportado",
                FechaEvento = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Estado = TransitoStatus.OutForDelivery,
                Ubicacion = "San Salvador",
                Descripcion = "El paquete salio para entrega",
                FechaEvento = DateTime.UtcNow.AddHours(-2)
            }
        };

        return Task.FromResult<IReadOnlyCollection<TransitoProveedorDto>>(historial);
    }
}