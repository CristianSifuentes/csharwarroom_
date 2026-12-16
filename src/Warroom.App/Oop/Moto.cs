// Moto hereda de Vehicle pero NO implementa IInsurable: no todos los vehículos se aseguran.
public class Moto : Vehicle
{
    private const decimal TarifaPorDia = 300m;

    public Moto(string modelo) : base(modelo)
    {
    }

    // [BUG 5 corregido] Extiende el Describir() de la base en lugar de reemplazarlo.
    public override string Describir() => $"Moto {base.Describir()}";

    public override decimal CalcularTarifa(int dias) => dias * TarifaPorDia;

    // [BUG B corregido] Aquí estaba:
    //     public override decimal CacularTarifa(int dias, bool conDescuento)
    //         => throw new NotImplementedException();
    // Moto estaba OBLIGADA a tenerlo porque era abstract en Vehicle.
    // Si alguien recorría List<Vehicle> y llamaba CalcularTarifa(3, true) → 💥 con la moto.
    // Eso viola Liskov. Ahora la sobrecarga vive solo en Car y Moto no tiene que fingir.
}
