using Warroom.Musa.Entities;
using Warroom.Oop.Contratos;

namespace Warroom.Oop;

// Antes: Car : Vehicle, IInsurable.
// Herencia: ObraOriginal "ES UN" ArticuloArte. Interfaz: "PUEDE" asegurarse.
// Negocio: una pintura o una escultura viaja en caja de madera, con seguro.
public class ObraOriginal : ArticuloArte, IAsegurable
{
    // Constantes con nombre, no números mágicos.
    private const decimal EnvioPorPieza = 45m;       // embalaje especial + manejo frágil
    private const decimal RecargoExpress = 0.50m;    // +50 %
    private const decimal TasaSeguro = 0.03m;        // 3 % del valor de la obra

    public ObraOriginal(Producto producto) : base(producto) { }

    // override → POLIMORFISMO EN EJECUCIÓN.
    public override decimal CalcularEnvio(int cantidad) => cantidad * EnvioPorPieza;

    // SOBRECARGA (overload) → POLIMORFISMO EN COMPILACIÓN: mismo nombre, otros parámetros.
    // Vive SOLO aquí: si fuera abstract en la base, ArticuloEstandar tendría que fingirla
    // con NotImplementedException → violaría Liskov (lección del BUG B).
    public decimal CalcularEnvio(int cantidad, bool express)
    {
        decimal normal = CalcularEnvio(cantidad);
        return express ? normal * (1 + RecargoExpress) : normal;
    }

    public decimal CostoSeguro() => Producto.Precio * TasaSeguro;

    // EXTENDER, no reemplazar: reutiliza lo de la base y agrega lo propio.
    public override string Describir() => $"Obra original · {base.Describir()}";
}
