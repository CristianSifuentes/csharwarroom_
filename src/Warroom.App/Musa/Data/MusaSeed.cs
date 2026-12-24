using Warroom.Musa.Entities;

namespace Warroom.Musa.Data;

// Datos EN MEMORIA copiados de filas REALES de la base Musa (SQL Server en Docker).
// Sirven mientras aprendemos SOLID sin base de datos.
// Siguiente paso: EF Core los reemplaza leyendo de la BD → mismo resultado, otra fuente.
// (Eso, por cierto, es la D de SOLID: el código de negocio no debe saber de DÓNDE vienen los datos.)
public static class MusaSeed
{
    public static List<TipoCliente> TiposCliente { get; } =
    [
        new() { TipoClienteID = 1, NombreTipo = "Regular",     Descripcion = "Cliente estándar con beneficios básicos" },
        new() { TipoClienteID = 2, NombreTipo = "Premium",     Descripcion = "Cliente con descuentos especiales y envío prioritario" },
        new() { TipoClienteID = 3, NombreTipo = "Corporativo", Descripcion = "Empresa con convenio de compras al por mayor" },
        new() { TipoClienteID = 4, NombreTipo = "VIP",         Descripcion = "Cliente con máximos beneficios y atención personalizada" },
    ];

    public static List<Pais> Paises { get; } =
    [
        new() { PaisID = 1,  CodigoPais = "AR", NombrePais = "Argentina", Continente = "América del Sur" },
        new() { PaisID = 2,  CodigoPais = "CL", NombrePais = "Chile",     Continente = "América del Sur" },
        new() { PaisID = 4,  CodigoPais = "CO", NombrePais = "Colombia",  Continente = "América del Sur" },
        new() { PaisID = 7,  CodigoPais = "UY", NombrePais = "Uruguay",   Continente = "América del Sur" },
        new() { PaisID = 12, CodigoPais = "PA", NombrePais = "Panamá",    Continente = "América Central" },
    ];

    public static List<Categoria> Categorias { get; } =
    [
        new() { CategoriaID = 1, NombreCategoria = "Pintura" },
        new() { CategoriaID = 2, NombreCategoria = "Escultura" },
        new() { CategoriaID = 3, NombreCategoria = "Fotografía" },
        new() { CategoriaID = 4, NombreCategoria = "Materiales de Arte" },
        new() { CategoriaID = 5, NombreCategoria = "Cerámica" },
        new() { CategoriaID = 6, NombreCategoria = "Libros de Arte" },
        new() { CategoriaID = 7, NombreCategoria = "Grabado y Serigrafía" },
        new() { CategoriaID = 8, NombreCategoria = "Ilustración y Láminas" },
    ];

    public static List<Producto> Productos { get; } =
    [
        new(1,  "PINT-001", "Óleo Atardecer en los Andes",   1, 2299.99m, 399),
        new(5,  "PINT-005", "Carboncillo Estudio de Manos",  1,   99.99m,  17),
        new(9,  "ESC-001",  "Bronce Pequeño Cóndor",         2,  129.99m, 279),
        new(15, "FOTO-001", "Fotografía Salar de Uyuni",     3,  599.99m, 428),
        new(20, "MAT-001",  "Set de Pinceles Pelo de Marta", 4,   18.99m, 230),
        new(24, "CER-001",  "Vasija Ceremonial de Gres",     5,  899.99m,  23),
        new(29, "LIB-001",  "La Historia del Arte - Gombrich", 6, 42.99m, 476),
        new(33, "GRAB-001", "Xilografía Selva",              7,  139.99m, 337),
        new(37, "ILUS-002", "Lámina Flora Andina",           8,   34.99m, 127),
    ];

    public static List<Sucursal> Sucursales { get; } =
    [
        new() { SucursalID = 1, NombreSucursal = "Sucursal Buenos Aires Centro", Ciudad = "Buenos Aires", PaisID = 1, DireccionCompleta = "Av. Corrientes 1234, CABA", Activo = true },
        new() { SucursalID = 2, NombreSucursal = "Sucursal Palermo",             Ciudad = "Buenos Aires", PaisID = 1, DireccionCompleta = "Thames 1850, Palermo, CABA", Activo = true },
    ];

    public static List<Empleado> Empleados { get; } =
    [
        new() { EmpleadoID = 1, Nombre = "Carlos", Apellido = "García", Email = "carlos.garcía1@musa.art", SucursalID = 1, FechaIngreso = new(2020, 4, 1),  Cargo = "Gerente de Sucursal", Activo = true },
        new() { EmpleadoID = 2, Nombre = "María",  Apellido = "López",  Email = "maría.lópez2@musa.art",   SucursalID = 2, FechaIngreso = new(2023, 4, 10), Cargo = "Jefe de Ventas",      Activo = true },
    ];

    // Un cliente real de cada TipoCliente (los primeros de la tabla).
    public static List<Cliente> Clientes { get; } =
    [
        new() { ClienteID = 5, Nombre = "Nicolás",   Apellido = "González", Email = "nicolás.gonzález5@email.com",  PaisID = 4,  Ciudad = "Cali",       TipoClienteID = 1, FechaRegistro = new(2022, 6, 29),  Activo = true },
        new() { ClienteID = 1, Nombre = "Martín",    Apellido = "García",   Email = "martín.garcía1@email.com",     PaisID = 12, Ciudad = "Colón",      TipoClienteID = 2, FechaRegistro = new(2022, 11, 17), Activo = true },
        new() { ClienteID = 2, Nombre = "Florencia", Apellido = "López",    Email = "florencia.lópez2@email.com",   PaisID = 2,  Ciudad = "Valparaíso", TipoClienteID = 3, FechaRegistro = new(2024, 3, 8),   Activo = true },
        new() { ClienteID = 3, Nombre = "Santiago",  Apellido = "Martínez", Email = "santiago.martínez3@email.com", PaisID = 7,  Ciudad = "Montevideo", TipoClienteID = 4, FechaRegistro = new(2023, 8, 20),  Activo = true },
    ];

    // Constructor estático: corre UNA vez, la primera vez que se usa MusaSeed.
    // Conecta las navegaciones (lo que EF Core hará solo con Include/fix-up).
    static MusaSeed()
    {
        foreach (var p in Productos)
            p.Categoria = Categorias.Single(c => c.CategoriaID == p.CategoriaID);

        foreach (var s in Sucursales)
            s.Pais = Paises.Single(x => x.PaisID == s.PaisID);

        foreach (var e in Empleados)
            e.Sucursal = Sucursales.Single(s => s.SucursalID == e.SucursalID);

        foreach (var c in Clientes)
        {
            c.Pais = Paises.Single(p => p.PaisID == c.PaisID);
            c.TipoCliente = TiposCliente.Single(t => t.TipoClienteID == c.TipoClienteID);
        }
    }

    public static Producto Producto(string codigo) => Productos.Single(p => p.CodigoProducto == codigo);
    public static Cliente ClienteTipo(string nombreTipo) => Clientes.Single(c => c.TipoCliente.NombreTipo == nombreTipo);
}
