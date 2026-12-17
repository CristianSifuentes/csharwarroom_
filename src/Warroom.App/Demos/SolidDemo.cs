using Warroom.Musa.Data;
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
}
