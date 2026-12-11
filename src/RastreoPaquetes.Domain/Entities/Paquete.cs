using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Domain.Entities;

public class Paquete
{

    public Paquete(string numeroSeguimiento, int empresaEnvioId)
    {
        if (string.IsNullOrWhiteSpace(numeroSeguimiento))
            throw new ArgumentException("El número de seguimiento es obligatorio", nameof(numeroSeguimiento));

        if(empresaEnvioId <= 0)
            throw new ArgumentException("La empresa de envio debe ser valida", nameof(empresaEnvioId));

        NumeroSeguimiento = numeroSeguimiento.Trim();
        EmpresaEnvioId = empresaEnvioId;
        EstadoActual = TransitoStatus.Registered;
        FechaCreacion = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string NumeroSeguimiento { get; private set; } = string.Empty;
    public int EmpresaEnvioId { get; private set; }
    public TransitoStatus EstadoActual { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    public EmpresaEnvio EmpresaEnvio {get; private set;} = null!;

    public ICollection<TransitoPaquete> HistorialTransitos {get; private set;} = new List<TransitoPaquete>();
}