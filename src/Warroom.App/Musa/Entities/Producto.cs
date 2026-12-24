namespace Warroom.Musa.Entities;

// Tabla dbo.Productos — FK CategoriaID → Categorias.
//
// ENCAPSULAMIENTO (antes: Vehicle.Kilometraje + Recorrer):
// Stock tiene "private set" → nadie de fuera puede hacer producto.Stock = -10.
// Solo cambia a través de métodos que VALIDAN la regla de negocio.
public class Producto
{
    public int ProductoID { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public int CategoriaID { get; set; }
    public decimal Precio { get; set; }                       // decimal(10,2) — precio ACTUAL de catálogo
    public int Stock { get; private set; }                    // EF Core sí sabe usar private set
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }

    public Categoria Categoria { get; set; } = null!;
    public List<DetallePedido> DetallePedidos { get; set; } = [];

    // Constructor vacío para EF Core (lo usa al leer filas de la BD).
    public Producto() { }

    // Constructor para crear productos en código: el stock inicial entra validado.
    public Producto(int productoId, string codigo, string nombre, int categoriaId, decimal precio, int stock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentOutOfRangeException.ThrowIfNegative(precio);
        ArgumentOutOfRangeException.ThrowIfNegative(stock);

        ProductoID = productoId;
        CodigoProducto = codigo;
        NombreProducto = nombre;
        CategoriaID = categoriaId;
        Precio = precio;
        Stock = stock;
        Activo = true;
    }

    // Regla de negocio: no se puede vender más de lo que hay en bodega.
    public void DescontarStock(int cantidad)
    {
        // Guard clause .NET 8+: cantidad <= 0 → ArgumentOutOfRangeException (error del que llama).
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        // Estado inválido del OBJETO (no del argumento) → InvalidOperationException.
        if (cantidad > Stock)
            throw new InvalidOperationException(
                $"Stock insuficiente de '{NombreProducto}': hay {Stock}, se pidieron {cantidad}.");

        Stock -= cantidad;
    }

    public void ReponerStock(int cantidad)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        Stock += cantidad;
    }
}
