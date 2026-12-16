# War Room · Preguntas de entrevista C# / .NET / Web API

Guía para responder en voz alta. Cada pregunta trae:
- **Respuesta corta**: lo que dirías en 20–30 segundos.
- **Para nivel senior** (cuando aplica): el matiz que te diferencia.
- **Ejemplo o referencia**: código mínimo o dónde lo practicaste (este repo, Northwind o el prototipo celular).

Complementa a [ROADMAP.md](ROADMAP.md).

**Técnica para estudiarla:** tapa la respuesta, contesta en voz alta y luego compara. Marca tu avance en la tabla [Mi progreso](#-mi-progreso).

---

## Índice

**Parte 1 · C# y .NET (43)**

| | | |
|---|---|---|
| [1 OOP](#1-oop-en-c) | [16 == vs Equals](#16--vs-equals) | [31 Minimal APIs](#31-minimal-apis) |
| [2 Interface vs Abstract](#2-interface-vs-abstract-class) | [17 IEnumerable vs IQueryable](#17-ienumerable-vs-iqueryable) | [32 Excepciones globales](#32-global-exception-handling) |
| [3 Tipos de clase](#3-tipos-de-clase-normal-static-sealed-partial) | [18 throw vs throw ex](#18-throw-vs-throw-ex) | [33 Filters](#33-filters-en-aspnet-core-mvc) |
| [4 Access modifiers](#4-access-modifiers) | [19 const vs readonly](#19-const-vs-readonly) | [34 Framework vs .NET](#34-net-framework-vs-net-core--net-moderno) |
| [5 SOLID](#5-solid) | [20 virtual vs override](#20-virtual-vs-override) | [35 EF vs Dapper](#35-entity-framework-vs-dapper) |
| [6 Delegates vs Events](#6-delegates-vs-events) | [21 IDisposable](#21-idisposable-y-using) | [36 LINQ](#36-qué-es-linq) |
| [7 Colecciones](#7-colecciones-array-list-dictionary-hashset) | [22 Task vs Thread](#22-task-vs-thread) | [37 Single](#37-single-vs-singleordefault) |
| [8 GC](#8-garbage-collection) | [23 async/await](#23-async-y-await) | [38 First](#38-first-vs-firstordefault) |
| [9 Managed vs Unmanaged](#9-managed-vs-unmanaged-code) | [24 Multithreading](#24-multithreading) | [39 appsettings](#39-appsettingsjson) |
| [10 try/catch/finally](#10-try-catch-finally) | [25 CancellationToken](#25-cancellationtoken) | [40 Program.cs](#40-propósito-de-programcs) |
| [11 Struct vs Enum](#11-struct-vs-enum) | [26 DI](#26-dependency-injection) | [41 Boxing](#41-boxing-vs-unboxing) |
| [12 String vs StringBuilder](#12-string-vs-stringbuilder) | [27 Formas de DI](#27-formas-de-implementar-di) | [42 IActionResult](#42-iactionresult-vs-actionresultt) |
| [13 for vs foreach](#13-for-vs-foreach) | [28 Lifetimes](#28-lifetimes-transient-scoped-singleton) | [43 ViewBag/ViewData/TempData](#43-viewbag-vs-viewdata-vs-tempdata) |
| [14 Valor vs Referencia](#14-value-types-vs-reference-types) | [29 Middleware](#29-qué-es-middleware) | |
| [15 ref/out/in](#15-ref-vs-out-vs-in) | [30 Middleware propio](#30-custom-middleware-y-requestdelegate) | |

**Parte 2 · Web API (11)**

[W1 REST](#w1-qué-es-una-api-rest) · [W2 Métodos HTTP](#w2-métodos-http) · [W3 PUT vs PATCH](#w3-put-vs-patch) · [W4 Status codes](#w4-códigos-de-estado-http) · [W5 JWT](#w5-autenticación-jwt-e-implementación) · [W6 Partes del JWT](#w6-las-tres-partes-de-un-jwt) · [W7 Refresh token](#w7-refresh-token) · [W8 Rate limiting](#w8-rate-limiting) · [W9 Asegurar una API](#w9-cómo-asegurar-una-web-api) · [W10 Versionado](#w10-versionado-de-api) · [W11 AuthN vs AuthZ](#w11-authentication-vs-authorization)

---

## ✅ Mi progreso

Cambia `[ ]` por `[x]` en cada columna:
- **Entendido**: puedo explicarlo en voz alta, sin mirar, en unos 30 segundos.
- **Implementado**: lo escribí en código (una kata en `features/<tema>`, Northwind o el prototipo). Anota el archivo o la rama en **Dónde / notas**.

Si un concepto no aplica a tu stack (por ejemplo, el 43 es solo para MVC con vistas), escribe `n/a` en Implementado.

### Parte 1 · C# y .NET (43)
| # | Concepto | Entendido | Implementado | Dónde / notas |
|---|---|:---:|:---:|---|
| 1 | [OOP en C#](#1-oop-en-c) | [ ] | [ ] | |
| 2 | [Interface vs Abstract Class](#2-interface-vs-abstract-class) | [ ] | [ ] | |
| 3 | [Tipos de clase: Normal, Static, Sealed, Partial](#3-tipos-de-clase-normal-static-sealed-partial) | [ ] | [ ] | |
| 4 | [Access Modifiers](#4-access-modifiers) | [ ] | [ ] | |
| 5 | [SOLID](#5-solid) | [ ] | [ ] | |
| 6 | [Delegates vs Events](#6-delegates-vs-events) | [ ] | [ ] | |
| 7 | [Colecciones: Array, List, Dictionary, HashSet](#7-colecciones-array-list-dictionary-hashset) | [ ] | [ ] | |
| 8 | [Garbage Collection](#8-garbage-collection) | [ ] | [ ] | |
| 9 | [Managed vs Unmanaged Code](#9-managed-vs-unmanaged-code) | [ ] | [ ] | |
| 10 | [Try, Catch, Finally](#10-try-catch-finally) | [ ] | [ ] | |
| 11 | [Struct vs Enum](#11-struct-vs-enum) | [ ] | [ ] | |
| 12 | [String vs StringBuilder](#12-string-vs-stringbuilder) | [ ] | [ ] | |
| 13 | [For vs Foreach](#13-for-vs-foreach) | [ ] | [ ] | |
| 14 | [Value Types vs Reference Types](#14-value-types-vs-reference-types) | [ ] | [ ] | |
| 15 | [Ref vs Out vs In](#15-ref-vs-out-vs-in) | [ ] | [ ] | |
| 16 | [== vs Equals()](#16--vs-equals) | [ ] | [ ] | |
| 17 | [IEnumerable vs IQueryable](#17-ienumerable-vs-iqueryable) | [ ] | [ ] | |
| 18 | [Throw vs Throw ex](#18-throw-vs-throw-ex) | [ ] | [ ] | |
| 19 | [Const vs Readonly](#19-const-vs-readonly) | [ ] | [ ] | |
| 20 | [Virtual vs Override](#20-virtual-vs-override) | [ ] | [ ] | |
| 21 | [IDisposable y Using](#21-idisposable-y-using) | [ ] | [ ] | |
| 22 | [Task vs Thread](#22-task-vs-thread) | [ ] | [ ] | |
| 23 | [Async y Await](#23-async-y-await) | [ ] | [ ] | |
| 24 | [Multithreading](#24-multithreading) | [ ] | [ ] | |
| 25 | [CancellationToken](#25-cancellationtoken) | [ ] | [ ] | |
| 26 | [Dependency Injection](#26-dependency-injection) | [ ] | [ ] | |
| 27 | [Formas de implementar DI](#27-formas-de-implementar-di) | [ ] | [ ] | |
| 28 | [Lifetimes: Transient, Scoped, Singleton](#28-lifetimes-transient-scoped-singleton) | [ ] | [ ] | |
| 29 | [Qué es Middleware](#29-qué-es-middleware) | [ ] | [ ] | |
| 30 | [Custom Middleware y RequestDelegate](#30-custom-middleware-y-requestdelegate) | [ ] | [ ] | |
| 31 | [Minimal APIs](#31-minimal-apis) | [ ] | [ ] | |
| 32 | [Global Exception Handling](#32-global-exception-handling) | [ ] | [ ] | |
| 33 | [Filters en ASP.NET Core MVC](#33-filters-en-aspnet-core-mvc) | [ ] | [ ] | |
| 34 | [.NET Framework vs .NET Core / .NET moderno](#34-net-framework-vs-net-core--net-moderno) | [ ] | [ ] | |
| 35 | [Entity Framework vs Dapper](#35-entity-framework-vs-dapper) | [ ] | [ ] | |
| 36 | [Qué es LINQ](#36-qué-es-linq) | [ ] | [ ] | |
| 37 | [Single vs SingleOrDefault](#37-single-vs-singleordefault) | [ ] | [ ] | |
| 38 | [First vs FirstOrDefault](#38-first-vs-firstordefault) | [ ] | [ ] | |
| 39 | [appsettings.json](#39-appsettingsjson) | [ ] | [ ] | |
| 40 | [Propósito de Program.cs](#40-propósito-de-programcs) | [ ] | [ ] | |
| 41 | [Boxing vs Unboxing](#41-boxing-vs-unboxing) | [ ] | [ ] | |
| 42 | [IActionResult vs ActionResult\<T\>](#42-iactionresult-vs-actionresultt) | [ ] | [ ] | |
| 43 | [ViewBag vs ViewData vs TempData](#43-viewbag-vs-viewdata-vs-tempdata) | [ ] | [ ] | |

### Parte 2 · Web API (11)
| # | Concepto | Entendido | Implementado | Dónde / notas |
|---|---|:---:|:---:|---|
| W1 | [Qué es una API REST](#w1-qué-es-una-api-rest) | [ ] | [ ] | |
| W2 | [Métodos HTTP](#w2-métodos-http) | [ ] | [ ] | |
| W3 | [PUT vs PATCH](#w3-put-vs-patch) | [ ] | [ ] | |
| W4 | [Códigos de estado HTTP](#w4-códigos-de-estado-http) | [ ] | [ ] | |
| W5 | [Autenticación JWT e implementación](#w5-autenticación-jwt-e-implementación) | [ ] | [ ] | |
| W6 | [Las tres partes de un JWT](#w6-las-tres-partes-de-un-jwt) | [ ] | [ ] | |
| W7 | [Refresh Token](#w7-refresh-token) | [ ] | [ ] | |
| W8 | [Rate Limiting](#w8-rate-limiting) | [ ] | [ ] | |
| W9 | [Cómo asegurar una Web API](#w9-cómo-asegurar-una-web-api) | [ ] | [ ] | |
| W10 | [Versionado de API](#w10-versionado-de-api) | [ ] | [ ] | |
| W11 | [Authentication vs Authorization](#w11-authentication-vs-authorization) | [ ] | [ ] | |

**Resumen:** Entendido \_\_ / 54 · Implementado \_\_ / 54

---

# Parte 1 · C# y .NET

## 1. OOP en C#
**Respuesta corta:** los cuatro pilares de la programación orientada a objetos son estos.
- **Encapsulamiento**: ocultar el estado y exponer comportamiento (`private set`, métodos).
- **Abstracción**: mostrar *qué* hace un objeto, no *cómo* lo hace (interfaces, clases abstractas).
- **Herencia**: reutilizar y especializar (`class Perro : Animal`).
- **Polimorfismo**: la misma llamada con distinto comportamiento.
  - En tiempo de ejecución: `virtual`/`override` e interfaces.
  - En compilación: sobrecarga de métodos.

**Para nivel senior:** prefiere la **composición sobre la herencia**, porque la herencia acopla fuerte.

**Referencia:** en el prototipo celular, `Pedido` encapsula su estado. No tiene setters públicos y solo cambia mediante métodos como `Pedido.Crear(...)`, que devuelven un `Result`.

## 2. Interface vs Abstract Class
| | Interface | Abstract class |
|---|---|---|
| Herencia múltiple | ✅ una clase implementa varias | ❌ una sola base |
| Estado (campos) | ❌ | ✅ |
| Constructores | ❌ | ✅ |
| Implementación | Desde C# 8: métodos *default* y `static abstract` | Sí, completa o parcial |
| Significado | "puede hacer" (*can-do*, un contrato) | "es un" (*is-a*, una base común) |

**Cuándo usar cada una:** interface para contratos entre capas, como `IRepository<T>` en Northwind. Abstract class para compartir código entre hermanos, como `CrudService<TEntity,TDto,TGuardar>` en Northwind, que implementa el CRUD y deja `ToDto`/`ToEntity` abstractos (patrón Template Method).

## 3. Tipos de clase: Normal, Static, Sealed, Partial
- **Normal**: se instancia y se hereda.
- **static**: no se instancia, todos sus miembros son estáticos y está sellada implícitamente. Es donde viven los *extension methods*. Ejemplo: `DependencyInjection` en Northwind.
- **sealed**: no se puede heredar. Sirve para seguridad de diseño y además da una pequeña ventaja de rendimiento: el JIT puede quitar la llamada virtual (*devirtualizar*).
  - **Senior:** muchas guías recomiendan `sealed` por defecto.
- **partial**: una clase repartida en varios archivos y unida al compilar. Se usa con código generado (source generators, WinForms, `partial` methods y propiedades en C# 13).
- **Extras:** `abstract`, `record`, clases anidadas, `file` (visible solo en su archivo, C# 11).

## 4. Access Modifiers
| Modificador | Visible desde |
|---|---|
| `public` | Cualquier lugar |
| `private` | Solo el mismo tipo (es el default de los miembros) |
| `protected` | El tipo y sus derivados |
| `internal` | El mismo ensamblado (es el default de los tipos top-level) |
| `protected internal` | El mismo ensamblado **o** los derivados |
| `private protected` | Los derivados **dentro** del mismo ensamblado |
| `file` | El mismo archivo (solo para tipos) |

**Referencia:** en el prototipo celular, el dominio de Ventas es `internal` + `InternalsVisibleTo`. Así se protege la "membrana" de la célula.

## 5. SOLID
| Principio | Qué dice | Ejemplo en tus proyectos |
|---|---|---|
| **S**RP | Una sola razón para cambiar | `PaisService` solo mapea Pais. `EfRepository` solo persiste |
| **O**CP | Abierto a extensión, cerrado a modificación | Agregar una tabla = una clase nueva que hereda de `CrudService`, sin tocar la base |
| **L**SP | Una subclase debe poder sustituir a su base sin sorpresas | Los 9 servicios cumplen el contrato de `ICrudService` |
| **I**SP | Interfaces pequeñas y específicas | `IConsultasRepository` separado de `IRepository<T>` |
| **D**IP | Depender de abstracciones; los detalles dependen de las políticas | Application define `IRepository<T>` e Infrastructure lo implementa |

**Ejemplo clásico de violación del LSP:** `Cuadrado : Rectangulo`, donde cambiar el ancho también cambia el alto.

## 6. Delegates vs Events
- Un **delegate** es un tipo que referencia a un método; es un puntero a función con tipo seguro. Los más comunes son `Func<>`, `Action<>` y `Predicate<>`.
  - Ya lo usaste: `Func<int, T> resolver` en `StreamService`.
- Un **event** es un delegate **encapsulado**. Desde fuera solo se puede `+=` o `-=`; únicamente la clase dueña puede invocarlo o asignarlo con `=`. Es el patrón Observer.

```csharp
public class Pedido {
    public event EventHandler<int>? Creado;          // fuera: solo += / -=
    public void Crear(int id) => Creado?.Invoke(this, id);
}
```

**Para nivel senior:** un evento retiene a sus suscriptores. Si olvidas el `-=`, tienes un **memory leak**.

## 7. Colecciones: Array, List, Dictionary, HashSet
| | Tamaño | Acceso | Búsqueda | Uso |
|---|---|---|---|---|
| `T[]` | Fijo | O(1) por índice | O(n) | Datos de tamaño conocido, rendimiento |
| `List<T>` | Dinámico (duplica la capacidad al llenarse) | O(1) por índice | O(n) | Uso general, ordenado |
| `Dictionary<K,V>` | Dinámico | O(1) por clave | O(1) | Búsqueda por clave |
| `HashSet<T>` | Dinámico | — | O(1) `Contains` | Unicidad, operaciones de conjuntos |

**Para nivel senior:** `Dictionary` y `HashSet` dependen de un buen `GetHashCode`/`Equals`.
- Si das una capacidad inicial (`new List<T>(1000)`), evitas realocar memoria.
- `FrozenDictionary` sirve para lecturas intensivas.
- `ConcurrentDictionary` sirve cuando hay varios hilos.

## 8. Garbage Collection
**Respuesta corta:** el Garbage Collector (GC) libera automáticamente la memoria del **heap administrado** de los objetos que ya no tienen referencias vivas (*roots*: variables locales, campos estáticos, registros).

**Para nivel senior:**
- **Es generacional.** Gen0 son objetos jóvenes y se recolecta seguido y barato; Gen1 es un buffer; Gen2 son objetos longevos y su recolección es costosa. La premisa: "la mayoría de los objetos muere joven".
- **Los objetos de 85 000 bytes o más** van al LOH (Large Object Heap), que se recolecta junto con Gen2 y no se compacta por defecto.
- **Fases:** mark (marcar lo vivo), sweep y compact (compactar y mover objetos).
- **Modos:** Workstation o Server, y concurrente/background.
- **No llames a `GC.Collect()`.** Para recursos no administrados usa `IDisposable` (#21).

## 9. Managed vs Unmanaged Code
- **Managed:** corre bajo el CLR. Tiene GC, verificación de tipos, manejo de excepciones y seguridad. Es todo tu C#.
- **Unmanaged:** corre directo sobre el sistema operativo (C/C++, APIs de Win32) y tú liberas la memoria.
- **El puente:** P/Invoke (`[LibraryImport]`) y COM.
- **Recursos no administrados** (handles de archivos, sockets, conexiones) se liberan con `IDisposable` y `SafeHandle`.
- **`unsafe`** permite punteros dentro del código managed.

## 10. Try, Catch, Finally
- `try`: el código que puede fallar.
- `catch`: maneja la excepción. Va de **lo más específico a lo más general**, y admite filtros con `when`.
- `finally`: se ejecuta **siempre**, haya o no excepción. Sirve para liberar recursos. `using` es azúcar sintáctico de `try/finally`.

```csharp
try { await repo.SaveAsync(); }
catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
{ return Conflict(); }            // violación de FK
finally { _logger.LogInformation("fin"); }
```

**Para nivel senior:**
- No uses excepciones para el flujo normal; para eso está el patrón Result.
- Captura solo lo que puedes manejar.
- **Referencia:** `EfRepository.SaveAsync` en Northwind captura `DbUpdateException` y devuelve un resultado de fallo que la API traduce a 409.

## 11. Struct vs Enum
No son alternativas entre sí; es una comparación un poco tramposa. Ambos son **tipos valor**.
- **`struct`:** un tipo valor con campos, métodos y constructores. Es para datos pequeños e inmutables, como `DateOnly`, `decimal` o un `Precio`. Se copia al asignarlo.
- **`enum`:** un conjunto de **constantes con nombre** sobre un entero (`int` por defecto).
  - Con `[Flags]` permite combinaciones bit a bit.
  - Ejemplo: `EstadoOperacion` en Northwind (Ok, NoEncontrado, Conflicto).
- **Trampa del enum:** acepta cualquier entero, por ejemplo `(Estado)99`. Valídalo con `Enum.IsDefined`.

## 12. String vs StringBuilder
- **`string` es inmutable.** Cada `+` crea un string nuevo, así que concatenar en un bucle es O(n²) en copias y genera basura para el GC.
- **`StringBuilder`** usa un buffer mutable. Es para muchas concatenaciones en bucle.
- **No hace falta StringBuilder** para unas pocas concatenaciones o para interpolación simple: el compilador ya optimiza `$"..."` con `DefaultInterpolatedStringHandler`.
- **Extras:** `string.Join` y `string.Concat`. La inmutabilidad de string además permite el *interning* (cadenas repetidas compartidas) y lo hace thread-safe.

## 13. For vs Foreach
- **`for`:** trabaja con índice. Puedes modificar elementos por posición, recorrer hacia atrás o saltar.
- **`foreach`:** funciona sobre cualquier `IEnumerable` y es más legible.
  - No puedes modificar la colección mientras la recorres: lanza `InvalidOperationException`.
  - La variable del bucle es de solo lectura.
- **Para nivel senior:**
  - Sobre arrays y `Span` el JIT genera prácticamente el mismo código para los dos.
  - Sobre `List<T>`, `foreach` usa un enumerador struct, sin asignaciones de memoria.
  - Con `yield`, el `foreach` es lo que dispara la ejecución perezosa (tu kata de `LazyNumberGenerator`).
  - Desde C# 5, `foreach` crea una variable nueva en cada iteración para los closures; `for` no.

## 14. Value Types vs Reference Types
| | Valor | Referencia |
|---|---|---|
| Ejemplos | `int`, `bool`, `decimal`, `DateOnly`, `struct`, `enum` | `class`, `string`, `array`, `delegate`, `record` |
| La variable contiene | El dato | Una referencia al objeto en el heap |
| Asignar | Copia el dato | Copia la referencia (ambas variables apuntan al mismo objeto) |
| Valor por defecto | `0`, `false`… | `null` |

**Para nivel senior:** decir "valor = stack, referencia = heap" es una simplificación. Un `int` que es campo de una clase vive en el heap, y un tipo valor capturado por una lambda también. La diferencia real es la **semántica de copia**.

## 15. Ref vs Out vs In
| | ¿Inicializar antes de pasarlo? | ¿El método debe asignarlo? | ¿El método puede modificarlo? |
|---|---|---|---|
| `ref` | ✅ sí | No | ✅ sí |
| `out` | No | ✅ sí, antes de retornar | ✅ sí |
| `in` | ✅ sí | No | ❌ solo lectura |

```csharp
int.TryParse("42", out var n);          // out: patrón Try
void Swap(ref int a, ref int b) { (a, b) = (b, a); }
double Dist(in Vector3 v) => v.Length(); // in: struct grande sin copia
```

## 16. == vs Equals()
- **`==`:** en tipos referencia compara **la referencia** por defecto, salvo que el tipo sobrecargue el operador. `string` y `record` lo sobrecargan. En tipos valor compara valores.
- **`Equals()`:** es virtual; cada tipo puede redefinirlo para comparar por valor.
- **Trampa:** `object a = "hola"; object b = new string("hola"); a == b` da `false`, porque usa el `==` de `object` (comparación de referencia). En cambio `a.Equals(b)` da `true`.
- **Regla:** si sobrescribes `Equals`, sobrescribe también `GetHashCode` (#7). Los `record` hacen las dos cosas automáticamente.

## 17. IEnumerable vs IQueryable
| | `IEnumerable<T>` | `IQueryable<T>` |
|---|---|---|
| Dónde se ejecuta | En memoria (LINQ to Objects) | En el proveedor (SQL Server, vía EF Core) |
| Recibe | `Func<T,bool>` (código compilado) | `Expression<Func<T,bool>>` (un árbol que se traduce a SQL) |
| Filtro `Where` | Trae **todo** y filtra en C# | Se convierte en `WHERE` en SQL |

```csharp
_context.Productos.Where(p => p.Precio > 500)               // IQueryable → WHERE en SQL ✅
_context.Productos.AsEnumerable().Where(p => p.Precio > 500) // trae las 39 filas y filtra en memoria ❌
```

**Referencia:** en `ConsultasRepository` de Northwind, todo se queda en `IQueryable` hasta `ToListAsync`. Usa `.ToQueryString()` para ver el SQL generado.

## 18. Throw vs Throw ex
- **`throw;`** relanza la excepción **conservando el stack trace original**. ✅
- **`throw ex;`** **reinicia** el stack trace en esa línea. Pierdes dónde ocurrió realmente. ❌
- **Envolver la excepción:** `throw new MiExcepcion("contexto", ex);` conserva la original como `InnerException`.
- **Para nivel senior:** con `ExceptionDispatchInfo.Capture(ex).Throw()` relanzas fuera del `catch` conservando el trace.

## 19. Const vs Readonly
| | `const` | `readonly` |
|---|---|---|
| Se asigna | Al compilar | En la declaración o en el constructor |
| Tipos | Primitivos y `string` | Cualquiera |
| Es estático | Siempre, implícitamente | Solo si se declara `static readonly` |

**Para nivel senior:** el valor de un `const` se **copia dentro de los ensamblados que lo usan**. Si cambias un `const public` de una librería y no recompilas a los consumidores, siguen viendo el valor viejo. Por eso, para valores que pueden cambiar entre versiones, usa `static readonly`.

## 20. Virtual vs Override
- **`virtual`** (en la base): permite que el método se redefina.
- **`override`** (en la derivada): lo redefine. La llamada se resuelve **en tiempo de ejecución** según el tipo real del objeto (polimorfismo).
- **`abstract`:** obliga a redefinirlo, porque no tiene cuerpo.
- **`sealed override`:** corta la cadena de redefiniciones.
- **Diferencia con `new` (ocultamiento):** si la variable es del tipo base, `new` llama al método de la base; `override` llama al de la derivada.

```csharp
Animal a = new Perro();
a.Hablar();   // override → "Guau"   |   new → "..." (el método de Animal)
```

## 21. IDisposable y Using
- **`IDisposable.Dispose()`** libera de forma **determinista** los recursos no administrados: conexiones, archivos, streams.
- **`using`** garantiza que se llame a `Dispose` aunque haya una excepción. Es un `try/finally`. También existe la forma corta `using var x = ...;`, que libera al cerrar el bloque.
- **Asíncrono:** `IAsyncDisposable` + `await using`.
- **Para nivel senior:**
  - El patrón Dispose completo usa `Dispose(bool disposing)` + `GC.SuppressFinalize`.
  - Los finalizers solo hacen falta si manejas handles crudos; si no, usa `SafeHandle`.
  - **Los objetos que crea el contenedor de DI los libera el contenedor:** no les llames a `Dispose` tú.
  - **Referencia:** `using var scope = services.CreateScope();` en `ReportDatabaseAsync` de Northwind.

## 22. Task vs Thread
- **`Thread`:** un hilo del sistema operativo. Es caro (alrededor de 1 MB de stack) y lo controlas a bajo nivel.
- **`Task`:** una **promesa de trabajo**, de más alto nivel.
  - Normalmente corre en el **ThreadPool**, que reutiliza hilos.
  - Se puede componer (`WhenAll`, continuaciones), devuelve resultados, propaga excepciones y admite cancelación.
- **Clave:** una `Task` de E/S (HTTP, base de datos) **no ocupa ningún hilo** mientras espera.
- **Regla:** en código moderno usa `Task` siempre. Un `Thread` dedicado solo para casos muy especiales; para trabajo largo de CPU, `TaskCreationOptions.LongRunning`.

## 23. Async y Await
- **`async`** marca el método y permite `await` dentro. El compilador lo convierte en una **máquina de estados**.
- **`await`** cede el hilo mientras la operación no termina. Al terminar, el método continúa donde quedó. **No crea hilos.**
- **Beneficio en una API:** mientras SQL responde, el hilo atiende a otros requests. Es **escalabilidad**, no velocidad.
- **Anti-patrones:**
  - `async void` (solo es aceptable en event handlers);
  - `.Result` y `.Wait()`, que bloquean y pueden causar deadlocks;
  - no propagar el `CancellationToken`.
- **Para nivel senior:** `ConfigureAwait(false)` en librerías, `ValueTask` en rutas calientes, `IAsyncEnumerable` para streams.

## 24. Multithreading
**Respuesta corta:** ejecutar varios hilos **a la vez** para aprovechar varios núcleos (paralelismo) o no bloquear (concurrencia).

**Riesgos:** **race conditions**, deadlocks y starvation.

**Herramientas:**
- `lock` y `System.Threading.Lock` (.NET 9);
- `Interlocked`, `SemaphoreSlim` (también funciona con async);
- `Concurrent*` y `Channel<T>`;
- `Parallel.For` y `Parallel.ForEachAsync`, PLINQ.

**Para nivel senior:**
- **Concurrencia ≠ paralelismo.** async/await es concurrencia sin hilos extra.
- **Para trabajo de CPU** usa `Parallel` o `Task.Run`. **Para E/S** usa async.
- **Referencia:** tu `BusEnMemoria` del prototipo celular usa `Channel` como productor-consumidor.

## 25. CancellationToken
- **Qué es:** un mecanismo **cooperativo** para cancelar operaciones. Lo emite un `CancellationTokenSource` (con `Cancel()` o `CancelAfter(TimeSpan)`).
- **Cómo se respeta:** el código lo comprueba (`token.ThrowIfCancellationRequested()`) o lo pasa a las APIs async. EF Core, `HttpClient` y `Task.Delay` lo aceptan.
- **En ASP.NET Core:** si el cliente cierra la conexión, `HttpContext.RequestAborted` se cancela. Basta con agregar un parámetro `CancellationToken` en la acción y propagarlo hasta EF.
- **Referencia:** todos los métodos de `ConsultasRepository` en Northwind reciben `cancellationToken`.

## 26. Dependency Injection
**Respuesta corta:** una clase **recibe** sus dependencias desde fuera, normalmente por el constructor, en lugar de crearlas con `new`. Es la implementación práctica de la D de SOLID (inversión de control).

**Beneficios:** bajo acoplamiento, testabilidad (inyectas mocks) y configuración centralizada.

**En .NET:** el contenedor viene incluido (`IServiceCollection` / `IServiceProvider`).

**Referencia:** `AddApplication()` y `AddInfrastructure()` en Northwind. `ProductosController` pide un `ICrudService<...>` y nunca sabe que detrás hay un `EfRepository` con SQL Server.

## 27. Formas de implementar DI
1. **Constructor injection** ✅. Es la más común; las dependencias son obligatorias y explícitas. Con primary constructors: `class S(IRepo repo)`.
2. **Property (setter) injection.** Para dependencias opcionales. El contenedor nativo no la soporta; Autofac sí.
3. **Method injection.** En ASP.NET Core: `[FromServices]` en una acción, parámetros de Minimal APIs, o `InvokeAsync(HttpContext, IServicio)` en un middleware.
4. **Service Locator** (`provider.GetService<T>()`). Se considera un **anti-patrón** porque esconde las dependencias. Es aceptable en la infraestructura, como en `ReportDatabaseAsync`.

**Extras:** *keyed services* (`[FromKeyedServices("x")]`) y registro de genéricos abiertos: `AddScoped(typeof(IRepository<>), typeof(EfRepository<>))`, como en Northwind.

## 28. Lifetimes: Transient, Scoped, Singleton
| Lifetime | Instancia | Uso típico |
|---|---|---|
| **Transient** | Una nueva **cada vez** que se pide | Servicios ligeros sin estado |
| **Scoped** | Una **por request** (por scope) | `DbContext`, unit of work, servicios de negocio |
| **Singleton** | Una para **toda la aplicación** | Caché, configuración, `HttpClient` handlers; debe ser thread-safe |

**Pregunta trampa, la *captive dependency*:** si un Singleton inyecta un Scoped, el Scoped queda "capturado" para siempre. Por ejemplo, un `DbContext` compartido entre hilos, lo que da errores de concurrencia y datos viejos. En Development, `ValidateScopes` lo detecta al arrancar.

**Solución:** inyectar `IServiceScopeFactory` y crear un scope, como en un `BackgroundService`.

## 29. Qué es Middleware
**Respuesta corta:** componentes encadenados que forman el **pipeline HTTP**. Cada uno puede actuar antes y después del siguiente, o cortar la cadena (*short-circuit*).

**El orden importa:**
```
ExceptionHandler → HSTS/HTTPS → StaticFiles → Routing → CORS → Authentication → Authorization → RateLimiter → Endpoints
```

**Referencia:** en Northwind, `UseExceptionHandler()` va primero para envolver todo lo demás.

## 30. Custom Middleware y RequestDelegate
**`RequestDelegate`** es `Task Invoke(HttpContext context)`: "el resto del pipeline".

```csharp
// 1) En línea
app.Use(async (ctx, next) => {
    var sw = Stopwatch.StartNew();
    await next(ctx);                                     // ← llama al siguiente
    app.Logger.LogInformation("{Ruta} {Ms} ms", ctx.Request.Path, sw.ElapsedMilliseconds);
});

// 2) Clase por convención
public class TiempoMiddleware(RequestDelegate next, ILogger<TiempoMiddleware> log) {
    public async Task InvokeAsync(HttpContext ctx) { /* antes */ await next(ctx); /* después */ }
}
app.UseMiddleware<TiempoMiddleware>();
```

- `Run` termina la cadena y `Map` ramifica por ruta.
- **Para nivel senior:** el middleware por convención es Singleton, así que los servicios Scoped se inyectan en `InvokeAsync`. La alternativa es `IMiddleware`, que se resuelve por request.

## 31. Minimal APIs
**Qué son:** endpoints definidos con lambdas en `Program.cs` (o en extensiones), sin controllers.

```csharp
var g = app.MapGroup("/api/paises").WithTags("Paises");
g.MapGet("/{id:int}", async (int id, ICrudService<PaisDto, GuardarPaisRequest> s, CancellationToken ct)
    => await s.GetByIdAsync(id, ct) is { } p ? Results.Ok(p) : Results.NotFound());
```

- **Ventajas:** menos ceremonia, mejor rendimiento, compatibles con AOT, `TypedResults`, endpoint filters.
- **Controllers:** convenciones, filtros MVC, mejor organización en APIs grandes.
- **Cuándo cada uno:** Minimal para microservicios o Vertical Slice; Controllers para APIs grandes con equipos acostumbrados a MVC. Northwind usa Controllers; el prototipo celular usa Minimal.

## 32. Global Exception Handling
- **Moderno (.NET 8+):** implementar `IExceptionHandler` + `AddProblemDetails()` + `UseExceptionHandler()`. Así se devuelven errores **RFC 7807 / 9457 ProblemDetails** consistentes y no se filtra el stack trace.

```csharp
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> log) : IExceptionHandler {
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct) {
        log.LogError(ex, "Error no controlado");
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails { Title = "Error interno", Status = 500 }, ct);
        return true;
    }
}
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
```

- **Alternativas:** un middleware con try/catch propio, o un exception filter (solo para MVC).
- **Referencia:** Northwind ya usa `AddProblemDetails` + `UseExceptionHandler`.

## 33. Filters en ASP.NET Core MVC
Lógica que corre **alrededor de las acciones** de MVC, después del routing. Orden del pipeline:

1. **Authorization filters**: se ejecutan primero y pueden cortar.
2. **Resource filters**: antes del model binding; útiles para caché.
3. **Action filters**: antes y después de la acción; ven los argumentos.
4. **Exception filters**: excepciones no manejadas de la acción.
5. **Result filters**: antes y después de ejecutar el resultado.

**Cómo se aplican:** como atributo, por controller o de forma global (`AddControllers(o => o.Filters.Add<...>())`).

**Middleware vs filter:**
- Middleware: todo request, sin contexto de MVC.
- Filter: conoce la acción, los argumentos y el `ModelState`.
- En Minimal APIs, el equivalente son los **endpoint filters**.

## 34. .NET Framework vs .NET Core / .NET moderno
| | .NET Framework 4.x | .NET (Core) 5+ → 10/11 |
|---|---|---|
| Plataformas | Solo Windows | Windows, Linux, macOS, contenedores |
| Código | Cerrado en su origen; solo mantenimiento | Open source y activo |
| Rendimiento | — | Mucho mayor (Kestrel, Span, JIT moderno) |
| Despliegue | Instalado a nivel del sistema | Side-by-side, self-contained, Native AOT |
| Web | ASP.NET (System.Web, IIS) | ASP.NET Core (Kestrel, middleware, DI nativa) |
| Ciclo de versiones | — | Anual. Las pares son LTS (3 años): .NET 8, .NET 10. Las impares, STS |

## 35. Entity Framework vs Dapper
| | EF Core | Dapper |
|---|---|---|
| Tipo | ORM completo | Micro-ORM (extensiones de `IDbConnection`) |
| SQL | Lo genera desde LINQ | Lo escribes tú |
| Change tracking, migraciones, relaciones | ✅ | ❌ |
| Rendimiento | Muy bueno (y mejor con `AsNoTracking` y proyecciones) | Máximo, casi como ADO.NET puro |
| Productividad | Alta en CRUD | Alta en reportes y consultas complejas |

**Respuesta senior:** no es una elección excluyente. EF Core para escrituras y dominio; Dapper (o `SqlQuery<T>` de EF) para lecturas complejas o reportes, al estilo CQRS. **Tu caso:** con tus SQL de SQLDeep, Dapper sería copiar y pegar la consulta; en Northwind la traduces a LINQ.

## 36. Qué es LINQ
**Respuesta corta:** Language Integrated Query. Es una sintaxis unificada para consultar **cualquier fuente** (objetos, SQL, XML) con operadores como `Where`, `Select`, `GroupBy`, `Join`, `OrderBy`.

**Dos sintaxis:**
- de métodos: `.Where(...)`;
- de consulta: `from p in ... where ... select`.

**Conceptos clave:**
- **Ejecución diferida:** la consulta no corre hasta que se enumera (`foreach`, `ToList`, `Count`). Es igual que tu `yield`.
- **`IEnumerable` vs `IQueryable`:** ver la pregunta 17.

**Referencia:** `ConsultasRepository` en Northwind, con su SQL equivalente encima de cada consulta.

## 37. Single vs SingleOrDefault
| Resultados | `Single()` | `SingleOrDefault()` |
|---|---|---|
| 0 | ❌ Excepción | `default` (null o 0) |
| 1 | ✅ El elemento | ✅ El elemento |
| Más de 1 | ❌ Excepción | ❌ Excepción |

**Úsalo cuando:** la regla de negocio dice que debe haber exactamente uno, por ejemplo buscar por una clave única. En SQL genera `TOP(2)`, para poder detectar duplicados.

**Referencia:** Northwind, ejercicio 14. `SingleAsync` lanzaba excepción con la base en memoria vacía; se corrigió a `SingleOrDefaultAsync`.

## 38. First vs FirstOrDefault
| Resultados | `First()` | `FirstOrDefault()` |
|---|---|---|
| 0 | ❌ Excepción | `default` |
| 1 o más | ✅ El primero | ✅ El primero |

**Diferencia con Single:** `First` **no valida duplicados** (genera `TOP(1)`). Siempre **ordénalo** (`OrderBy`); si no, "el primero" no es determinista.

**Para nivel senior:** desde .NET 6 existe `FirstOrDefault(valorPorDefecto)`. Para buscar por clave primaria en EF Core, `FindAsync` revisa primero el change tracker.

## 39. appsettings.json
**Qué es:** el archivo de configuración JSON de la aplicación (cadenas de conexión, logging, opciones).

**Capas:** se combina con `appsettings.{Environment}.json`, user-secrets (solo en Development), variables de entorno (`ConnectionStrings__Musa`) y argumentos de línea de comandos. **La última fuente gana.**

**Cómo se lee:**
- `IConfiguration["Seccion:Clave"]` o `GetConnectionString("Musa")`;
- mejor aún, con el **Options pattern** (`IOptions<T>`, validado con `ValidateOnStart`).

**Para nivel senior:** **nunca guardes secretos ahí.**
- **Referencia:** en Northwind la contraseña vive en user-secrets, fuera del repo.
- **En producción:** Key Vault o variables de entorno.

## 40. Propósito de Program.cs
Es el **punto de entrada**. Con top-level statements no hace falta `Main`. Tiene dos fases:
1. **Builder:** configura el host (configuración, logging, Kestrel) y **registra servicios** en DI (`builder.Services.Add...`).
2. **App:** `builder.Build()` y luego arma el **pipeline de middleware** (`app.Use...`) y **mapea los endpoints**. Al final, `app.Run()`.

**Referencia:** lo explicaste tú mismo en los comentarios del `Program.cs` de Northwind (puntos 1 al 3).

## 41. Boxing vs Unboxing
- **Boxing:** convertir un tipo valor a `object` (o a una interfaz). **Copia el valor al heap**.
- **Unboxing:** extraerlo de nuevo con un cast explícito. Debe ser al tipo exacto: un `int` en caja no se desempaqueta como `long`.

```csharp
int n = 42;  object o = n;  /* boxing */   int m = (int)o;  /* unboxing */
```

**Costo:** una asignación en el heap + trabajo extra para el GC. Pasa sin que lo veas en `ArrayList`, `string.Format("{0}", n)` en código viejo y `struct` usado como interfaz.

**Cómo evitarlo:** genéricos (`List<int>`). Por eso existen.

## 42. IActionResult vs ActionResult\<T\>
- **`IActionResult`:** la interfaz. Puedes devolver cualquier resultado (`Ok(x)`, `NotFound()`), pero **pierdes el tipo** y Swagger no sabe qué devuelve.
- **`ActionResult<T>`:** permite devolver `T` directamente **o** un resultado. Swagger infiere el schema y el código queda más limpio.

```csharp
public async Task<ActionResult<PaisDto>> Get(int id) =>
    await _s.GetByIdAsync(id) is { } p ? p : NotFound();   // conversión implícita de T
```

- **En Minimal APIs:** `Results<Ok<T>, NotFound>` con `TypedResults`.
- **Referencia:** `CrudController` en Northwind usa `ActionResult<TDto>`.

## 43. ViewBag vs ViewData vs TempData
Solo aplican a **MVC con vistas (Razor)**; no se usan en una Web API.

| | Tipo | Dura | Cast |
|---|---|---|---|
| `ViewData` | `Dictionary<string, object>` | El request actual (del controller a la vista) | Necesario |
| `ViewBag` | `dynamic`, un envoltorio sobre ViewData | El request actual | No (pero sin chequeo en compilación) |
| `TempData` | Diccionario guardado en cookie o sesión | **Hasta que se lee**, así que sobrevive a un redirect (patrón PRG) | Necesario. `Keep()` y `Peek()` lo conservan |

**Buena práctica:** usar **ViewModels fuertemente tipados** en lugar de ViewBag/ViewData.

---

# Parte 2 · Web API

## W1. Qué es una API REST
**Respuesta corta:** REST (Representational State Transfer) es un **estilo de arquitectura** sobre HTTP. Sus restricciones:
- cliente-servidor;
- **stateless** (cada request trae todo lo necesario);
- cacheable;
- interfaz uniforme (recursos identificados por URI, manipulados con verbos HTTP, con representaciones como JSON);
- sistema en capas;
- código bajo demanda (opcional).

**Para nivel senior:** el **modelo de madurez de Richardson**. Nivel 0 es RPC, nivel 1 son recursos, nivel 2 son verbos y códigos (donde está la mayoría de las APIs) y nivel 3 es HATEOAS.

**Referencia:** Northwind es nivel 2. Por ejemplo, `/api/Productos/5` es un recurso y GET/POST/PUT/DELETE son los verbos.

## W2. Métodos HTTP
| Método | Uso | ¿Seguro? | ¿Idempotente? |
|---|---|---|---|
| GET | Leer | ✅ | ✅ |
| POST | Crear o acción | ❌ | ❌ |
| PUT | Reemplazar completo | ❌ | ✅ |
| PATCH | Modificar parcial | ❌ | ❌ (puede serlo) |
| DELETE | Eliminar | ❌ | ✅ |
| HEAD | Como GET, sin cuerpo | ✅ | ✅ |
| OPTIONS | Métodos permitidos (preflight de CORS) | ✅ | ✅ |

- **Seguro:** no cambia el estado del servidor.
- **Idempotente:** repetirlo N veces deja el mismo estado que hacerlo una vez. Es la clave para poder **reintentar** sin riesgo.

## W3. PUT vs PATCH
- **PUT:** **reemplaza** el recurso completo. Los campos que no envías quedan en default o null. Es idempotente.
- **PATCH:** **modificación parcial**. Solo envías lo que cambia.
  - **JSON Merge Patch** (`{"precio": 10}`);
  - **JSON Patch** (RFC 6902): `[{"op":"replace","path":"/precio","value":10}]`. En .NET se usa con `JsonPatchDocument<T>`.
- **Referencia:** Northwind usa PUT con `GuardarProductoRequest` completo.

## W4. Códigos de estado HTTP
| Código | Significado | Cuándo |
|---|---|---|
| **200 OK** | Éxito con cuerpo | GET, PUT que devuelve el recurso |
| **201 Created** | Recurso creado | POST, con el header `Location` (`CreatedAtAction` en Northwind) |
| **204 No Content** | Éxito sin cuerpo | DELETE, PUT sin respuesta |
| **301 Moved Permanently** | Movido para siempre (el navegador lo cachea) | Cambio definitivo de URL |
| **302 Found** | Redirección temporal | Login, redirección momentánea. Variantes: 307 y 308 conservan el método |
| **400 Bad Request** | Petición mal formada o inválida | Falla la validación (DataAnnotations → `ValidationProblemDetails`) |
| **401 Unauthorized** | **No autenticado** (no sé quién eres) | Falta el token o es inválido |
| **403 Forbidden** | **Autenticado pero sin permiso** | Tu rol no alcanza |
| **404 Not Found** | No existe | `GET /api/Paises/999` |
| **405 Method Not Allowed** | Verbo no soportado en esa ruta | DELETE sobre una ruta que solo admite GET |
| **409 Conflict** | Choca con el estado actual | Clave UNIQUE duplicada, borrar con FK en uso (Northwind), concurrencia |
| **429 Too Many Requests** | Rate limit excedido | Incluye el header `Retry-After` |
| **500 Internal Server Error** | Error no controlado del servidor | Una excepción (el handler global devuelve ProblemDetails) |
| **502 Bad Gateway** | El proxy o gateway recibió una respuesta inválida del servidor de origen | nginx, YARP o un API Gateway con el backend caído |
| **503 Service Unavailable** | Temporalmente no disponible | Mantenimiento, sobrecarga, health check `unhealthy` (+ `Retry-After`) |

**Regla mnemotécnica:** 2xx es "salió bien"; 3xx, "ve a otro lado"; 4xx, "**tú** te equivocaste"; 5xx, "**yo** me equivoqué".

## W5. Autenticación JWT e implementación
**JWT (JSON Web Token)** es un token **autocontenido y firmado**. El servidor no guarda sesión (stateless); valida la **firma** en cada request.

**Flujo:**
1. `POST /login` con credenciales; el servidor las valida.
2. El servidor **emite el JWT**, firmado con su clave.
3. El cliente envía `Authorization: Bearer <token>` en cada request.
4. El middleware valida la firma, la expiración, el issuer y el audience, y construye el `ClaimsPrincipal` (`User`).

```csharp
// Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new()
    {
        ValidateIssuer = true, ValidIssuer = cfg["Jwt:Issuer"],
        ValidateAudience = true, ValidAudience = cfg["Jwt:Audience"],
        ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30),
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!)) // en user-secrets
    });
builder.Services.AddAuthorization(o => o.AddPolicy("Admin", p => p.RequireRole("Admin")));
app.UseAuthentication(); app.UseAuthorization();          // en ese orden

// Emisión
var token = new JwtSecurityToken(issuer, audience,
    claims: [new(ClaimTypes.NameIdentifier, userId), new(ClaimTypes.Role, "Admin")],
    expires: DateTime.UtcNow.AddMinutes(15),
    signingCredentials: new(key, SecurityAlgorithms.HmacSha256));
return new JwtSecurityTokenHandler().WriteToken(token);
```

**Para nivel senior:**
- En producción, delega la emisión a un **proveedor de identidad** (Entra ID, Keycloak, Auth0) con OpenID Connect. La API solo **valida** (`Authority` + `Audience`).
- Prefiere RS256 (clave asimétrica) cuando hay varias APIs.

## W6. Las tres partes de un JWT
`xxxxx.yyyyy.zzzzz`: tres partes en **Base64Url** separadas por puntos.
1. **Header:** el algoritmo y el tipo, por ejemplo `{"alg":"HS256","typ":"JWT"}`.
2. **Payload:** los **claims**.
   - Registrados: `sub`, `iss`, `aud`, `exp`, `iat`, `nbf`, `jti`.
   - Más los propios: `role`, `email`.
3. **Signature:** `HMACSHA256(base64(header) + "." + base64(payload), secreto)`. Garantiza **integridad**: si alguien altera el payload, la firma ya no coincide.

⚠️ El payload **solo está codificado, no cifrado**. Cualquiera lo lee en jwt.io, así que **nunca metas datos sensibles**. Para cifrarlo existe JWE.

## W7. Refresh Token
**El problema:** un access token de vida corta (5–15 min) limita el daño si lo roban, pero obligaría al usuario a iniciar sesión a cada rato.

**La solución:** un **refresh token** de vida larga (días), **opaco y guardado en el servidor** (base de datos, hasheado), que sirve para pedir un nuevo access token en `POST /refresh`.

**Buenas prácticas:**
- **Rotación:** cada uso emite un refresh token nuevo e invalida el anterior.
- **Detección de reuso:** si se presenta un refresh token ya usado, se revoca toda la familia de tokens.
- **Almacenamiento:** en una cookie `HttpOnly; Secure; SameSite`.
- **Revocación:** al hacer logout o cambiar la contraseña.

## W8. Rate Limiting
**Qué es:** limitar cuántos requests puede hacer un cliente en una ventana de tiempo. Protege contra abuso, fuerza bruta y DoS, y controla costos. Si se excede, devuelve **429** + `Retry-After`.

**Algoritmos** (todos incluidos en .NET 7+, `Microsoft.AspNetCore.RateLimiting`):
- **Fixed window:** N requests por minuto fijo.
- **Sliding window:** ventana móvil, más suave.
- **Token bucket:** permite ráfagas y se rellena a ritmo constante.
- **Concurrency:** N requests simultáneos como máximo.

```csharp
builder.Services.AddRateLimiter(o => {
    o.RejectionStatusCode = 429;
    o.AddFixedWindowLimiter("consultas", l => { l.PermitLimit = 10; l.Window = TimeSpan.FromMinutes(1); });
});
app.UseRateLimiter();
app.MapControllers().RequireRateLimiting("consultas");   // o [EnableRateLimiting("consultas")]
```

**Para nivel senior:** particionar el límite por usuario, IP o API key (`PartitionedRateLimiter`). Con varias instancias, el límite en memoria no se comparte: hay que hacerlo en el **gateway** o con Redis.

## W9. Cómo asegurar una Web API
Checklist por capas:
1. **Transporte:** HTTPS obligatorio + HSTS.
2. **Identidad:** autenticación con JWT u OAuth2/OIDC; autorización por **policies**, roles o claims, y por recurso ("¿este pedido es tuyo?").
3. **Entrada:**
   - validar todo (DataAnnotations o FluentValidation);
   - **DTOs** para evitar *mass assignment* (Northwind usa `Guardar*Request`, nunca la entidad);
   - límites de tamaño del request.
4. **Datos:**
   - consultas parametrizadas, porque EF ya lo hace (cuidado con `FromSqlRaw` + interpolación);
   - principio de menor privilegio en el usuario de la base de datos (**no `sa`** en producción);
   - cifrado en reposo.
5. **Secretos:** fuera del repo (user-secrets en local, Key Vault en producción). Ya lo aplicaste en Northwind.
6. **Abuso:** rate limiting, CORS restringido a orígenes conocidos, protección anti-automatización.
7. **Errores:** ProblemDetails sin stack trace en producción.
8. **Headers:** `X-Content-Type-Options`, CSP si sirve HTML.
9. **Observabilidad:** logging de eventos de seguridad (sin loguear tokens ni contraseñas), auditoría, alertas.
10. **Supply chain:** `dotnet list package --vulnerable`, Dependabot.

**Referencia:** OWASP API Security Top 10, donde **BOLA** (Broken Object Level Authorization) es el riesgo número 1.

## W10. Versionado de API
**Por qué:** para evolucionar la API sin romper a los clientes existentes.

**Estrategias:**
| Estrategia | Ejemplo | Pros y contras |
|---|---|---|
| URL path | `/api/v1/productos` | ✅ Explícito, cacheable, visible en Swagger · ❌ "ensucia" la URI |
| Query string | `/api/productos?api-version=1.0` | ✅ Fácil · ❌ fácil de olvidar |
| Header | `X-Api-Version: 1` o `api-version` | ✅ URL limpia · ❌ menos visible |
| Media type | `Accept: application/vnd.musa.v1+json` | ✅ Lo más "REST" · ❌ más complejo |

**En .NET:** el paquete `Asp.Versioning.Mvc` (o `.Http` para Minimal APIs).
```csharp
builder.Services.AddApiVersioning(o => {
    o.DefaultApiVersion = new(1, 0); o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;                       // header api-supported-versions
    o.ApiVersionReader = new UrlSegmentApiVersionReader();
});
// [ApiVersion("1.0")] [Route("api/v{version:apiVersion}/[controller]")]
```

**Para nivel senior:**
- Versiona solo los **cambios que rompen** (*breaking changes*). Agregar campos no rompe nada.
- Anuncia la deprecación con el header `Sunset` y una política de soporte (por ejemplo, N-1).

## W11. Authentication vs Authorization
| | Autenticación (AuthN) | Autorización (AuthZ) |
|---|---|---|
| Pregunta | **¿Quién eres?** | **¿Qué puedes hacer?** |
| Cuándo | Primero | Después |
| Mecanismo | Contraseña, JWT, OAuth/OIDC, MFA, certificados | Roles, claims, policies, permisos por recurso |
| Falla con | **401** Unauthorized | **403** Forbidden |
| En ASP.NET Core | `AddAuthentication` + `UseAuthentication()` | `AddAuthorization` + `UseAuthorization()` + `[Authorize(Policy="...")]` |

**Analogía:** en el aeropuerto, el pasaporte es la autenticación y el pase de abordar, que dice a qué avión subes, es la autorización.

---

## Plan de práctica sugerido
1. **Una sesión por bloque:**
   - 1–13: lenguaje;
   - 14–25: memoria y async;
   - 26–43: ASP.NET Core;
   - W1–W11: Web API.
2. **Para cada pregunta que pida código** (6, 13, 15, 22–25, 30, 32), crea una kata en `features/<tema>` (ver [ROADMAP.md](ROADMAP.md)).
3. **Las de Web API (W5, W8, W10)** se implementan en **Northwind**: JWT, rate limiting y versionado sobre las 9 tablas.
4. **Simulacro:** pídeme "entrevístame del bloque X". Te hago las preguntas sin mostrar las respuestas y luego te califico.
