using Warroom.Musa.Entities;

namespace Warroom.Solid.Srp;

// ✅ El COORDINADOR: no calcula, no imprime, no guarda. Solo orquesta el flujo:
//    armar pedido → descontar stock → calcular → guardar → imprimir.
// Su única razón para cambiar: que cambie el FLUJO del checkout.
//
// Recibe sus piezas por constructor (inyección de dependencias).
// Todavía son clases CONCRETAS → la D (Solid/Dip) las cambia por interfaces.
public class CheckoutService
{
    private readonly CalculadoraPedido _calculadora;
    private readonly ImpresoraTicket _impresora;
    private readonly RegistroPedidos _registro;

    public CheckoutService(CalculadoraPedido calculadora, ImpresoraTicket impresora, RegistroPedidos registro)
    {
        _calculadora = calculadora;
        _impresora = impresora;
        _registro = registro;
    }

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
            linea.Producto.DescontarStock(linea.Cantidad);   // regla de bodega: vive en Producto
            pedido.AgregarLinea(linea.Producto, linea.Cantidad);
        }

        pedido.Total = _calculadora.Calcular(pedido);
        _registro.Guardar(pedido);
        _impresora.Imprimir(pedido);
        return pedido;
    }
}
