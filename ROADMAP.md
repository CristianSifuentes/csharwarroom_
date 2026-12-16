# War Room · Ruta de C# y .NET a nivel Senior / Tech Lead

Mapa de estudio de este repositorio. Cada tema trae:

- **Lo que un senior debe dominar**: conceptos, no solo sintaxis.
- **Preguntas de entrevista**: si no puedes responderlas en voz alta y sin mirar, el tema no está cerrado.
- **Kata War Room**: un ejercicio mínimo en `src/Warroom.App` con su rama `features/<tema>`. Mismo flujo de siempre: rama → develop → main.
- **Ya practicado**: enlaces a lo que ya existe en este repo, en Northwind, en SQLDeep o en el prototipo celular.

Leyenda: ✅ visto · 🟡 empezado · ⬜ pendiente

---

## Índice

| # | Tema | Estado | Dónde se practica |
|---|---|---|---|
| 1 | C# Fundamentals | 🟡 | csharwarroom_ |
| 2 | C# Async & Threading | ⬜ | csharwarroom_ |
| 3 | C# Advanced & Low-Level | ⬜ | csharwarroom_ + BenchmarkDotNet |
| 4 | .NET Tooling | 🟡 | todos los repos |
| 5 | ASP.NET Core Foundation | 🟡 | Northwind |
| 6 | API Design & Architecture | 🟡 | Northwind + prototipo celular (SQLDeep/api) |
| 7 | Configuration & Reliability | 🟡 | Northwind |
| 8 | Security & Identity | ⬜ | Northwind |
| 9 | EF Core | 🟡 | Northwind (9 tablas de Musa) |
| 10 | Performance | ⬜ | csharwarroom_ + Northwind |
| 11 | Scheduling, Caching, Messaging, SignalR, Deployment | 🟡 | prototipo celular + Northwind |
| B1 | SOLID | 🟡 | todos |
| B2 | Design Patterns | 🟡 | csharwarroom_ |
| B3 | System Design | ⬜ | documentos de diseño |
| B4 | LinkedIn y GitHub | ⬜ | perfil |
| B5 | Soft Skills | ⬜ | — |
| B6 | Side Projects | 🟡 | Musa |

---

## 1 · C# Fundamentals 🟡

**Lo que un senior debe dominar**
- **Tipos valor y tipos referencia**: stack y heap (y por qué "el struct vive en el stack" es una simplificación), boxing y unboxing, `struct`, `record`, `record struct`, `class`.
- **Igualdad**: `==`, `Equals` y `GetHashCode`; la igualdad por valor de los records; `IEquatable<T>`.
- **Nulabilidad**: `string?`, `!`, `??`, `??=`, `?.`, y las anotaciones `[NotNullWhen]`.
- **Inmutabilidad**: `init`, `required`, `readonly`, expresiones `with`.
- **Genéricos**: restricciones (`where T : class, new()`, `notnull`, `unmanaged`), varianza `in`/`out` (por qué `IEnumerable<out T>` es covariante).
- **Delegados**: `Func`, `Action`, `Predicate`; lambdas y closures (la captura de variables en bucles); eventos.
- **IEnumerable e iteradores**: `yield`, ejecución diferida, enumeración múltiple; `IEnumerable`, `ICollection`, `IList` e `IReadOnlyList`.
- **LINQ**: ejecución diferida frente a inmediata (`ToList`); `IEnumerable` frente a `IQueryable`.
- **Colecciones**: `List`, `Dictionary`, `HashSet`, `Queue`, `Stack`, `PriorityQueue`, `SortedDictionary` y su complejidad Big-O.
- **Pattern matching**: switch expressions, patrones de propiedad, relacionales y de lista.
- **Excepciones**: `throw;` frente a `throw ex;`, filtros `when`, `finally`, `IDisposable` y `using`.

**Preguntas de entrevista**
1. ¿Qué imprime un `foreach` que crea lambdas capturando la variable del bucle? ¿Y con un `for`?
2. ¿Por qué `IEnumerable<T>` puede ejecutar la consulta dos veces? ¿Cómo lo evitas?
3. ¿Diferencia entre `record` y `class` con propiedades `init`?
4. ¿Cuándo usarías `struct`? ¿Qué pasa al meterlo en un `List<object>`?
5. `PriorityQueue` con prioridades iguales: ¿mantiene el orden de llegada? *(No. Ver la kata.)*

