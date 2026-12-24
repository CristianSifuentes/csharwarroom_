# Pendientes por tema

Lo que falta en cada tema de [INTERVIEW.md](INTERVIEW.md). Se actualiza después de cada revisión.

- `- [ ]` pendiente · `- [x]` hecho
- 🔴 bug (el código hace algo incorrecto) · 🟡 mejora o concepto · 🟢 estilo
- Cuando un tema quede en cero pendientes, palomea **Implementado** en la tabla "Mi progreso" de INTERVIEW.md.

**Última revisión:** 2026-12-16 · rama `features/oop` · commit `b63807f` + correcciones didácticas locales (OOP completo)

---

## Resumen

| # | Tema | Rama | Estado | Pendientes |
|---|---|---|:---:|:---:|
| 1 | OOP en C# | `features/oop` | ✅ completo (falta commit) | 0 |
| 2 | Interface vs Abstract Class | `features/oop` (mismo código) | 🟡 parcial | 2 |
| 20 | Virtual vs Override | `features/oop` | 🟡 parcial | 2 |
| 5 | SOLID (Liskov) | `features/oop` | 🟡 Liskov corregido; falta explicarlo | 1 |
| 3–4, 6–19, 21–43 | Resto de C# / .NET | — | ⬜ sin empezar | — |
| W1–W11 | Web API | Northwind | ⬜ sin empezar | — |

---

## 1 · OOP en C# — `features/oop` ✅ COMPLETO (sin commit)

> Los bugs y mejoras se corrigieron el 2026-12-16 con fines didácticos. Cada corrección quedó marcada en el código con un comentario `[BUG X corregido]` que explica el antes y el después.
> **Te toca:** leer los comentarios, ejecutar `dotnet run` y hacer el commit.

### Bugs 🔴 → todos resueltos
- [x] **Bug 3, `Modelo` duplicado** (`Car.cs`): se borraron `Id` y `Modelo`. Ya no aparece el warning CS0108 y `car.Modelo = "x"` ya no compila.
- [x] **Bug A, pattern matching** (`Program.cs`): `o is IInsurable asegurable` + interpolación `$"...{asegurable.CostoSeguro():N0}"`. Se borró la línea temporal del `GetType()`.
- [x] **Bug B, Liskov** (`Vehicle.cs`, `Moto.cs`, `Car.cs`): la sobrecarga con descuento ya no es `abstract`. Vive **solo en `Car`**, sin `override`, y `Moto` ya no lanza `NotImplementedException`. En `Vehicle.cs` quedó comentada la alternativa `virtual`.
- [x] **Bug C, descuento** (`Car.cs`): ahora es `precio * (1 - 0.20m)`. 10 días con descuento dan 4,000.

### Mejoras 🟡 → resueltas
- [x] `Describir()` **extiende** la base: `$"Carro {base.Describir()}"` y `$"Moto {base.Describir()}"`.
- [x] `Recorrer` probado en `Program.cs`: 120 + 30 = 150 km, y `Recorrer(-5)` capturado con `try/catch`.
- [x] Helpers de .NET 8+: `ThrowIfNullOrWhiteSpace` y `ThrowIfNegativeOrZero` (commit `b63807f`).

### Estilo 🟢
- [x] `CacularTarifa` → `CalcularTarifa`.
- [x] `Iinsurable` → `IInsurable`, con el archivo renombrado mediante `git mv`.
- [x] Números mágicos → constantes con nombre (`TarifaPorDia`, `PorcentajeDescuento`, `ValorAsegurado`, `TasaSeguro`).
- [x] Salida con interpolación y formato `:N0`.
- [ ] *(Opcional)* Elegir un solo idioma para los nombres (`Vehicle` / `Car` frente a `Moto` / `Describir`).
- [ ] **Commit**, por ejemplo: `git add -A src && git commit -m "OOP: fix hiding (CS0108), Liskov-safe overload, pattern matching, base.Describir"`.

### Salida actual (verificada)
```
Carro Sentra → tarifa 10 días: 5,000
   Seguro: 10,000
   Con 20 % de descuento: 4,000
Moto Italika → tarifa 10 días: 3,000
Carro Sentra recorrió 150 km
Error esperado → ArgumentOutOfRangeException: km = -5
```
Build: **0 advertencias**.

### Para repasar antes del examen (los 4 pilares en tu código)
| Pilar | Dónde verlo |
|---|---|
| Encapsulamiento | `Modelo { get; private set; }`, `_kilometraje` + `Recorrer()` que valida |
| Abstracción | `abstract class Vehicle`, `abstract CalcularTarifa`, `interface IInsurable` |
| Herencia | `Car : Vehicle`, `Moto : Vehicle`, `: base(modelo)`, `base.Describir()` |
| Polimorfismo | En ejecución: `override` en el `foreach` de `List<Vehicle>`. En compilación: la sobrecarga `CalcularTarifa(dias, conDescuento)` |

---

