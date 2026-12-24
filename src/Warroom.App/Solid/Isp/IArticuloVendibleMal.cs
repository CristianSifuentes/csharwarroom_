namespace Warroom.Solid.Isp;

// ❌ VIOLA ISP: interfaz "gorda". Obliga a TODOS a prometer TODO.
//
// Negocio: Musa quiere vender láminas DIGITALES (se descargan, no viajan).
// Con esta interfaz, la lámina digital tiene que "implementar" CalcularEnvio y CostoSeguro…
// que no puede cumplir → lanza NotSupportedException.
//
// Y eso rompe LISKOV: el módulo de logística recorre los artículos llamando CalcularEnvio,
// funciona con todos… menos con la lámina digital → 💥 falla que solo pasa con un tipo de producto.
public interface IArticuloVendibleMal
{
    string Nombre { get; }
    decimal Precio { get; }
    decimal CalcularEnvio(int cantidad);
    decimal CostoSeguro();
    string GenerarLinkDescarga(string emailCliente);
}
