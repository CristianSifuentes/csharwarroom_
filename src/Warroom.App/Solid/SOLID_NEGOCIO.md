# SOLID en Musa — la tienda de arte online

> **Resumen:** SOLID baja el **costo y el riesgo del cambio**. Musa lanza productos, promociones y
> proveedores nuevos rápido, sin romper el flujo que genera ingresos (el checkout).

Todo corre sobre las **9 entidades** de la base Musa (`Musa/Entities`), con datos reales copiados en
`Musa/Data/MusaSeed.cs`. Ejecuta `dotnet run --project src/Warroom.App` y verás cada demo.

## Mapa: concepto → necesidad de negocio → archivo

| Principio | Necesidad de negocio | Escenario Musa | Dónde verlo |
|---|---|---|---|
| **S** Responsabilidad única | Cada cambio del negocio toca un solo lugar; finanzas, marketing y TI no se pisan; si un cobro falla sabes dónde buscar | Checkout de un `Pedido`: calcular, imprimir ticket y guardar en piezas separadas | `Solid/Srp/PedidoServiceMal.cs` vs `CalculadoraPedido` · `ImpresoraTicket` · `RegistroPedidos` · `CheckoutService` |
| **O** Abierto/cerrado | Lanzar promos sin tocar el código que ya vende; menos **regresiones** en Buen Fin/Navidad | Descuentos por `TipoCliente` (Premium 5 %, Corporativo 10 %, VIP 15 %) y **Buen Fin 20 %** agregado sin editar nada | `Solid/Ocp/DescuentoMal.cs` vs `IDescuento` + estrategias · commit *"promo Buen Fin"* = 1 archivo nuevo |
| **L** Liskov | El catálogo crece sin miedo; no hay fallas que solo pasan con cierto tipo de producto; menos `if` | Láminas **digitales** en el mismo checkout que óleos y esculturas | `Solid/Isp/LaminaDigitalMal.cs` (💥 `NotSupportedException`) vs `LaminaDigital : IVendible` |
| **I** Segregación de interfaces | Cada socio (artista, taller, paquetería) integra solo lo suyo; nadie promete lo que no cumple | Paquetería ve solo `IEnviable`; descargas solo `IDescargable` | `Solid/Isp/IArticuloVendibleMal.cs` vs `Oop/Contratos/*` |
| **D** Inversión de dependencias | No quedar atado a un proveedor; cambiar pasarela en una línea; probar sin cobrar de verdad | `CheckoutService` recibe `IRegistroPedidos`, `IPasarelaPago`, `INotificador` | `Solid/Dip/CheckoutServiceMal.cs` vs `CheckoutService.cs` + `PasarelaFalsa` |

## ¿Qué es una regresión? (O)

Algo que **ya funcionaba deja de funcionar** por culpa de un cambio nuevo. En temporada alta pasan dos
cosas a la vez: es cuando más vende la tienda (una falla cuesta mucho por hora) y cuando más cambios
pide el negocio (promos nuevas). Con el `switch` de `DescuentoMal`, lanzar el Buen Fin = editar el
método que calcula **todos** los precios. Con OCP, el Buen Fin es una clase nueva: lo viejo no se toca,
y si la promo falla se quita de la lista sin afectar lo demás.

## Cómo se ve desde arquitectura (preparar a Musa para evolucionar)

| Hoy (esta rama) | Mañana (sin reescribir el checkout) |
|---|---|
| `RegistroPedidosEnMemoria` | `RegistroPedidosEf` → EF Core → `dbo.Pedidos` / `dbo.DetallePedidos` |
| `PasarelaFalsa` | `PasarelaMercadoPago` (AR/CL), `PasarelaStripe` (MX)… una por país |
| `NotificadorConsola` | `NotificadorCorreo`, `NotificadorWhatsApp` |
| Lista de promos armada a mano | Promos leídas de una tabla `Promociones` + DI container |
| `MusaSeed` (filas copiadas) | `MusaDbContext` leyendo las 9 tablas reales |

**Por qué `CalculadoraConDescuentos` no tiene interfaz:** DIP importa sobre todo en lo **volátil o
externo** (BD, pagos, correo). La calculadora es lógica de negocio propia y ya es extensible por OCP;
una interfaz extra ahí sería ceremonia. Saber **cuándo NO** abstraer también es nivel senior.

## OOP (base de todo lo anterior)

| Antes (vehículos) | Ahora (Musa) | Concepto |
|---|---|---|
| `abstract Vehicle` | `abstract ArticuloArte` (envuelve un `Producto`) | Abstracción, `abstract`/`virtual` |
| `Car : Vehicle, IInsurable` | `ObraOriginal : ArticuloArte, IAsegurable` | Herencia + interfaz, override + overload |
| `Moto : Vehicle` | `ArticuloEstandar : ArticuloArte` | Polimorfismo |
| `Kilometraje` + `Recorrer()` | `Producto.Stock` + `DescontarStock()` | Encapsulamiento + guard clauses .NET 8+ |
| — | `ArticuloArte.Desde(producto)` | Factory por `CategoriaID` |

## Siguientes pasos

1. **EF Core:** `MusaDbContext` con las 9 entidades → conectar a `musa-sqlserver` → `RegistroPedidosEf : IRegistroPedidos`.
2. **LINQ:** explotar la info real (ventas por categoría, top clientes, ventas por sucursal/país, ticket promedio por TipoCliente).
3. Migrar a Musa lo pendiente: `yield`/`StreamService`, `PriorityQueue` (cola de despacho por TipoCliente) y lambdas.
