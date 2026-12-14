using RastreoPaquetes.Application.DTOs;
using RastreoPaquetes.Application.Interfaces;
using RastreoPaquetes.Domain.Entities;
using RastreoPaquetes.Domain.Enums;
using RastreoPaquetes.Application.Exceptions;

namespace RastreoPaquetes.Application.Services;
public class SeguimientoService
{
    private readonly IEnumerable<IProveedorSeguimiento> _proveedores;
    private readonly IPaqueteRepository _paqueteRepository;
    private readonly IEmpresaEnvioRepository _empresaRepository;
    public SeguimientoService(IEnumerable<IProveedorSeguimiento> proveedores, IPaqueteRepository paqueteRepository, IEmpresaEnvioRepository empresaRepository)
    {
        _proveedores = proveedores;
        _paqueteRepository = paqueteRepository;
        _empresaRepository = empresaRepository;
    }

    public async Task<HistorialSeguimientoDto> ObtenerHistorialAsync(string codigoEmpresa, string numeroSeguimiento, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigoEmpresa))
            throw new ArgumentException("El codigo de la empresa es obligatorio", nameof(codigoEmpresa));

        if (string.IsNullOrWhiteSpace(numeroSeguimiento))
            throw new ArgumentException("El numero de seguimiento es obligatorio", nameof(numeroSeguimiento));

        var empresa = await _empresaRepository.ObtenerPorCodigoAsync(codigoEmpresa.Trim(), cancellationToken);

        if (empresa is null || !empresa.Activa)
        {
            throw new InvalidOperationException("La empresa de envio no existe o se encuentra inactiva");
        }

        var proveedor = _proveedores.FirstOrDefault(p => p.CodigoEmpresa.Equals(empresa.Codigo, StringComparison.OrdinalIgnoreCase));

        if (proveedor is null)
            throw new InvalidOperationException($"No existe un proveedor de seguimiento registrado para '{empresa.Codigo}'.");

        var paquete = await _paqueteRepository.ObtenerPorSeguimientoAsync(numeroSeguimiento.Trim(), empresa.Codigo, cancellationToken);

        if (paquete is not null && (paquete.EstadoActual == TransitoStatus.Delivered || paquete.EstadoActual == TransitoStatus.Returned))
        {
            return ConstruirHistorial(paquete, empresa);
        }

        var movimientos = await proveedor.ObtenerHistorialAsync(numeroSeguimiento.Trim(), cancellationToken);

        if (paquete is null)
        {
            paquete = new Paquete(numeroSeguimiento.Trim(), empresa.Id);

            await _paqueteRepository.AgregarAsync(paquete, cancellationToken);
        }

        foreach (var movimiento in movimientos)
        {
            var transito = new TransitoPaquete(paquete.Id, movimiento.Estado, movimiento.Ubicacion, movimiento.Descripcion, movimiento.FechaEvento);
            paquete.AgregarTransito(transito);
        }

        await _paqueteRepository.ActualizarAsync(paquete, cancellationToken);

        return ConstruirHistorial(paquete, empresa);
    }

    private HistorialSeguimientoDto ConstruirHistorial(Paquete paquete, EmpresaEnvio empresa)
    {
        return new HistorialSeguimientoDto
        {
            NumeroSeguimiento = paquete.NumeroSeguimiento,
            EmpresaEnvio = empresa.Nombre,
            EstadoActual = paquete.EstadoActual,
            FechaCreacion = paquete.FechaCreacion,
            Movimientos = paquete.HistorialTransitos.OrderBy(t => t.FechaEvento).Select(t => new TransitoProveedorDto
            {
                Estado = t.Estado,
                Ubicacion = t.Ubicacion,
                Descripcion = t.Descripcion,
                FechaEvento = t.FechaEvento
            }).ToList()
        };
    }

    public async Task<RegistrarPaqueteRespuestaDto> RegistrarPaqueteAsync(string numeroSeguimiento, string codigoEmpresa, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numeroSeguimiento))
            throw new ArgumentException("El numero de seguimiento es obligatorio");

        if (string.IsNullOrWhiteSpace(codigoEmpresa))
            throw new ArgumentException("El codigo de la empresa es obligatorio");

        var empresa = await _empresaRepository.ObtenerPorCodigoAsync(codigoEmpresa.Trim().ToUpperInvariant(), cancellationToken);

        if (empresa is null || !empresa.Activa)
            throw new KeyNotFoundException("La empresa de envio no existe o se encuentra inactiva");

        var paqueteExistente = await _paqueteRepository.ObtenerPorSeguimientoAsync(numeroSeguimiento.Trim(), empresa.Codigo, cancellationToken);

        if (paqueteExistente is not null)
            throw new PaqueteDuplicadoException("El paquete ya se encuentra registrado");

        var paquete = new Paquete(numeroSeguimiento.Trim(), empresa.Id);

        await _paqueteRepository.AgregarAsync(paquete, cancellationToken);

        return new RegistrarPaqueteRespuestaDto
        {
            Id = paquete.Id,
            NumeroSeguimiento = paquete.NumeroSeguimiento,
            EmpresaEnvio = empresa.Nombre,
            EstadoActual = paquete.EstadoActual.ToString(),
            FechaCreacion = paquete.FechaCreacion
        };
    }

    public async Task<HistorialSeguimientoDto> ObtenerHistorialPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El identificador del paquete no es valido");
        
        var paquete = await _paqueteRepository.ObtenerPorIdAsync(id, cancellationToken);

        if (paquete is null)
            throw new KeyNotFoundException("El paquete no existe");
        
        var empresa = paquete.EmpresaEnvio;

        var proveedor = _proveedores.FirstOrDefault(p => p.CodigoEmpresa.Equals(empresa.Codigo, StringComparison.OrdinalIgnoreCase));

        if (proveedor is null)
            throw new InvalidOperationException($"No existe un proveedor de seguimiento para '{empresa.Codigo}'.");

        if (paquete.EstadoActual == TransitoStatus.Delivered || paquete.EstadoActual == TransitoStatus.Returned)
        {
            return ConstruirHistorial(paquete, empresa);
        }

        var movimientos = await proveedor.ObtenerHistorialAsync(paquete.NumeroSeguimiento, cancellationToken);

        foreach (var movimiento in movimientos)
        {
            var transito = new TransitoPaquete(paquete.Id, movimiento.Estado, movimiento.Ubicacion, movimiento.Descripcion, movimiento.FechaEvento);
            paquete.AgregarTransito(transito);
        }

        await _paqueteRepository.ActualizarAsync(paquete, cancellationToken);

        return ConstruirHistorial(paquete, empresa);
    }
}