using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

// Null Object: cumple el contrato sin hacer nada (pruebas, cargas masivas, migraciones).
public class NotificadorSilencioso : INotificador
{
    public void PedidoConfirmado(Pedido pedido, string referenciaPago) { }
}
