using MarcasBlancasWeb.Services;

namespace MarcasBlancasWeb.Tests;

public class AhorroServiceTests
{
    [Fact]
    public void CalcularAhorro_Con45PorCiento_RetornaNueve()
    {
        decimal precio = 20;
        decimal porcentaje = 45;

        decimal resultado =
            AhorroService.CalcularAhorro(
                precio,
                porcentaje
            );

        Assert.Equal(9m, resultado);
    }

    [Fact]
    public void CalcularPrecioFinal_Con45PorCiento_RetornaOnce()
    {
        decimal precio = 20;
        decimal porcentaje = 45;

        decimal resultado =
            AhorroService.CalcularPrecioFinal(
                precio,
                porcentaje
            );

        Assert.Equal(11m, resultado);
    }

    [Fact]
    public void CalcularAhorro_ConPrecioCero_GeneraExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            AhorroService.CalcularAhorro(0, 45)
        );
    }

    [Fact]
    public void CalcularAhorro_ConPorcentajeMayor100_GeneraExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            AhorroService.CalcularAhorro(20, 120)
        );
    }
}