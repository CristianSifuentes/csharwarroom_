using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

// Patrón NULL OBJECT: "no hay descuento" también es un descuento (de 0 %).
// Evita null y evita el if (descuento != null) en todo el código.
public class SinDescuento : IDescuento
{
    public string Nombre => "Sin descuento";
    public decimal Porcentaje => 0m;
    public bool Aplica(Pedido pedido) => true;
}
