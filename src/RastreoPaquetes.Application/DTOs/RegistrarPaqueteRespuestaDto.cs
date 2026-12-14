namespace RastreoPaquetes.Application.DTOs;

public class RegistrarPaqueteRespuestaDto
{
    public int Id {get; set;}
    public string NumeroSeguimiento {get; set;} = string.Empty;
    public string EmpresaEnvio {get; set;} = string.Empty;
    public string EstadoActual {get; set;} = string.Empty;
    public DateTime FechaCreacion {get; set;}
}