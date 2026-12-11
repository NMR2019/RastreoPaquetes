using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Domain.Entities;

public class TransitoPaquete
{

    public TransitoPaquete(int paqueteId, TransitoStatus estado, string? ubicacion, string? descripcion, DateTime fechaEvento)
    {
        if (paqueteId <= 0)
            throw new ArgumentException("El identificador del paquete debe ser valido", nameof(paqueteId));

        if (!Enum.IsDefined(estado))
            throw new ArgumentException("El estado del transito no es valido", nameof(estado));

        if (fechaEvento == default)
            throw new ArgumentException("La fecha del evento es obligatoria", nameof(fechaEvento));

        PaqueteId = paqueteId;
        Estado = estado;
        Ubicacion = ubicacion?.Trim() ?? string.Empty;
        Descripcion = descripcion?.Trim() ?? string.Empty;
        FechaEvento = fechaEvento;
    }

    public int Id { get; private set; }
    public int PaqueteId { get; private set; }
    public TransitoStatus Estado { get; private set; }
    public string Ubicacion { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public DateTime FechaEvento { get; private set; }

    public Paquete Paquete {get; private set;} = null!;

}