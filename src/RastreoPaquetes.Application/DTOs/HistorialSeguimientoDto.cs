using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Application.DTOs;

public class HistorialSeguimientoDto
{
    public string NumeroSeguimiento {get; set;} = string.Empty;
    public string EmpresaEnvio {get; set;} = string.Empty;
    public TransitoStatus EstadoActual {get; set;}
    public DateTime FechaCreacion {get; set;}
    public IReadOnlyCollection<TransitoProveedorDto> Movimientos {get; set;} = new List<TransitoProveedorDto>();
}