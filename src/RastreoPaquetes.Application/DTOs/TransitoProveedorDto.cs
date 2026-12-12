using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Application.DTOs;

public class TransitoProveedorDto
{
    public TransitoStatus Estado {get; set;}
    public string? Ubicacion {get; set;}
    public string? Descripcion {get; set;}
    public DateTime FechaEvento {get; set;}

}