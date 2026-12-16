// Herencia: Car "es un" Vehicle (una sola clase base)
// + Interfaz: Car "puede" asegurarse (puede implementar VARIAS interfaces).
public class Car : Vehicle, IInsurable
{
    // Constantes con nombre en lugar de números mágicos (403 * 500m, 0.20m...).
    private const decimal TarifaPorDia = 500m;
    private const decimal PorcentajeDescuento = 0.20m;   // 20 %
    private const decimal ValorAsegurado = 200_000m;
    private const decimal TasaSeguro = 0.05m;             // 5 % del valor

    public Car(string modelo) : base(modelo)   // base(...) → el constructor de Vehicle valida y asigna Modelo
    {
    }

    // [BUG 3 corregido] Aquí estaban:
    //     public int Id { get; set; }
    //     public string Modelo { get; set; } = string.Empty;
    // Ese Modelo OCULTABA al heredado (warning CS0108) → dos "Modelo" distintos y uno con set público.
    // Car ya hereda Modelo de Vehicle (con private set): no se vuelve a declarar.

    // override → POLIMORFISMO EN EJECUCIÓN: Vehicle lo declara abstract, Car da su versión.
    public override decimal CalcularTarifa(int dias) => dias * TarifaPorDia;

    // [BUG B corregido] SOBRECARGA (overload) → POLIMORFISMO EN COMPILACIÓN:
    // mismo nombre, distintos parámetros. Vive SOLO en Car, sin override.
    // Antes era abstract en Vehicle y obligaba a Moto a lanzar NotImplementedException
    // → violaba Liskov (la L de SOLID): una hija no debe romper el contrato de su base.
    public decimal CalcularTarifa(int dias, bool conDescuento)
    {
        decimal precioNormal = CalcularTarifa(dias);      // reutiliza la otra sobrecarga

        // [BUG C corregido] Antes: precioNormal * 0.20m → cobraba el 20 %.
        // Un descuento del 20 % significa pagar el 80 %: precio * (1 - 0.20).
        return conDescuento
            ? precioNormal * (1 - PorcentajeDescuento)
            : precioNormal;
    }

    // Implementación de la interfaz IInsurable.
    public decimal CostoSeguro() => ValorAsegurado * TasaSeguro;

    // [BUG 5 corregido] EXTENDER en lugar de REEMPLAZAR:
    // base.Describir() devuelve el Modelo ("Sentra") y le agregamos lo propio de Car.
    public override string Describir() => $"Carro {base.Describir()}";
}
