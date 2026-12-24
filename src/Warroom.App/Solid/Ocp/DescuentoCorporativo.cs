using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

public class DescuentoCorporativo : IDescuento
{
    public string Nombre => "Convenio corporativo";
    public decimal Porcentaje => 0.10m;
    public bool Aplica(Pedido pedido) => pedido.Cliente.TipoClienteID == 3;
}
