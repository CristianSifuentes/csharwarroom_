using Warroom.Musa.Data;
using Warroom.Oop;
using Warroom.Oop.Contratos;

namespace Warroom.Demos;

// Los 4 pilares de OOP con productos reales de Musa.
public static class OopDemo
{
    public static void Run()
    {
        Console.WriteLine("══ OOP · Catálogo Musa ══");

        // ABSTRACCIÓN + HERENCIA: la lista es del tipo BASE; adentro hay hijas distintas.
        List<ArticuloArte> carrito =
        [
            ArticuloArte.Desde(MusaSeed.Producto("PINT-001")),   // Óleo → ObraOriginal
            ArticuloArte.Desde(MusaSeed.Producto("CER-001")),    // Vasija → ObraOriginal
            ArticuloArte.Desde(MusaSeed.Producto("LIB-001")),    // Gombrich → ArticuloEstandar
        ];

        foreach (var articulo in carrito)
        {
            // POLIMORFISMO: misma llamada, resultado distinto según el tipo real.
            Console.WriteLine($"{articulo.Describir()} → envío x2: {articulo.CalcularEnvio(2):C}");

            // PATTERN MATCHING: pregunto al ELEMENTO si cumple el contrato (no a la lista).
            if (articulo is IAsegurable asegurable)
                Console.WriteLine($"   Seguro: {asegurable.CostoSeguro():C}");

            // La sobrecarga express solo existe en ObraOriginal → primero pregunto el tipo.
            if (articulo is ObraOriginal obra)
                Console.WriteLine($"   Envío express x2: {obra.CalcularEnvio(2, express: true):C}");
        }

        // ENCAPSULAMIENTO: Stock solo cambia vía DescontarStock(), que valida la regla.
        var carboncillo = MusaSeed.Producto("PINT-005");      // stock real: 17
        carboncillo.DescontarStock(5);
        Console.WriteLine($"{carboncillo.NombreProducto}: quedan {carboncillo.Stock} en bodega");

        // carboncillo.Stock = 1000;   // ❌ no compila: Stock tiene private set

        // Dos errores distintos = dos excepciones distintas:
        try { carboncillo.DescontarStock(-5); }               // argumento inválido
        catch (ArgumentOutOfRangeException ex)
        { Console.WriteLine($"Error esperado → {ex.GetType().Name}: {ex.ParamName} = {ex.ActualValue}"); }

        try { carboncillo.DescontarStock(50); }               // estado inválido: no alcanza
        catch (InvalidOperationException ex)
        { Console.WriteLine($"Error esperado → {ex.GetType().Name}: {ex.Message}"); }

        Console.WriteLine();
    }
}
