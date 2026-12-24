using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

// Reglas por TipoCliente (tabla dbo.TiposCliente): Premium=2, Corporativo=3, VIP=4.
public class DescuentoPremium : IDescuento
{
    public string Nombre => "Cliente Premium";
    public decimal Porcentaje => 0.05m;
    public bool Aplica(Pedido pedido) => pedido.Cliente.TipoClienteID == 2;
}
