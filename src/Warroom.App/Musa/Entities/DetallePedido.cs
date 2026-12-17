namespace Warroom.Musa.Entities;

// Tabla dbo.DetallePedidos — tabla PUENTE (muchos a muchos) entre Pedidos y Productos,
// con datos propios de la relación: Cantidad y PrecioUnitario.
public class DetallePedido
{
    public int DetalleID { get; set; }
    public int PedidoID { get; set; }
    public int ProductoID { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }               // precio AL MOMENTO de la venta

    public Pedido Pedido { get; set; } = null!;
    public Producto Producto { get; set; } = null!;

    public decimal Subtotal => Cantidad * PrecioUnitario;     // calculado, no es columna
}
