using Warroom.Musa.Entities;

namespace Warroom.Solid.Srp;

// ✅ UNA responsabilidad: cuánto cuesta el pedido. Dueño: FINANZAS.
// Si cambia el cálculo, solo se toca este archivo.
//
// ⚠️ Pero mira el if de abajo: cada promoción nueva = editar este método.
// SRP lo AISLÓ, pero no lo hizo EXTENSIBLE. Eso lo resuelve la O (Solid/Ocp).
public class CalculadoraPedido
{
    public decimal Calcular(Pedido pedido)
    {
        decimal subtotal = pedido.Subtotal;                 // Σ Cantidad × PrecioUnitario

        if (pedido.Cliente.TipoClienteID == 4)              // VIP → 15 %
            return subtotal * 0.85m;

        return subtotal;
    }
}
