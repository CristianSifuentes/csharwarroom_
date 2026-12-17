using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

public class NotificadorConsola : INotificador
{
    public void PedidoConfirmado(Pedido pedido, string referenciaPago) =>
        Console.WriteLine($"   📧 Para {pedido.Cliente.Email}: pedido #{pedido.PedidoID} confirmado ({pedido.Total:C}, pago {referenciaPago})");
}