**Katas War Room**
- ✅ `features/yield-with-generics`: `yield` perezoso frente a `List`, `Func<int,T>`, `OperationResult<T>`.
- 🟡 `features/priorityQueue-with-lambda-expressions`:
  - usar `pq` (max-heap con `Comparer.Create`);
  - hacer estable la cola con la prioridad `(prioridad, secuencia)`;
  - comparar `add` (lambda) con `Add` (función local).
- ⬜ `features/closures`: el bug clásico de la captura en bucles, y `static` lambdas.
- ⬜ `features/records-equality`: `record` frente a `class` en un `HashSet`, y `with`.
- ⬜ `features/pattern-matching`: reescribir `if/else` con switch expressions sobre `OperationResult<T>`.
- ⬜ `features/linq-deferred`: demostrar la enumeración múltiple con un `Console.WriteLine` dentro de un `Select`.

---

## 2 · C# Async & Threading ⬜

**Lo que un senior debe dominar**
- **`async`/`await` por dentro**: máquina de estados, continuaciones, `SynchronizationContext` y `ConfigureAwait(false)` (cuándo importa en una librería y cuándo no en ASP.NET Core).
- **`Task` frente a `ValueTask`**: cuándo y qué reglas tiene (no awaitear dos veces).
- **Cancelación**: `CancellationToken` de punta a punta, `CancellationTokenSource.CancelAfter`, linked tokens.
- **Anti-patrones**: `async void`, `.Result` y `.Wait()` (deadlocks, agotar el thread pool), fire-and-forget sin manejo de errores.
- **Concurrencia**: `Task.WhenAll` y `WhenAny`, `Parallel.ForEachAsync`, limitar el paralelismo con `SemaphoreSlim`.
- **Sincronización**: `lock` y el nuevo tipo `System.Threading.Lock`, `Interlocked`, `Monitor`, `ReaderWriterLockSlim`, colecciones `Concurrent*`.
- **Productor-consumidor**: `System.Threading.Channels`. Ya lo usaste en `BusEnMemoria` del prototipo celular.
- **`IAsyncEnumerable<T>`** y `await foreach`: el `yield` asíncrono.
- **Thread pool**: hilos frente a tareas, starvation, `TaskCreationOptions.LongRunning`.

**Preguntas de entrevista**
1. ¿Por qué `.Result` puede causar un deadlock en WinForms o ASP.NET clásico y no en ASP.NET Core?
2. ¿Qué pasa con una excepción en un `async void`?
3. ¿Diferencia entre concurrencia y paralelismo? ¿`await` crea un hilo?
4. ¿Cómo procesarías 10 000 URLs con un máximo de 20 simultáneas?
5. ¿Cuándo `ValueTask` es una mejora real?

**Katas War Room**
- ⬜ `features/async-basics`: misma descarga simulada con `Task.Delay`, en secuencial y con `WhenAll`; medir con `Stopwatch`.
- ⬜ `features/cancellation`: un proceso largo cancelado con timeout, y verificar el `OperationCanceledException`.
- ⬜ `features/async-stream`: convertir `StreamService.StreamResults` en `IAsyncEnumerable<OperationResult<T>>`.
- ⬜ `features/channels`: productor-consumidor con `Channel.CreateBounded` y backpressure.
- ⬜ `features/race-condition`: un contador con 1000 tareas, sin `lock`, con `lock` y con `Interlocked`.

---

## 3 · C# Advanced & Low-Level ⬜ *(Senior / Tech Lead)*

**Lo que un senior debe dominar**
- **Memoria**: `Span<T>`, `ReadOnlySpan<T>`, `Memory<T>`, `stackalloc`, `ref struct` (por qué no puede ir al heap).
- **Referencias**: `ref`, `in`, `out`, `ref readonly`, `ref` returns, `scoped`.
- **Reutilizar memoria**: `ArrayPool<T>`, `MemoryPool<T>`, `ObjectPool<T>`.
- **Garbage Collector**: generaciones 0/1/2, LOH y POH, modos Server y Workstation, `GC.Collect` (y por qué no usarlo).
- **Liberación de recursos**: patrón Dispose y finalizers, `SafeHandle`.
- **Reflexión**: `Expression<T>` (la base de EF Core), Source Generators como alternativa a la reflexión.
- **Compilación**: JIT, Tiered compilation, ReadyToRun, **Native AOT** y trimming, y qué se rompe con ellos.
- **Interop**: `unsafe`, punteros, `fixed`, P/Invoke y `LibraryImport`.
- **Intrinsics**: `Vector<T>` y SIMD (nivel conceptual).
- **C# moderno**: primary constructors, collection expressions `[..]`, `params Span`, `field` keyword, extension members.

