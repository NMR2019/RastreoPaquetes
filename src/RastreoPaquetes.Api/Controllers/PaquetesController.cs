using Microsoft.AspNetCore.Mvc;
using RastreoPaquetes.Application.Services;
using RastreoPaquetes.Application.DTOs;
using RastreoPaquetes.Application.Exceptions;
using RastreoPaquetes.Domain.Entities;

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
    [ProducesResponseType(typeof(HistorialSeguimientoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ObtenerPaquete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var historial = await _seguimientoService.ObtenerHistorialPorIdAsync(id, cancellationToken);

        return Ok(historial);

        }
        catch (ArgumentException ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new {mensaje = ex.Message});
        }
        
    }

    [HttpPost]
    [ProducesResponseType(typeof(RegistrarPaqueteRespuestaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegistrarPaquete([FromBody] RegistrarPaqueteDto solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var paquete = await _seguimientoService.RegistrarPaqueteAsync(solicitud.NumeroSeguimiento, solicitud.CodigoEmpresa, cancellationToken);

            return CreatedAtAction(nameof(ObtenerPaquete), new { id = paquete.Id }, paquete);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new {mensaje = ex.Message});
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new {mensaje = ex.Message});
        }
        catch (PaqueteDuplicadoException ex)
        {
            return Conflict(new {mensaje = ex.Message});
        }
    }
}

