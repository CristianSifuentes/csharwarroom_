namespace Warroom.Musa.Entities;

// Tabla dbo.Pedidos — la tabla CENTRAL: une Cliente (compra), Empleado (vende) y Sucursal.
public class Pedido
{
    public int PedidoID { get; set; }
    public int ClienteID { get; set; }
    public int SucursalID { get; set; }
    public int EmpleadoID { get; set; }
    public DateTime FechaPedido { get; set; }                 // datetime2 → DateTime
    public string Estado { get; set; } = EstadosPedido.EnProceso;
    public decimal Total { get; set; }                        // decimal(12,2)
    public string? Notas { get; set; }                        // nvarchar(max) NULL

    public Cliente Cliente { get; set; } = null!;
    public Sucursal Sucursal { get; set; } = null!;
    public Empleado Empleado { get; set; } = null!;
    public List<DetallePedido> Detalles { get; set; } = [];

    // Regla de negocio: el precio se CONGELA al momento de la venta.
    // Productos.Precio puede cambiar mañana; DetallePedidos.PrecioUnitario no.
    public void AgregarLinea(Producto producto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(producto);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        Detalles.Add(new DetallePedido
        {
            ProductoID = producto.ProductoID,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = producto.Precio,                 // ← la "foto" del precio
            Pedido = this
        });
    }

    public decimal Subtotal => Detalles.Sum(d => d.Subtotal);
}

// Valores reales de la columna Estado (en vez de "strings mágicos" repartidos por el código).
public static class EstadosPedido
{
    public const string EnProceso = "En proceso";
    public const string Enviado = "Enviado";
    public const string Completado = "Completado";
    public const string Cancelado = "Cancelado";
}
