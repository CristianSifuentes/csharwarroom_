public abstract class Vehicle
{
    public string Modelo {get; private set;}
    public abstract decimal CacularTarifa(int dias);
    public abstract decimal CacularTarifa(int dias, bool conDescuento);


    public virtual string Describir() => $"{Modelo}";

    private int _kilometraje;
    public int Kilometraje => _kilometraje;

    


    public void Recorrer(int km)
    {
        if(km<= 0) throw new Exception("km no puede ser menor o igual a cero");
        else _kilometraje = Kilometraje + km;
    }

    protected Vehicle(string modelo)
    {
        if (string.IsNullOrEmpty(modelo))
        {
            throw new ArgumentException("Error");
        }
        Modelo = modelo;

    }
}