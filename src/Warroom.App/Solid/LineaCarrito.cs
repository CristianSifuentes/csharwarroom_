using Warroom.Musa.Entities;

namespace Warroom.Solid;

// Lo que el cliente pone en el carrito ANTES de que exista el pedido.
// record = clase inmutable con igualdad por valor, ideal para datos de entrada.
public record LineaCarrito(Producto Producto, int Cantidad);
