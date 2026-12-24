namespace Warroom.Musa.Entities;

// Tabla dbo.Clientes — FKs PaisID → Paises y TipoClienteID → TiposCliente.
// OJO (confusión frecuente): Cliente COMPRA, Empleado VENDE. Ambos aparecen en Pedidos.
public class Cliente
{
    public int ClienteID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int PaisID { get; set; }
    public string Ciudad { get; set; } = string.Empty;
    public int TipoClienteID { get; set; }
    public DateOnly FechaRegistro { get; set; }
    public bool Activo { get; set; }

    public Pais Pais { get; set; } = null!;
    public TipoCliente TipoCliente { get; set; } = null!;
    public List<Pedido> Pedidos { get; set; } = [];

    public string NombreCompleto => $"{Nombre} {Apellido}";
}
