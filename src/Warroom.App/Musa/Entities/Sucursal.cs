namespace Warroom.Musa.Entities;

// Tabla dbo.Sucursales — FK PaisID → Paises.
public class Sucursal
{
    public int SucursalID { get; set; }
    public string NombreSucursal { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public int PaisID { get; set; }                           // la columna FK
    public string DireccionCompleta { get; set; } = string.Empty;
    public bool Activo { get; set; }                          // bit → bool

    // Navegación N → 1 (= null! le dice al compilador "EF lo llenará").
    public Pais Pais { get; set; } = null!;
    public List<Empleado> Empleados { get; set; } = [];
    public List<Pedido> Pedidos { get; set; } = [];
}
