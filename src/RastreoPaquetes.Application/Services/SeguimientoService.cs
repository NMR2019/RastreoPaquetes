using System.Data.SqlTypes;
using RastreoPaquetes.Application.DTOs;
using RastreoPaquetes.Application.Interfaces;

namespace RastreoPaquetes.Application.Services;
public class SeguimientoService
{
    private readonly IEnumerable<IProveedorSeguimiento> _proveedores;
    public SeguimientoService(IEnumerable<IProveedorSeguimiento> proveedores)
    {
        _proveedores = proveedores;
    }

    public async Task<IReadOnlyCollection<TransitoProveedorDto>> ObtenerHistorialAsync(string codigoEmpresa, string numeroSeguimiento, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigoEmpresa))
            throw new ArgumentException("El codigo de la empresa es obligatorio.", nameof(codigoEmpresa));

        if (string.IsNullOrWhiteSpace(numeroSeguimiento))
            throw new ArgumentException("El numero de seguimiento es obligatorio.", nameof(numeroSeguimiento));

        var proveedor = _proveedores.FirstOrDefault(p => p.CodigoEmpresa.Equals(codigoEmpresa.Trim(), StringComparison.OrdinalIgnoreCase));

        if (proveedor is null)
            throw new InvalidOperationException($"No existe un proveedor de seguimiento registrado con el codigo '{codigoEmpresa}'.");

        return await proveedor.ObtenerHistorialAsync(numeroSeguimiento.Trim(), cancellationToken);
    }
}