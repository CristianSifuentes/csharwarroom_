using Warroom.Musa.Entities;
using Warroom.Solid.Ocp;

namespace Warroom.Solid.Dip;

// ✅ DIP: el checkout depende de ABSTRACCIONES (interfaces) que recibe por constructor.
//    Quién es cada una se decide AFUERA, en el composition root (Program / SolidDemo / DI container).
//
// PRIMARY CONSTRUCTOR (C# 12): los parámetros (registro, pasarela…) viven en toda la clase;
// equivale a declarar los campos private readonly + asignarlos en el constructor.
//
// Nota de arquitecto: CalculadoraConDescuentos se recibe CONCRETA a propósito.
// DIP importa sobre todo en lo VOLÁTIL o EXTERNO (BD, pagos, correo). La calculadora es lógica
// de negocio propia y ya es extensible por OCP; una interfaz extra aquí sería ceremonia.
public class CheckoutService(
    CalculadoraConDescuentos calculadora,
    IRegistroPedidos registro,
    IPasarelaPago pasarela,
    INotificador notificador)
{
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

        var calculo = calculadora.Calcular(pedido);
        pedido.Total = calculo.Total;
        pedido.Notas = calculo.Descuento.Porcentaje > 0 ? $"Descuento aplicado: {calculo.Descuento.Nombre}" : null;

        string referencia = pasarela.Cobrar(cliente, pedido.Total);
        registro.Guardar(pedido);
        notificador.PedidoConfirmado(pedido, referencia);
        return pedido;
    }
}
