using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

// DETALLE (implementación) — depende de la abstracción, no al revés.
public class RegistroPedidosEnMemoria : IRegistroPedidos
{
    private readonly List<Pedido> _pedidos = [];
    public IReadOnlyList<Pedido> Todos => _pedidos;

    public void Guardar(Pedido pedido)
    {
        pedido.PedidoID = _pedidos.Count + 1;
        _pedidos.Add(pedido);
    }
}
