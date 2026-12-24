namespace Warroom.Musa.Entities;

// Tabla dbo.Categorias — Pintura, Escultura, Fotografía, Cerámica, Libros...
public class Categoria
{
    public int CategoriaID { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public List<Producto> Productos { get; set; } = [];
}
