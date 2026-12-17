using Warroom.Musa.Entities;

namespace Warroom.Solid.Dip;

// Pasarela de PRUEBA: aprueba todo sin mover dinero real.
// Negocio: QA y desarrollo prueban el checkout completo sin cobrar tarjetas de verdad.
public class PasarelaFalsa : IPasarelaPago
{
    private int _contador;

    public string Cobrar(Cliente cliente, decimal monto)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(monto);
        _contador++;
        return $"FAKE-{_contador:D4}";
    }
}
