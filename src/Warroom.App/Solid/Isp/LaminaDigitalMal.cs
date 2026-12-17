namespace Warroom.Solid.Isp;

// ❌ Obligada a mentir: promete 3 cosas y solo cumple 1.
public class LaminaDigitalMal : IArticuloVendibleMal
{
    public string Nombre => "Lámina digital Flora Andina (PNG 4K)";
    public decimal Precio => 9.99m;

    public decimal CalcularEnvio(int cantidad) =>
        throw new NotSupportedException("Una obra digital no se envía físicamente.");   // ← viola Liskov

    public decimal CostoSeguro() =>
        throw new NotSupportedException("Una obra digital no se asegura.");

    public string GenerarLinkDescarga(string emailCliente) => $"https://musa.art/d/flora-andina?to={emailCliente}";
}