**Preguntas de entrevista**
1. ¿Por qué `Span<T>` no puede ser campo de una clase ni usarse en métodos `async`?
2. ¿Qué es el LOH y por qué un `byte[]` de 100 KB te puede costar caro?
3. ¿Qué gana y qué pierde una API con Native AOT?
4. ¿Cómo convierte EF Core un `p => p.Precio > 500` en SQL? *(`Expression<Func<>>` frente a `Func<>`)*

**Katas War Room**
- ⬜ `features/span-parsing`: parsear un CSV de pedidos de Musa con `string.Split` y con `ReadOnlySpan<char>`, y comparar las asignaciones de memoria.
- ⬜ `features/expression-trees`: imprimir el árbol de `Expression<Func<Producto,bool>>` y compararlo con un `Func`.
- ⬜ `features/source-generator`: un generador mínimo que cree `ToDto()` (proyecto aparte).

---

## 4 · .NET Tooling 🟡

**Lo que un senior debe dominar**
- **CLI**: `dotnet new`, `sln`/`slnx`, `add reference`, `user-secrets`, `ef`, `tool`, `format`, `watch`.
- **Estructura de la solución**: `Directory.Build.props`, Central Package Management (`Directory.Packages.props`; ya resolviste el NU1008), `global.json` para fijar el SDK.
- **Calidad de código**: analyzers, `.editorconfig`, `TreatWarningsAsErrors`, `Nullable`.
- **Testing**:
  - xUnit, NUnit o MSTest;
  - FluentAssertions o Shouldly, NSubstitute o Moq;
  - `WebApplicationFactory`;
  - **Testcontainers** con SQL Server real;
  - Verify para snapshots.
- **Diagnóstico**: `dotnet-counters`, `dotnet-trace`, `dotnet-dump`, `dotnet-gcdump`.
- **Benchmarks**: BenchmarkDotNet con `[MemoryDiagnoser]`.
- **CI**: GitHub Actions con build, test y format check.

**Katas**
- ⬜ Agregar `global.json` + `Directory.Build.props` a este repo.
- ⬜ Proyecto `tests/Warroom.Tests` (xUnit) que pruebe `StreamService` y `OperationResult`.
- ⬜ Workflow de GitHub Actions: `dotnet build` + `dotnet test`.
- ✅ Ya usado: `.slnx`, CPM, user-secrets (Northwind), `dotnet new webapi`.

---

## 5 · ASP.NET Core Foundation 🟡

**Lo que un senior debe dominar**
- **Host**: Generic Host y `WebApplication`, Kestrel.
- **Pipeline de middleware**: el orden importa (ExceptionHandler → HTTPS → Routing → CORS → AuthN → AuthZ → endpoints).
- **Inyección de dependencias**:
  - lifetimes Singleton, Scoped y Transient;
  - **captive dependency** (Scoped dentro de Singleton);
  - keyed services, `IServiceScopeFactory`.
- **Endpoints**: Controllers frente a Minimal APIs, route groups, endpoint filters, model binding y validation.
- **Errores**: `ProblemDetails` e `IExceptionHandler`.
- **Logging**: `ILogger`, logging estructurado (plantillas `{Nombre}`, nunca interpolación), Serilog.
- **Documentación**: OpenAPI (`Microsoft.AspNetCore.OpenApi`) y Swagger/Scalar.

**Preguntas de entrevista**
1. Dibuja el pipeline. ¿Qué pasa si `UseAuthorization` va antes de `UseRouting`?
2. ¿Qué pasa si inyectas `AppDbContext` en un Singleton?
3. ¿Controllers o Minimal APIs? Defiende tu elección.
4. ¿Por qué `logger.LogInformation($"Pedido {id}")` es un anti-patrón?

**Katas**
- ✅ Northwind: `CrudController<TDto,TGuardar>`, `AddProblemDetails`, `UseExceptionHandler`, Swagger, `ReportDatabaseAsync` con logging estructurado.
- ⬜ Northwind: un middleware propio que mida el tiempo de cada request y lo loguee.
- ⬜ Northwind: rehacer `ConsultasController` como Minimal API con `MapGroup("/api/consultas")`.

---

## 6 · API Design & Architecture 🟡

