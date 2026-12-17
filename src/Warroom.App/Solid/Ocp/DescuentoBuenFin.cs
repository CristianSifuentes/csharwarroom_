using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

// 🧪 LA PRUEBA DE OCP: esta promo se agregó SIN EDITAR ninguna clase existente.
//    git diff de este commit = 1 archivo nuevo + 1 línea en el composition root (la lista de promos).
//    CalculadoraConDescuentos, DescuentoVip, etc. → intactos → no pueden romperse.
//
// Negocio: temporada alta, 20 % para TODOS los clientes, solo en las fechas de la campaña.
// Las fechas entran por constructor → el año que viene es configuración, no código nuevo.
// Si la promo falla, se quita de la lista y el resto de la tienda sigue vendiendo.
public class DescuentoBuenFin : IDescuento
{
    private readonly DateTime _inicio;
    private readonly DateTime _fin;

    public DescuentoBuenFin(DateTime inicio, DateTime fin)
    {
        if (fin < inicio)
            throw new ArgumentException("La fecha fin no puede ser anterior al inicio.", nameof(fin));
        _inicio = inicio;
        _fin = fin;
    }

    public string Nombre => "Buen Fin";
    public decimal Porcentaje => 0.20m;
    public bool Aplica(Pedido pedido) => pedido.FechaPedido >= _inicio && pedido.FechaPedido < _fin.AddDays(1);
}
