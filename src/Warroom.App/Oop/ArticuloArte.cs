using Warroom.Musa.Entities;
using Warroom.Oop.Contratos;

namespace Warroom.Oop;

// Antes: abstract class Vehicle.
// ArticuloArte = "algo que Musa vende y despacha". Envuelve a la entidad Producto (la fila de la tabla)
// y le agrega COMPORTAMIENTO de negocio (cómo se envía, cómo se describe).
//
// Por qué no meter esto en Producto: Producto es el espejo de la tabla; la tabla NO tiene
// "tipo de envío". La regla depende de la CATEGORÍA → la modelamos aparte.
//
// abstract → no se puede hacer new ArticuloArte(...): solo existe como Obra o como Artículo estándar.
public abstract class ArticuloArte : IVendible, IEnviable
{
    public Producto Producto { get; }                 // solo get → se asigna en el constructor y ya

    // IVendible: lo que el checkout necesita saber de CUALQUIER artículo.
    public string Nombre => Producto.NombreProducto;
    public decimal Precio => Producto.Precio;

    protected ArticuloArte(Producto producto)         // protected → solo las hijas lo llaman (base(...))
    {
        ArgumentNullException.ThrowIfNull(producto);  // .NET 6+: guard clause en una línea
        Producto = producto;
    }

    // abstract → "OBLIGO a cada hija a implementarlo" (antes: CalcularTarifa(dias)).
    public abstract decimal CalcularEnvio(int cantidad);

    // virtual → "DOY uno por defecto, la hija PUEDE extenderlo con override + base.Describir()".
    public virtual string Describir() => $"{Producto.NombreProducto} [{Producto.CodigoProducto}]";

    // FACTORY: decide QUÉ hija crear según la categoría de la BD.
    // Ojo (OCP): este switch hay que editarlo si nace una categoría con otra logística.
    // Es aceptable porque está en UN solo lugar; el resto del sistema usa ArticuloArte sin preguntar.
    public static ArticuloArte Desde(Producto producto) => producto.CategoriaID switch
    {
        1 or 2 or 3 or 5 or 7 => new ObraOriginal(producto),   // Pintura, Escultura, Fotografía, Cerámica, Grabado
        _                     => new ArticuloEstandar(producto) // Materiales, Libros, Láminas
    };
}
