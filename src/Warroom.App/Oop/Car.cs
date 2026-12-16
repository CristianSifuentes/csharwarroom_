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

    public override decimal CacularTarifa(int dias, bool conDescuento)
    {
               decimal precioNormal = dias * 500m;
        if (conDescuento)
        {
            
            return precioNormal * 0.20m;
        }
        return precioNormal;;
    }

    public decimal CostoSeguro()
    {
        return 403 * 500m;
    }

    public override string Describir()
    {
        return "Este es un carro";
        // return base.Describir();
    }
}