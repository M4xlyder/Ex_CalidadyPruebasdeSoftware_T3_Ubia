namespace MarcasBlancasWeb.Services;

public static class AhorroService
{
    public static decimal CalcularAhorro(
        decimal precio,
        decimal porcentaje
    )
    {
        if (precio <= 0)
        {
            throw new ArgumentException(
                "El precio debe ser mayor que cero.",
                nameof(precio)
            );
        }

        if (porcentaje < 0 || porcentaje > 100)
        {
            throw new ArgumentException(
                "El porcentaje debe estar entre 0 y 100.",
                nameof(porcentaje)
            );
        }

        return Math.Round(precio * porcentaje / 100, 2);
    }

    public static decimal CalcularPrecioFinal(
        decimal precio,
        decimal porcentaje
    )
    {
        decimal ahorro = CalcularAhorro(precio, porcentaje);

        return Math.Round(precio - ahorro, 2);
    }
}