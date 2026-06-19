using MarcasBlancasWeb.Services;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet(
    "/api/ahorro",
    (decimal precio, decimal porcentaje) =>
    {
        try
        {
            decimal ahorro =
                AhorroService.CalcularAhorro(
                    precio,
                    porcentaje
                );

            decimal precioFinal =
                AhorroService.CalcularPrecioFinal(
                    precio,
                    porcentaje
                );

            return Results.Ok(new
            {
                precioOriginal = precio,
                porcentaje,
                ahorro,
                precioFinal
            });
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }
);

app.Run();

public partial class Program
{
}