**Lo que un senior debe dominar**
- **REST**: recursos, verbos, códigos (200/201/204/400/404/409/422), idempotencia (PUT y DELETE sí, POST no, salvo con `Idempotency-Key`).
- **Contratos**: paginación (offset frente a cursor), filtrado, ordenamiento, versionado (URL, header o media type), HATEOAS (saber qué es).
- **Errores de negocio**: el patrón Result frente a excepciones. Ya lo hiciste con `ResultadoOperacion` y `Result/Error`.
- **Arquitecturas**:
  - N-capas, **Clean** y Hexagonal (Ports & Adapters);
  - **Vertical Slice** (ferventurart);
  - **Modular Monolith** (el prototipo celular Kay + Clean);
  - microservicios y cuándo NO usarlos.
- **Patrones de aplicación**: CQRS (con y sin MediatR), DDD táctico (entidades, value objects, agregados, eventos de dominio).
- **Repositorio frente a `DbContext` directo**: el debate de NetMentor frente al ADR-001 de jasontaylor.

**Preguntas de entrevista**
1. ¿Qué devuelves al crear un recurso? ¿Y si ya existe?
2. ¿Cómo versionarías una API pública sin romper clientes?
3. Clean frente a Vertical Slice: ¿cuándo elegirías cada una?
4. ¿Cuándo pasarías un monolito modular a microservicios? *(La "mitosis" de tu prototipo.)*

**Katas**
- ✅ Northwind (Clean con repositorio genérico) y prototipo celular (Kay + Clean, CQRS, Result, eventos).
- ⬜ Northwind: paginación `?pagina=1&tamano=20` en `GET /api/Pedidos`, con el total en el header o en el envelope.
- ⬜ Northwind: versionado con `Asp.Versioning.Http`.

---

## 7 · Configuration & Reliability 🟡

**Lo que un senior debe dominar**
- **Configuración**:
  - orden de los proveedores: appsettings, appsettings.{Env}, user-secrets (solo en Development), variables de entorno y línea de comandos;
  - **Options pattern**: `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`, y la validación con `ValidateDataAnnotations().ValidateOnStart()`.
- **Secretos**: user-secrets en local y Azure Key Vault o AWS Secrets Manager en producción.
- **Health checks**: `/health/live` frente a `/health/ready`, y el check de SQL Server.
- **Resiliencia**: `Microsoft.Extensions.Http.Resilience` (Polly v8) con retry, circuit breaker, timeout y hedging; `IHttpClientFactory` (por qué no `new HttpClient()`).
- **Apagado**: graceful shutdown con `IHostApplicationLifetime`.
- **Observabilidad**: **OpenTelemetry** (logs, traces y metrics) y .NET Aspire dashboard.

**Katas**
- ✅ Northwind: user-secrets + aviso de arranque (✓ / ⚠ / ✗).
- ⬜ Northwind: `MusaOptions` validado al arrancar, que falle rápido en lugar de caer a InMemory en silencio.
- ⬜ Northwind: `AddHealthChecks().AddSqlServer(...)` y `/health`.
- ⬜ Prototipo: un `HttpClient` con retry y circuit breaker contra un servicio falso que falla el 50 % de las veces.

---

## 8 · Security & Identity ⬜

**Lo que un senior debe dominar**
- **Conceptos base**: autenticación frente a autorización; cookies frente a **JWT** (estructura, firma, expiración, refresh tokens).
- **Protocolos**: OAuth 2.0 y OpenID Connect (Authorization Code + PKCE, client credentials). Proveedores: Entra ID, Keycloak, Auth0.
- **ASP.NET Core Identity**: `MapIdentityApi`.
- **Autorización**: por roles, por **policies** y claims, resource-based (`IAuthorizationHandler`).
- **OWASP Top 10 en .NET**:
  - SQL injection (EF parametriza, `FromSqlRaw` no);
  - XSS, CSRF, mass assignment (por eso existen los DTOs `Guardar*Request`).
- **Defensas adicionales**: CORS, rate limiting (`AddRateLimiter`), HTTPS/HSTS, Data Protection API, guardar contraseñas con hash.

**Katas**
- ⬜ Northwind: JWT con un endpoint `/login` de prueba; GET público, POST/PUT/DELETE con `[Authorize(Policy="Admin")]`.
- ⬜ Northwind: rate limiting de 10 requests por minuto en `/api/Consultas`.
- ⬜ Demostrar SQL injection con `FromSqlRaw` + interpolación frente a `FromSql` (parametrizado) **contra la base InMemory/local, nunca datos reales**.

