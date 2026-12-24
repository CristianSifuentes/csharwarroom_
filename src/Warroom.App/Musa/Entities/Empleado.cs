namespace Warroom.Musa.Entities;

// Tabla dbo.Empleados — FK SucursalID → Sucursales.
public class Empleado
{
    public int EmpleadoID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SucursalID { get; set; }
    public DateOnly FechaIngreso { get; set; }                // date → DateOnly
    public string Cargo { get; set; } = string.Empty;
    public bool Activo { get; set; }

    public Sucursal Sucursal { get; set; } = null!;
    public List<Pedido> Pedidos { get; set; } = [];

    // Propiedad calculada (solo get): NO es columna; EF Core la ignora por convención.
    public string NombreCompleto => $"{Nombre} {Apellido}";
}
