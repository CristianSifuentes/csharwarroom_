namespace Warroom.Musa.Entities;

// Tabla dbo.TiposCliente — Regular(1), Premium(2), Corporativo(3), VIP(4).
// Negocio: el tipo de cliente decide descuentos y prioridad de atención.
public class TipoCliente
{
    public int TipoClienteID { get; set; }
    public string NombreTipo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }                 // NULL permitido → string?

    public List<Cliente> Clientes { get; set; } = [];
}
