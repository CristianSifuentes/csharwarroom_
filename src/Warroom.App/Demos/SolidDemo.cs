using Warroom.Musa.Data;
using Warroom.Oop;
using Warroom.Oop.Contratos;
using Warroom.Solid;

namespace Warroom.Demos;

// SOLID aplicado al checkout de Musa.
// Los métodos se llaman DemoSrp/DemoOcp... y NO Srp/Ocp: dentro de un método llamado Srp(),
// el nombre "Srp" sería el MÉTODO y no el namespace → error CS0119.
public static class SolidDemo
{
    public static void Run()
    {
        DemoSrp();
        DemoOcp();
        DemoLspIsp();
        DemoDip();
    }

    private static void DemoSrp()
    {
        Console.WriteLine("══ S · Responsabilidad única ══");
        var vip = MusaSeed.ClienteTipo("VIP");
        var vendedor = MusaSeed.Empleados[0];
        LineaCarrito[] carrito =
        [
            new(MusaSeed.Producto("FOTO-001"), 1),
            new(MusaSeed.Producto("LIB-001"), 2),
        ];

        Console.WriteLine(" ❌ Todo en una clase:");
        new Solid.Srp.PedidoServiceMal().Checkout(vip, vendedor, carrito);

        Console.WriteLine(" ✅ Cada pieza con su dueño:");
        var registro = new Solid.Srp.RegistroPedidos();
        var checkout = new Solid.Srp.CheckoutService(
            new Solid.Srp.CalculadoraPedido(),
            new Solid.Srp.ImpresoraTicket(),
            registro);
        checkout.Checkout(vip, vendedor, carrito);
        Console.WriteLine($"   Pedidos guardados: {registro.Todos.Count}");
        Console.WriteLine("   → Mismo total. SRP no cambia QUÉ hace el sistema, sino DÓNDE vive cada regla.\n");
    }

    private static void DemoOcp()
    {
        Console.WriteLine("══ O · Abierto/Cerrado ══");
        var vendedor = MusaSeed.Empleados[1];

        // Las promos vigentes se ARMAN aquí (composition root). La calculadora no las conoce.
        List<Solid.Ocp.IDescuento> promos =
        [
            new Solid.Ocp.DescuentoPremium(),
            new Solid.Ocp.DescuentoCorporativo(),
            new Solid.Ocp.DescuentoVip(),
            new Solid.Ocp.DescuentoBuenFin(new DateTime(2026, 11, 13), new DateTime(2026, 11, 16)),   // ← única línea nueva
        ];
        var calculadora = new Solid.Ocp.CalculadoraConDescuentos(promos);

        foreach (var cliente in MusaSeed.Clientes)
        {
            var pedido = new Musa.Entities.Pedido { Cliente = cliente, Empleado = vendedor, FechaPedido = DateTime.Now };
            pedido.AgregarLinea(MusaSeed.Producto("CER-001"), 1);      // Vasija Ceremonial $899.99

            var r = calculadora.Calcular(pedido);
            Console.WriteLine($"   {cliente.TipoCliente.NombreTipo,-12} {r.Descuento.Nombre,-22} -{r.MontoDescuento,8:C} → {r.Total,9:C}");
        }

        // Mismo carrito, pero comprado en pleno Buen Fin: gana el MAYOR descuento (no se acumulan).
        Console.WriteLine("   ── Pedido del 14-nov-2026 (Buen Fin) ──");
        foreach (var cliente in MusaSeed.Clientes)
        {
            var pedido = new Musa.Entities.Pedido { Cliente = cliente, Empleado = vendedor, FechaPedido = new DateTime(2026, 11, 14) };
            pedido.AgregarLinea(MusaSeed.Producto("CER-001"), 1);

            var r = calculadora.Calcular(pedido);
            Console.WriteLine($"   {cliente.TipoCliente.NombreTipo,-12} {r.Descuento.Nombre,-22} -{r.MontoDescuento,8:C} → {r.Total,9:C}");
        }
        Console.WriteLine();
    }

