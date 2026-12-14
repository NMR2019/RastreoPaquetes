using Microsoft.AspNetCore.Mvc;
using RastreoPaquetes.Application.Services;
using RastreoPaquetes.Application.DTOs;

namespace RastreoPaquetes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaquetesController : ControllerBase
{
    private readonly SeguimientoService _seguimientoService;

    public PaquetesController(SeguimientoService seguimientoService)
    {
        _seguimientoService = seguimientoService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPaquete(int id, CancellationToken cancellationToken)
    {
        var historial = await _seguimientoService.ObtenerHistorialPorIdAsync(id, cancellationToken);

        return Ok(historial);
    }

    [HttpPost]
    public async Task<IActionResult> RegistrarPaquete([FromBody] RegistrarPaqueteDto solicitud, CancellationToken cancellationToken)
    {
        var paquete = await _seguimientoService.RegistrarPaqueteAsync(solicitud.NumeroSeguimiento, solicitud.CodigoEmpresa, cancellationToken);

        return CreatedAtAction(nameof(ObtenerPaquete), new { id = paquete.Id }, paquete);
    }
}

