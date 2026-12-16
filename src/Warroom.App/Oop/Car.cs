public class Car: Vehicle, Iinsurable
{
    public Car(string modelo) : base(modelo)
    {
    }

    public int Id { get; set; }
    public string Modelo { get; set; } = string.Empty;

    public override decimal CacularTarifa(int dias)
    {
         return dias * 500m;
    }

    public decimal CostoSeguro()
    {
        return 403 * 500m;
    }

    public override string Describir()
    {
        return base.Describir();
    }
}