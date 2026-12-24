using Warroom.Oop.Contratos;

namespace Warroom.Solid.Isp;

// ✅ Interfaces PEQUEÑAS: implementa SOLO lo que de verdad puede cumplir.
//    IVendible     → entra al checkout como cualquier otro producto (Liskov ✅)
//    IDescargable  → lo atiende el módulo de descargas
//    (NO IEnviable, NO IAsegurable → la paquetería ni se entera de que existe)
//
// Negocio: integrar un proveedor nuevo (un artista digital, un taller de marcos, una paquetería)
// = implementar solo SU interfaz. Más rápido, más barato, menos módulos afectados.
public class LaminaDigital : IVendible, IDescargable
{
    public string Nombre => "Lámina digital Flora Andina (PNG 4K)";
    public decimal Precio => 9.99m;

    public string GenerarLinkDescarga(string emailCliente) => $"https://musa.art/d/flora-andina?to={emailCliente}";
}
