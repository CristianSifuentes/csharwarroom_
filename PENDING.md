# Pendientes por tema

Lo que falta en cada tema de [INTERVIEW.md](INTERVIEW.md). Se actualiza después de cada revisión.

- `- [ ]` pendiente · `- [x]` hecho
- 🔴 bug (el código hace algo incorrecto) · 🟡 mejora o concepto · 🟢 estilo
- Cuando un tema quede en cero pendientes, palomea **Implementado** en la tabla "Mi progreso" de INTERVIEW.md.

**Última revisión:** 2026-12-16 · rama `features/oop` · commit `215498f` + cambios locales en `Car.cs`, `Vehicle.cs` y `Program.cs`

---

## Resumen

| # | Tema | Rama | Estado | Pendientes |
|---|---|---|:---:|:---:|
| 1 | OOP en C# | `features/oop` | 🟡 en curso (8/10) | 8 |
| 2 | Interface vs Abstract Class | `features/oop` (mismo código) | 🟡 parcial | 2 |
| 20 | Virtual vs Override | `features/oop` | 🟡 parcial | 2 |
| 5 | SOLID (Liskov) | `features/oop` | 🔴 violación detectada | 1 |
| 3–4, 6–19, 21–43 | Resto de C# / .NET | — | ⬜ sin empezar | — |
| W1–W11 | Web API | Northwind | ⬜ sin empezar | — |

---

## 1 · OOP en C# — `features/oop`

### Bugs 🔴
- [ ] **Bug 3, `Modelo` duplicado** (`Oop/Car.cs`, líneas 7–8). `Car` oculta el `Modelo` de `Vehicle` con un `set` público, lo que dispara el warning **CS0108** y rompe el encapsulamiento.
  - **Qué hacer:** borrar las dos líneas. No agregar `new`.
  - **Verificación:** la build sale sin warnings y `car.Modelo = "x"` ya no compila.
- [x] **Bug A, pattern matching sobre la lista**: resuelto. Ahora se usa `o is Iinsurable a` y solo el carro entra al `if`.
  - [ ] **Detalle pendiente:** `Console.WriteLine("texto patter matching: ", a.CostoSeguro())` no tiene el marcador `{0}`, así que el valor se descarta. Agregar `{0}` o usar `$"...{a.CostoSeguro()}"`.
  - [ ] Borrar la línea temporal de diagnóstico (`vechicle es: ... | o es: ...`).
- [ ] **Bug B, sobrecarga `abstract` que rompe Liskov** (`Oop/Vehicle.cs` línea 5 y `Oop/Moto.cs` líneas 18–21). La sobrecarga obliga a `Moto` a lanzar `NotImplementedException`.
  - **Qué hacer:**
    1. quitar el `abstract` de la sobrecarga en `Vehicle`;
    2. quitar el método de `Moto`;
    3. en `Car`, dejarlo sin `override`, como sobrecarga pura.
  - **Alternativa:** hacerlo `virtual` en `Vehicle` con un comportamiento por defecto.
- [ ] **Bug C, descuento invertido** (`Oop/Car.cs`, línea 21). `precioNormal * 0.20m` cobra el 20 % en lugar de descontarlo. *(El `;;` ya se corrigió ✅.)*
  - **Verificación:** 10 días con descuento debe dar 4000, no 1000.

### Mejoras 🟡
- [ ] **`Describir()` sin el modelo** (`Car.cs` y `Moto.cs`). Ahora dice "Este es un carro" y se perdió "Sentra".
  - **Qué hacer:** combinar tu texto con `base.Describir()` mediante interpolación, para **extender** en lugar de reemplazar.
- [ ] **Excepción genérica** (`Vehicle.cs`, línea 18). Cambiar `throw new Exception(...)` por `ArgumentOutOfRangeException`. Ver la pregunta 10.
- [ ] **`else` sobrante** (`Vehicle.cs`, línea 19). Después de un `throw` no hace falta (guard clause). Usar `_kilometraje += km;`.
- [ ] **Validación del constructor** (`Vehicle.cs`, líneas 15–17). Ya usa `IsNullOrWhiteSpace` ✅, pero lanza `ArgumentOutOfRangeException("error")`. Hay dos problemas:
  - **Excepción equivocada:** un modelo vacío es *inválido*, no está *fuera de rango*. Corresponde `ArgumentException`.
  - **Parámetro equivocado:** en `ArgumentOutOfRangeException`, el primer parámetro es el **nombre del parámetro**, no el mensaje.
  - **Forma moderna:** `ArgumentException.ThrowIfNullOrWhiteSpace(modelo);` (y en `Recorrer`, `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(km);`).
- [ ] **Probar `Recorrer`** en `Program.cs`: `vehicles[0].Recorrer(120);` y luego imprimir `Kilometraje`.

### Estilo 🟢
- [ ] Renombrar `CacularTarifa` → **`CalcularTarifa`** (con F2, en los 3 archivos).
- [ ] Renombrar `Iinsurable` → **`IInsurable`** (convención `I` + PascalCase).
- [ ] Cambiar el número mágico `403 * 500m` en `CostoSeguro()` por una constante con nombre o una fórmula con sentido.
- [ ] Cambiar la salida del `foreach` a interpolación: `$"{o.Describir()} → {o.CalcularTarifa(10):C}"`.
- [ ] Elegir **un** idioma para los nombres: hoy se mezclan `Vehicle` / `Car` con `Moto` / `Describir`.
- [ ] Commit con un mensaje descriptivo, por ejemplo `"OOP: fix hiding, Liskov-safe overload, pattern matching"`.

### Ya hecho ✅
- [x] Rama `features/oop` creada desde `develop`.
- [x] Carpeta `Oop/` + `Vehicle` abstracta + `Car` y `Moto` heredan con `: base(modelo)`.
- [x] `Modelo` con `private set` y asignado en el constructor.
- [x] Campo privado `_kilometraje` + propiedad de solo lectura + `Recorrer` suma.
- [x] `List<Vehicle>` polimórfica: el mismo `CacularTarifa(10)` da 5000 o 3000.
- [x] La interfaz `Iinsurable` la implementa solo `Car`.
- [x] Probaste que `new Vehicle()` no compila (código comentado en `Program.cs`).
- [x] Diagnóstico con `GetType()`: `vehicles` siempre es `List`1`, y `o` es `Car` o `Moto` según la vuelta.
- [x] Pattern matching `o is Iinsurable a` aplicado al elemento (bug A).

### Salida esperada al terminar
```
Carro Sentra → 5,000 | con descuento: 4,000
  Seguro: ...
Moto Italika → 3,000
```

---

## 2 · Interface vs Abstract Class — `features/oop`
El código de OOP ya sirve como ejemplo.
- [ ] Al terminar el bug B, explicar en voz alta: **`abstract` obliga** a implementar; **`virtual` ofrece** un comportamiento por defecto.
- [ ] Agregar una segunda interfaz (por ejemplo `IElectric`) a `Car`, para demostrar que una clase **hereda de una sola base pero implementa varias interfaces**.

## 5 · SOLID — `features/oop`
- [ ] **L (Liskov):** se resuelve con el bug B. Explicar por qué `NotImplementedException` en una clase hija rompe el contrato de la base.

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
