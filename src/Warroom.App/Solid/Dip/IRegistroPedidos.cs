using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

// ABSTRACCIÓN de "dónde se guardan los pedidos".
// Hoy: RegistroPedidosEnMemoria. Siguiente paso: RegistroPedidosEf (EF Core → SQL Server, tabla dbo.Pedidos).
// El CheckoutService no se entera del cambio.
public interface IRegistroPedidos
{
    void Guardar(Pedido pedido);
    IReadOnlyList<Pedido> Todos { get; }
}
