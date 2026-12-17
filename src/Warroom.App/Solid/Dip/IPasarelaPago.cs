using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

// ABSTRACCIÓN del proveedor de pagos.
// Negocio: no quedas atado a un proveedor → negocias comisiones; abres otro país con
// su pasarela local (Mercado Pago, Stripe, PayU…) creando UNA clase, sin reescribir el checkout.
public interface IPasarelaPago
{
    string Cobrar(Cliente cliente, decimal monto);   // devuelve la referencia del cobro
}
