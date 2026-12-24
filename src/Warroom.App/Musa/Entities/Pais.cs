namespace Warroom.Musa.Entities;

// Tabla dbo.Paises — catálogo raíz: no depende de nadie.
// Las propiedades { get; set; } con el MISMO nombre que la columna permiten que
// EF Core (siguiente paso) mapee la clase sin configuración extra.
public class Pais
{
    public int PaisID { get; set; }
    public string CodigoPais { get; set; } = string.Empty;   // char(2): "AR", "MX"...
    public string NombrePais { get; set; } = string.Empty;
    public string Continente { get; set; } = string.Empty;

    // Navegación 1 → N: un país tiene muchos clientes y muchas sucursales.
    public List<Cliente> Clientes { get; set; } = [];
    public List<Sucursal> Sucursales { get; set; } = [];
}
