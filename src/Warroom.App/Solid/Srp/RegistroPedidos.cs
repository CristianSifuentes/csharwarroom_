using Warroom.Musa.Entities;

namespace Warroom.Solid.Srp;

// ✅ UNA responsabilidad: guardar pedidos. Dueño: TI.
// Hoy es una lista en memoria; mañana será SQL Server con EF Core.
// Ese cambio solo tocará ESTA clase (y con la D, ni siquiera eso: se crea otra).
public class RegistroPedidos
{
    private readonly List<Pedido> _pedidos = [];

    public IReadOnlyList<Pedido> Todos => _pedidos;     // se lee desde fuera, no se modifica

    public void Guardar(Pedido pedido)
    {
        pedido.PedidoID = _pedidos.Count + 1;           // simula el IDENTITY de SQL Server
        _pedidos.Add(pedido);
    }
}
