using Warroom.Musa.Entities;

namespace Warroom.Oop;

// Antes: Moto : Vehicle (sin seguro).
// Negocio: libros, pinceles y láminas viajan en sobre o caja normal, sin seguro.
public class ArticuloEstandar : ArticuloArte
{
    private const decimal EnvioBase = 8m;
    private const decimal EnvioPorUnidad = 1.50m;

    public ArticuloEstandar(Producto producto) : base(producto) { }

    public override decimal CalcularEnvio(int cantidad) => EnvioBase + cantidad * EnvioPorUnidad;

    public override string Describir() => $"Artículo · {base.Describir()}";
}
