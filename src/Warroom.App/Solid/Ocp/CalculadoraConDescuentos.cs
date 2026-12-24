using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

// Resultado con el detalle del cálculo (para el ticket y para auditoría).
public record ResultadoCalculo(decimal Subtotal, IDescuento Descuento, decimal MontoDescuento, decimal Total);

// ✅ CERRADA a modificación: no conoce ninguna promo concreta, solo IDescuento.
// Regla de negocio: los descuentos NO se acumulan → gana el MAYOR que aplique.
public class CalculadoraConDescuentos
{
    private readonly IEnumerable<IDescuento> _descuentos;

    public CalculadoraConDescuentos(IEnumerable<IDescuento> descuentos)
    {
        _descuentos = descuentos;
    }

    public ResultadoCalculo Calcular(Pedido pedido)
    {
        decimal subtotal = pedido.Subtotal;

        IDescuento mejor = new SinDescuento();
        foreach (var d in _descuentos)
            if (d.Aplica(pedido) && d.Porcentaje > mejor.Porcentaje)
                mejor = d;

        // La columna Total es decimal(12,2) → redondeamos a 2 decimales como lo guardará SQL Server.
        decimal monto = Math.Round(subtotal * mejor.Porcentaje, 2);
        return new ResultadoCalculo(subtotal, mejor, monto, subtotal - monto);
    }
}