## 2 · Interface vs Abstract Class — `features/oop`
El código de OOP ya sirve como ejemplo.
- [ ] Al terminar el bug B, explicar en voz alta: **`abstract` obliga** a implementar; **`virtual` ofrece** un comportamiento por defecto.
- [ ] Agregar una segunda interfaz (por ejemplo `IElectric`) a `Car`, para demostrar que una clase **hereda de una sola base pero implementa varias interfaces**.

## 5 · SOLID — `features/oop`
- [x] **L (Liskov):** corregido en el bug B.
- [ ] Poder explicarlo en voz alta: Explicar por qué `NotImplementedException` en una clase hija rompe el contrato de la base.

## 20 · Virtual vs Override — `features/oop`
- [ ] Ejecutar el experimento de CS0108 antes de borrar la línea 8. Con `car.Modelo = "Hackeado"`, `car.Describir()` sigue diciendo "Sentra".
- [ ] Experimento: cambiar el `override` de `Describir()` en `Moto` por `new` y observar que el `foreach` de `List<Vehicle>` llama a la versión de la base. Después regresarlo a `override`.

---

## ⬜ Temas sin empezar

Cuando empieces uno, muévelo arriba con su propia sección.

| # | Tema | Dónde | Kata mínima sugerida |
|---|---|---|---|
| 3 | Tipos de clase | csharwarroom_ | Marcar `Car` como `sealed` e intentar heredar de él; una `static class` con un extension method `ToMoneda()` |
| 4 | Access modifiers | csharwarroom_ | `protected` en `Vehicle`, visible en `Car` pero no en `Program.cs` |
| 6 | Delegates vs Events | csharwarroom_ | Un `event` `KilometrajeExcedido` en `Vehicle` que se dispare desde `Recorrer` |
| 7 | Colecciones | csharwarroom_ | `Dictionary<string, Vehicle>` por placa y `HashSet` de modelos |
| 8–9 | GC y Managed/Unmanaged | teoría | Solo explicación (ver INTERVIEW.md) |
| 10 | try/catch/finally | csharwarroom_ | Capturar el `ArgumentOutOfRangeException` de `Recorrer` con `when` |
| 11 | Struct vs Enum | csharwarroom_ | Un `enum TipoVehiculo` y un `readonly struct Placa` |
| 12 | String vs StringBuilder | csharwarroom_ | Un reporte de 10 000 líneas con `+` y con `StringBuilder`, medido con `Stopwatch` |
| 13 | for vs foreach | csharwarroom_ | Quitar elementos de una lista dentro de un `foreach` (excepción) y luego con un `for` hacia atrás |
| 14 | Valor vs Referencia | csharwarroom_ | Asignar `Placa` (struct) y `Car` (clase), modificar la copia y comparar |
| 15 | ref / out / in | csharwarroom_ | `TryCrearVehiculo(string, out Vehicle?)` |
| 16 | == vs Equals | csharwarroom_ | Dos `Car("Sentra")` con `==`, y luego como `record` |
| 17 | IEnumerable vs IQueryable | Northwind | `.ToQueryString()` con y sin `AsEnumerable()` |
| 18 | throw vs throw ex | csharwarroom_ | Comparar el stack trace de los dos |
| 19 | const vs readonly | csharwarroom_ | `const` para la tarifa base, `readonly` para la fecha de alta |
| 21 | IDisposable | csharwarroom_ | Una clase `Bitacora : IDisposable` con `using` |
| 22–25 | Task, async, threading, CancellationToken | csharwarroom_ | `features/async-basics` (ver ROADMAP.md §2) |
| 26–28 | DI y lifetimes | Northwind | Un servicio que muestre su `Guid` en Transient, Scoped y Singleton |
| 29–30 | Middleware | Northwind | Middleware de tiempo por request |
| 31 | Minimal APIs | Northwind | `MapGroup("/api/v2/paises")` |
| 32 | Manejo global de excepciones | Northwind | Un `IExceptionHandler` propio |
| 33 | Filters | Northwind | Un `ActionFilter` que loguee los argumentos |
| 34 | Framework vs .NET | teoría | — |
| 35 | EF vs Dapper | Northwind | Un endpoint con Dapper usando el SQL del ejercicio 8 |
| 36–38 | LINQ, Single y First | Northwind | Sección "TU TURNO" de `ConsultasRepository` |
| 39–40 | appsettings y Program.cs | Northwind | Options pattern `MusaOptions` |
| 41 | Boxing | csharwarroom_ | `ArrayList` frente a `List<int>` |
| 42 | IActionResult vs ActionResult | Northwind | Comparar el schema que muestra Swagger con cada uno |
| 43 | ViewBag / ViewData / TempData | teoría | `n/a` (solo MVC con vistas) |
| W1–W4 | REST, verbos, PUT/PATCH, códigos | Northwind | Un endpoint PATCH en Productos |
| W5–W7 | JWT y refresh token | Northwind | `/login` + `[Authorize]` en POST/PUT/DELETE |
| W8 | Rate limiting | Northwind | 10 requests por minuto en `/api/Consultas` |
| W9–W11 | Seguridad, versionado, AuthN/AuthZ | Northwind | `Asp.Versioning` + policies |
