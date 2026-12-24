using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

public class DescuentoVip : IDescuento
{
    public string Nombre => "Cliente VIP";
    public decimal Porcentaje => 0.15m;
    public bool Aplica(Pedido pedido) => pedido.Cliente.TipoClienteID == 4;
}