    private static void DemoLspIsp()
    {
        Console.WriteLine("══ L + I · Liskov y Segregación de interfaces ══");
        var cliente = MusaSeed.ClienteTipo("Premium");

        // ❌ Interfaz gorda: logística recorre todo llamando CalcularEnvio…
        Console.WriteLine(" ❌ Interfaz gorda:");
        List<Solid.Isp.IArticuloVendibleMal> malos = [new Solid.Isp.LaminaDigitalMal()];
        try
        {
            foreach (var a in malos)
                Console.WriteLine($"   Envío de {a.Nombre}: {a.CalcularEnvio(1):C}");
        }
        catch (NotSupportedException ex)
        {
            Console.WriteLine($"   💥 {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine("   → Viola L: el subtipo no se puede usar donde se espera la interfaz.");
        }

        // ✅ Interfaces pequeñas: UN carrito mixto, cada módulo ve solo lo que le toca.
        Console.WriteLine(" ✅ Interfaces pequeñas:");
        List<IVendible> carrito =
        [
            ArticuloArte.Desde(MusaSeed.Producto("GRAB-001")),   // Xilografía (física)
            ArticuloArte.Desde(MusaSeed.Producto("ILUS-002")),   // Lámina impresa (física)
            new Solid.Isp.LaminaDigital(),                       // digital
        ];

        // CHECKOUT (Liskov): trata a TODOS igual, sin if por tipo, y ninguno explota.
        decimal total = 0;
        foreach (var item in carrito)
            total += item.Precio;
        Console.WriteLine($"   Checkout: {carrito.Count} artículos → {total:C}");

        // LOGÍSTICA: solo recibe lo enviable. OfType<T>() filtra por tipo (LINQ).
        foreach (var e in carrito.OfType<IEnviable>())
            Console.WriteLine($"   Paquetería → {((IVendible)e).Nombre}: envío {e.CalcularEnvio(1):C}");

        // DESCARGAS: solo recibe lo descargable.
        foreach (var d in carrito.OfType<IDescargable>())
            Console.WriteLine($"   Descargas  → {d.GenerarLinkDescarga(cliente.Email)}");

        Console.WriteLine();
    }

    private static void DemoDip()
    {
        Console.WriteLine("══ D · Inversión de dependencias ══");
        var corporativo = MusaSeed.ClienteTipo("Corporativo");
        var vendedor = MusaSeed.Empleados[1];
        LineaCarrito[] carrito = [new(MusaSeed.Producto("ESC-001"), 2), new(MusaSeed.Producto("MAT-001"), 3)];

        Console.WriteLine(" ❌ Con new adentro (no hay forma de cambiar nada desde fuera):");
        new Solid.Dip.CheckoutServiceMal().Checkout(corporativo, vendedor, carrito);
        Console.WriteLine("   ⚠️ Cobró SIN el 10 % corporativo: sus promos quedaron \"quemadas\" adentro con new.");

        // COMPOSITION ROOT: el ÚNICO lugar que sabe qué implementación concreta se usa.
        var calculadora = new Solid.Ocp.CalculadoraConDescuentos(
            [new Solid.Ocp.DescuentoPremium(), new Solid.Ocp.DescuentoCorporativo(), new Solid.Ocp.DescuentoVip()]);
        var registro = new Solid.Dip.RegistroPedidosEnMemoria();      // siguiente paso: RegistroPedidosEf
        var pasarela = new Solid.Dip.PasarelaFalsa();                 // producción: PasarelaMercadoPago, etc.

        Console.WriteLine(" ✅ Producción simulada (avisa al cliente):");
        var checkout = new Solid.Dip.CheckoutService(calculadora, registro, pasarela, new Solid.Dip.NotificadorConsola());
        var pedido = checkout.Checkout(corporativo, vendedor, carrito);
        Console.WriteLine($"   Notas del pedido: {pedido.Notas}");

        Console.WriteLine(" ✅ Carga masiva (misma clase, otro notificador → cero correos):");
        var silencioso = new Solid.Dip.CheckoutService(calculadora, registro, pasarela, new Solid.Dip.NotificadorSilencioso());
        silencioso.Checkout(MusaSeed.ClienteTipo("Regular"), vendedor, [new(MusaSeed.Producto("LIB-001"), 1)]);
        Console.WriteLine($"   Pedidos en el registro: {registro.Todos.Count} · CheckoutService no cambió ni una línea.");
        Console.WriteLine();
    }
}
