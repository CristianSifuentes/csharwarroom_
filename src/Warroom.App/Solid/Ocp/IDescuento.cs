using Warroom.Musa.Entities;

namespace Warroom.Solid.Ocp;

// ✅ El CONTRATO de toda promoción. Patrón Strategy: cada regla es una clase intercambiable.
// ABIERTO a extensión  → promo nueva = clase nueva que implementa IDescuento.
// CERRADO a modificación → la calculadora (ya probada) no se vuelve a tocar.
public interface IDescuento
{
    string Nombre { get; }
    decimal Porcentaje { get; }           // 0.15m = 15 %
    bool Aplica(Pedido pedido);           // ¿esta promo le toca a este pedido?
}
