using Warroom.Musa.Entities;
using Warroom.Solid.Ocp;

namespace Warroom.Solid.Dip;

// ❌ VIOLA DIP: el módulo de ALTO nivel (el checkout, la regla de negocio que genera ingresos)
// crea con "new" sus detalles de BAJO nivel (dónde guarda, con quién cobra, cómo avisa).
//
// Consecuencias de negocio:
//  - Cambiar de pasarela = editar y volver a probar el checkout completo.
//  - No puedes probarlo sin cobrar de verdad (imagina que aquí dijera new PasarelaStripe()).
//  - Abrir otro país con otra pasarela = un if por país aquí adentro.
public class CheckoutServiceMal
{
    private readonly RegistroPedidosEnMemoria _registro = new();     // ← atado a la memoria
    private readonly PasarelaFalsa _pasarela = new();                // ← atado a UNA pasarela
    private readonly NotificadorConsola _notificador = new();        // ← atado a la consola
    private readonly CalculadoraConDescuentos _calculadora = new([new DescuentoVip()]);

    public Pedido Checkout(Cliente cliente, Empleado vendedor, IEnumerable<LineaCarrito> carrito)
    {
        var pedido = new Pedido
        {
            ClienteID = cliente.ClienteID, Cliente = cliente,
            EmpleadoID = vendedor.EmpleadoID, Empleado = vendedor,
            SucursalID = vendedor.SucursalID, Sucursal = vendedor.Sucursal,
            FechaPedido = DateTime.Now
        };
        foreach (var linea in carrito)
        {
            linea.Producto.DescontarStock(linea.Cantidad);
            pedido.AgregarLinea(linea.Producto, linea.Cantidad);
        }

        pedido.Total = _calculadora.Calcular(pedido).Total;
        string referencia = _pasarela.Cobrar(cliente, pedido.Total);
        _registro.Guardar(pedido);
        _notificador.PedidoConfirmado(pedido, referencia);
        return pedido;
    }
}
