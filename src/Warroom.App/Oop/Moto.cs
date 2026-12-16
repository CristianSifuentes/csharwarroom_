public class Moto : Vehicle
{
    public Moto(string modelo) : base(modelo)
    {
    }

    public override string Describir()
    {
        return base.Describir();
    }

    public override decimal CacularTarifa(int dias)
    {
        return dias * 300m;
    }

    public override decimal CacularTarifa(int dias, bool conDescuento)
    {
        throw new NotImplementedException();
    }
}