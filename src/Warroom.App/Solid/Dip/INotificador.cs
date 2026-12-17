using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

// ABSTRACCIÓN de "avisarle al cliente": hoy consola, mañana correo, WhatsApp o SMS.
public interface INotificador
{
    void PedidoConfirmado(Pedido pedido, string referenciaPago);
}
