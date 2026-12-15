using RastreoPaquetes.Domain.Entities;
using RastreoPaquetes.Domain.Enums;

namespace RastreoPaquetes.Tests.Domain;

public class PaqueteTests
{
    [Fact]
    public void CrearPaquete_DebeIniciarConEstadoRegistered()
    {
        var numeroSeguimiento = "DHL123456";
        var empresaEnvioId = 1;

        var paquete = new Paquete(numeroSeguimiento, empresaEnvioId);

        Assert.Equal(TransitoStatus.Registered, paquete.EstadoActual);
    }

    [Fact]
    public void AgregarTransito_DebeActualizarEstadoActualDelPaquete()
    {
        var paquete = new Paquete("DHL123456", 1);

        var transito = new TransitoPaquete(1, TransitoStatus.InTransit, "San Salvador", "El paquete se encuentra en transito", DateTime.UtcNow
        );

        paquete.AgregarTransito(transito);

        Assert.Equal(TransitoStatus.InTransit, paquete.EstadoActual);
        Assert.Single(paquete.HistorialTransitos);
    }

    [Fact]
    public void AgregarTransito_CuandoPaqueteEstaEntregado_DebeLanzarExcepcion()
    {
        var paquete = new Paquete("DHL123456", 1);
        var transitoEntregado = new TransitoPaquete(1, TransitoStatus.Delivered, "San Salvador", "Paquete entregado correctamente", DateTime.UtcNow);
        var nuevoTransito = new TransitoPaquete(1, TransitoStatus.InTransit, "Santa Tecla", "Nuevo movimiento", DateTime.UtcNow.AddMinutes(5));

        paquete.AgregarTransito(transitoEntregado);

        Assert.Throws<InvalidOperationException>(() => paquete.AgregarTransito(nuevoTransito));
    }
}