---

## 9 · EF Core 🟡

**Lo que un senior debe dominar**
- **Ciclo de vida**: el `DbContext` es una Unit of Work de vida corta (Scoped); change tracker, estados de entidad, `AsNoTracking`.
- **Carga de relaciones**: `Include` y `ThenInclude`, **N+1**, `AsSplitQuery` (explosión cartesiana), lazy loading (y por qué evitarlo en APIs).
- **Proyección**: `Select` a DTO (la mejor práctica), `ToQueryString()` para ver el SQL.
- **Modelado**: Fluent API (`IEntityTypeConfiguration`), owned types, value conversions, `HasQueryFilter` (soft delete, multi-tenant).
- **Migraciones**: frente a database-first (scaffold); bundles y scripts idempotentes para producción.
- **Concurrencia**: optimista (`rowversion`), transacciones, `ExecuteUpdate` y `ExecuteDelete` (bulk sin tracking).
- **SQL directo**: `FromSql`, `SqlQuery<T>`, interceptors.
- **Rendimiento**: compiled queries, `DbContextPool`, índices (vienen de tu SQL).

**Preguntas de entrevista**
1. ¿Qué es el problema N+1 y cómo lo detectas en EF Core?
2. ¿`IQueryable` en el repositorio: sí o no?
3. ¿Cómo manejas que dos usuarios editen el mismo pedido a la vez?
4. ¿Por qué `ToList()` antes del `Where` es un bug de rendimiento?

**Katas**
- ✅ Northwind: 9 entidades, configuraciones, repositorio genérico y LINQ de los ejercicios 1, 2, 8, 9, 13 y 14 + GROUP BY.
- ⬜ Northwind: provocar un N+1 (pedidos → cliente en un `foreach`) y arreglarlo con proyección; ver el SQL con logging.
- ⬜ Northwind: `ExecuteUpdateAsync` para "cancelar todos los pedidos pendientes de más de 30 días" **(solo en InMemory o en una copia, no en Musa)**.
- ⬜ Northwind: completar la sección "TU TURNO" de `ConsultasRepository` (ejercicios 4, 5, 6, 10, 11, 12, 16 y 20).

---

## 10 · Performance ⬜

**Lo que un senior debe dominar**
- **Medir antes de optimizar**: BenchmarkDotNet, `dotnet-counters`, profilers.
- **Asignaciones de memoria**: string interpolation handlers, `StringBuilder`, `Span`, pools, evitar LINQ en hot paths.
- **Colecciones**: elegir la correcta, capacity inicial, `FrozenDictionary` y `FrozenSet`.
- **JSON**: System.Text.Json source generation.
- **ASP.NET Core**: response compression, output caching, `IAsyncEnumerable` en streaming, evitar sync-over-async.
- **Base de datos**: el 80 % de los problemas está aquí. Índices, proyecciones, paginación, `AsNoTracking`.
- **Escalado**: carga con k6 o NBomber; percentiles (p95/p99) frente a promedio.

**Katas**
- ⬜ `features/benchmarks`: `List` frente a `yield`, `string +` frente a `StringBuilder`, `Dictionary` frente a `FrozenDictionary`, con `[MemoryDiagnoser]`.
- ⬜ Northwind: medir `GET /api/Productos` con y sin `AsNoTracking`.

---

## 11 · Scheduling, Caching, Messaging, SignalR, Deployment 🟡

| Área | Lo que un senior debe dominar | Kata |
|---|---|---|
| **Scheduling** | `BackgroundService`, `PeriodicTimer`, Hangfire y Quartz.NET; jobs idempotentes | ⬜ Un job que cada minuto loguee los pedidos "Pendiente" (solo lectura) |
| **Caching** | `IMemoryCache`, `IDistributedCache` (Redis), **`HybridCache`** (.NET 9+), output caching; invalidación y stampede | ⬜ Cachear `GET /api/Categorias` con `HybridCache` |
| **Messaging** | Colas frente a pub/sub; RabbitMQ, Azure Service Bus y Kafka; MassTransit; **Outbox pattern**; idempotencia y at-least-once | ✅ Bus en memoria con `Channel` (prototipo celular). ⬜ Pasar a RabbitMQ en Docker con MassTransit |
| **SignalR** | Hubs, grupos, backplane con Redis, reconexión; frente a SSE y WebSockets | ⬜ Notificar en vivo "pedido creado" desde la célula Ventas |
| **Deployment** | Dockerfile multi-stage, `dotnet publish` con contenedor sin Dockerfile, docker-compose, Kubernetes (conceptos), Azure App Service o Container Apps, CI/CD, blue-green y canary | ⬜ docker-compose: Northwind + el `musa-sqlserver` existente |

