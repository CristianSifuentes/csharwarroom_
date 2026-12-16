public class RentaServiceMal
{
    public RentaServiceMal(
         CalculadoraRenta calculadoraRenta,
         ImpresoraRecibo impresoraRecibo, 
         RegistroRentas registroRentas
    )
    {
        
    }


    public void Rentar(Vehicle vehicle, int dias)
    {
        vehicle.CalcularTarifa(dias);
    }

    public void Imprimir()
    {
        Console.WriteLine("Print");
    }
}