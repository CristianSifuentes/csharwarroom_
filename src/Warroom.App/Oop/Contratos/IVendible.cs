namespace Warroom.Oop.Contratos;

// Lo MÍNIMO que todo lo que Musa vende debe cumplir: tener nombre y precio.
// Físico o digital, todo entra al MISMO checkout por este contrato (Liskov).
public interface IVendible
{
    string Nombre { get; }
    decimal Precio { get; }
}
