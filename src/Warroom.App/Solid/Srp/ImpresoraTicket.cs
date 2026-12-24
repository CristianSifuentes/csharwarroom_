using Warroom.Musa.Entities;

namespace Warroom.Solid.Srp;

// ✅ UNA responsabilidad: cómo se VE el ticket. Dueño: MARKETING.
// Cambiar el diseño para Navidad no puede romper el cobro: aquí no hay cálculos.
//
// Recibe los datos en el MÉTODO, no en el constructor: una impresora sirve para MUCHOS tickets.
public class ImpresoraTicket
{
    public void Imprimir(Pedido pedido)
    {
        Console.WriteLine($"   Ticket #{pedido.PedidoID} · {pedido.Cliente.NombreCompleto} ({pedido.Cliente.TipoCliente.NombreTipo})");
        Console.WriteLine($"   Atendió: {pedido.Empleado.NombreCompleto} · {pedido.Sucursal.NombreSucursal}");
        foreach (var d in pedido.Detalles)
            Console.WriteLine($"     {d.Cantidad} x {d.Producto.NombreProducto,-30} {d.PrecioUnitario,10:C} = {d.Subtotal,10:C}");
        Console.WriteLine($"   Total: {pedido.Total:C}");
    }
}
