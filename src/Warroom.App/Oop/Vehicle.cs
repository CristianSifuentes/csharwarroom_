public abstract class Vehicle
{
    public string Modelo {get; private set;}
    public abstract decimal CacularTarifa(int dias);
    public abstract decimal CacularTarifa(int dias, bool conDescuento);


    public virtual string Describir() => $"{Modelo}";

    private int _kilometraje;
    public int Kilometraje => _kilometraje;

    protected Vehicle(string modelo)
    {
        // .NET 8+: valida y lanza la excepción correcta en una sola línea.
        //   null           → ArgumentNullException
        //   "" o "   "     → ArgumentException
        // El nombre del parámetro ("modelo") lo agrega solo (CallerArgumentExpression).
        // Equivale a:
        //   if (string.IsNullOrWhiteSpace(modelo))
        //       throw new ArgumentException("El modelo es obligatorio", nameof(modelo));
        ArgumentException.ThrowIfNullOrWhiteSpace(modelo);

        Modelo = modelo;
    }

    public void Recorrer(int km)
    {
        // .NET 8+: si km <= 0 lanza ArgumentOutOfRangeException con el nombre "km" y el valor recibido.
        // Equivale a:
        //   if (km <= 0)
        //       throw new ArgumentOutOfRangeException(nameof(km), km, "km debe ser mayor que cero");
        // Es una guard clause: si falla, el método termina aquí; por eso no hace falta else.
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(km);

        _kilometraje += km;
    }


}