---

## Bonus

### B1 · SOLID 🟡
- **S**ingle responsibility: un servicio por entidad en Northwind.
- **O**pen/closed: `CrudService` abstracto, que extiendes sin modificarlo.
- **L**iskov: los 9 servicios sustituyen a `ICrudService`.
- **I**nterface segregation: `IConsultasRepository` está separado de `IRepository<T>`.
- **D**ependency inversion: Application define `IRepository<T>` e Infrastructure lo implementa.
- ⬜ Kata: escribir un ejemplo que **viole** cada principio y luego corregirlo en `features/solid`.

### B2 · Design Patterns 🟡
- **Creacionales**: Factory, Builder, Singleton (vía DI).
- **Estructurales**: Adapter, Decorator (Scrutor), Facade, Proxy.
- **Comportamiento**: Strategy, Observer (eventos y bus), Mediator, Chain of Responsibility (middleware, pipeline behaviors), Template Method (`CrudService`), Specification.
- **Ya usados**: Repository, Unit of Work, Template Method, Result, Observer/Pub-Sub.
- ⬜ Kata: `features/patterns-strategy` (cálculo de envío por país), `features/patterns-decorator` (repositorio con caché).

### B3 · System Design ⬜ *(Senior / Tech Lead)*
- **Marco de respuesta**:
  1. requisitos funcionales y no funcionales;
  2. estimaciones (QPS, almacenamiento);
  3. API;
  4. modelo de datos;
  5. diagrama;
  6. cuellos de botella;
  7. trade-offs.
- **Conceptos**:
  - escalado horizontal y vertical, balanceadores, CDN;
  - réplicas de lectura, sharding, CAP y PACELC;
  - consistencia eventual, idempotencia;
  - rate limiting, colas, cachés, sagas.
- **Ejercicios con Musa**:
  - diseñar Musa para 1 M de usuarios al estilo Farfetch (catálogo, búsqueda, carrito, pagos);
  - acortador de URLs;
  - sistema de notificaciones;
  - flash sale (inventario concurrente).
- Formato: un `docs/system-design/<caso>.md` por ejercicio, con diagrama Mermaid y una sección de trade-offs.

### B4 · LinkedIn y GitHub ⬜
- **GitHub**:
  - README de perfil, 4–6 repos fijados (Northwind, SQLDeep y csharwarroom_ con READMEs y diagramas, que ya tienen);
  - commits con mensajes claros, ramas y PRs (ya sigues ese flujo).
- **LinkedIn**:
  - titular "Backend .NET Developer | C# · ASP.NET Core · EF Core · SQL Server";
  - sección "Acerca de" con logros medibles;
  - publicar aprendizajes semanales (este roadmap da material).

### B5 · Soft Skills ⬜
- Comunicar trade-offs (ADRs, como `decisiones.md`), code reviews empáticos, estimar y decir "no sé, lo investigo".
- Respuestas con el método STAR para entrevistas conductuales.
- Tech Lead: delegar, mentorear, gestionar deuda técnica, alinear con negocio.

### B6 · Side Projects 🟡
- **Musa** es el side project ancla: SQL (SQLDeep), luego API (Northwind y el prototipo celular), luego tiempo real, mensajería y despliegue.
- **Siguiente paso visible**: Musa desplegado (Azure Container Apps o Fly.io) + front mínimo + README con diagrama. Eso es lo que destaca en un CV.

---

## Orden sugerido

1. **Cerrar Fundamentals**: PriorityQueue, closures, records, LINQ diferido.
2. **Async & Threading**: es la base de todo lo web.
3. **EF Core + Performance sobre Northwind**: N+1, paginación, benchmarks.
4. **Configuration & Reliability → Security**: Options, health, JWT.
5. **Caching → Messaging → SignalR → Deployment**: el prototipo celular crece.
6. **Advanced & Low-Level + System Design**: el salto a Tech Lead.
7. **Bonus en paralelo**: SOLID y patrones aparecen solos en las katas; el perfil se actualiza al cerrar cada bloque.
