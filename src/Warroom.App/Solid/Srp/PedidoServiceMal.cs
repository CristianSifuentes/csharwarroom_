using Warroom.Musa.Entities;

namespace Warroom.Solid.Srp;

// ❌ VIOLA SRP: una clase, MUCHAS razones para cambiar.
//
//  Razón 1 · FINANZAS  cambia la regla de descuento VIP           → editas esta clase
//  Razón 2 · MARKETING cambia el texto del ticket                 → editas esta clase
//  Razón 3 · TI        pasa de lista en memoria a SQL Server      → editas esta clase
//  Razón 4 · BODEGA    cambia la regla de stock                   → editas esta clase
//
// Riesgo de negocio: marketing pide cambiar el ticket para Navidad, alguien
// toca la línea equivocada y rompe el cálculo del cobro. Cuatro equipos, un archivo.
public class PedidoServiceMal
{
    private readonly List<Pedido> _pedidos = [];   // "base de datos" metida aquí adentro

    public Pedido Checkout(Cliente cliente, Empleado vendedor, IEnumerable<LineaCarrito> carrito)
    {
        var pedido = new Pedido
        {
            PedidoID = _pedidos.Count + 1,
            ClienteID = cliente.ClienteID, Cliente = cliente,
            EmpleadoID = vendedor.EmpleadoID, Empleado = vendedor,
            SucursalID = vendedor.SucursalID, Sucursal = vendedor.Sucursal,
            FechaPedido = DateTime.Now
        };

        // Bodega
        foreach (var linea in carrito)
        {
            linea.Producto.DescontarStock(linea.Cantidad);
            pedido.AgregarLinea(linea.Producto, linea.Cantidad);
        }

        // Finanzas
        decimal total = 0;
        foreach (var d in pedido.Detalles)
            total += d.Cantidad * d.PrecioUnitario;
        if (cliente.TipoClienteID == 4)                     // VIP → 15 %
            total *= 0.85m;
        pedido.Total = total;

        // TI (persistencia)
        _pedidos.Add(pedido);

        // Marketing (ticket)
        Console.WriteLine($"   Ticket #{pedido.PedidoID} · {cliente.NombreCompleto} ({cliente.TipoCliente.NombreTipo})");
        Console.WriteLine($"   Total: {pedido.Total:C}");

        return pedido;
    }
}
