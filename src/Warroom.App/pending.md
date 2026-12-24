# Pendiente: los "stubs" en C# / .NET

> "Stub" **no** es palabra reservada ni tipo de C#: es jerga del oficio, así que la lista no es cerrada.
> Idea común: **una pieza pequeña que ocupa el lugar de algo real que está en otra parte, que todavía no existe o que no quieres usar en ese momento.**

Prioridad sugerida: **1 → 2 → 3** primero; **4 y 5** para cuando quiera entender .NET por dentro.

---

## 1. Al escribir código

- [ ] **Method stub**: el esqueleto que genera el IDE ("Implement abstract class", "Generate method").
  ```csharp
  public override string Apreciacion { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
  ```
  - Compila, pero lanza la excepción **en tiempo de ejecución** al usarse (me pasó en `ObraArteNoAbstracta`, `Program.cs`).
  - Es un **pendiente**, no algo terminado.
- [ ] **Stub de plataforma**: lanza `PlatformNotSupportedException` **a propósito** porque esa función no existe en ese sistema operativo. Es definitivo, no un pendiente.

## 2. En pruebas (test doubles, clasificación de Gerard Meszaros)

| Tipo | Qué hace |
|---|---|
| **Dummy** | Se pasa solo para llenar un parámetro; nunca se usa |
| **Stub** | Devuelve respuestas fijas (pruebas de **estado**) |
| **Spy** | Stub que además **registra** cómo lo llamaron |
| **Mock** | Viene con expectativas y **verifica** las interacciones |
| **Fake** | Implementación real pero simplificada (p. ej. EF Core InMemory) |

```csharp
public interface IArticulosRepository { Articulo GetArticulo(int id); }

public class ArticulosStub : IArticulosRepository
{
    public Articulo GetArticulo(int id) => new Articulo { Id = id, Titulo = "Título de prueba" };
}
```

- [ ] Stubs **manuales** (implementar una interfaz o clase abstracta)
- [ ] **Moq / NSubstitute** (`Setup(...).Returns(...)`)
- [ ] **Microsoft Fakes**: genera `StubIMiInterfaz`; para `static`/`sealed` usa **shims**
- [ ] `HttpMessageHandler` stub para probar `HttpClient`
- [ ] **WireMock.Net**: servidor HTTP stub

> Por qué funcionan: gracias a la **abstracción + polimorfismo**. El código que se prueba solo conoce el contrato (interfaz o clase `abstract`), así que se le puede pasar la implementación real o el stub sin que note la diferencia.
> Por eso solo se pueden reemplazar **interfaces o miembros `virtual`/`abstract`**.

## 3. En comunicación remota (client stubs / proxies)

Código generado que **parece una llamada local** pero viaja por la red o cruza procesos.

- [ ] **gRPC**: `Grpc.Tools` genera, a partir del `.proto`, la clase cliente (la doc de gRPC la llama *stub*)
- [ ] **WCF / SOAP**: los proxies de `svcutil` / "Add Service Reference"
- [ ] **COM**: las DLL *proxy/stub* que hacen el marshaling entre procesos o apartamentos
- [ ] **.NET Remoting** (histórico, .NET Framework): el *transparent proxy*

## 4. En compilación y ensamblados

- [ ] **Reference assemblies**: solo firmas, con cuerpos `throw null`. Contra ellos se compila; en ejecución se usa la implementación real (así son los de `dotnet/runtime`)
- [ ] **Facades / type forwarding**: ensamblados casi vacíos que redirigen los tipos a otro ensamblado
- [ ] **`[LibraryImport]`**: un *source generator* crea, en tiempo de compilación, el código de marshaling para llamar a código nativo

## 5. En el ejecutable y el runtime

- [ ] **MS-DOS stub**: todo `.exe`/`.dll` de .NET es un archivo PE y empieza con un mini programa que imprime *"This program cannot be run in DOS mode"*
- [ ] **apphost**: el `.exe` nativo pequeño que genera `dotnet build`, que arranca el runtime y carga mi `.dll`
- [ ] **IL stubs**: código IL que el runtime genera en ejecución para `[DllImport]`, delegates, etc.
- [ ] **Virtual Stub Dispatch (VSD)**: cómo CoreCLR resuelve las llamadas a métodos de **interfaz**. Usa pequeños stubs que se reemplazan según los tipos que van apareciendo.
  → Conecta directo con **polimorfismo**: es lo que pasa por dentro cuando se llama a un método a través de una interfaz.
- [ ] **Precode stubs**: trampolines que apuntan a un método antes de que el JIT lo compile y que se actualizan después

---

## Resumen: method stub vs test stub

| | Method stub | Test stub |
|---|---|---|
| Qué es | Esqueleto generado por el IDE | Implementación falsa pero funcional |
| Cuerpo típico | `throw new NotImplementedException();` | Devuelve datos fijos |
| Para qué | Que compile mientras termino la implementación | Aislar el código de BD, HTTP, reloj, etc. |
| Al ejecutarse | Lanza la excepción | Funciona, con respuestas preconfiguradas |

---
---

# Pendiente: herencia simple + múltiples interfaces, a fondo

> Regla de `Program.cs`: *"herencia simple, una clase solo puede heredar de una clase base, pero puede implementar muchas interfaces"*.
> Aquí: **por qué** se diseñó así, **qué pasa en memoria y en el runtime**, y **qué costo** tiene cada alternativa.

## 1. Teoría: la herencia junta dos cosas distintas

`class Pintura : ObraArte` da dos cosas a la vez:

1. **Subtipado** (*es un*): una `Pintura` puede usarse donde se espera una `ObraArte`.
2. **Reutilización de implementación**: hereda `nombre`, `autor`, `ToString()`.

| Mecanismo | Subtipado | Reutiliza estado (campos) | Reutiliza código |
|---|---|---|---|
| `class : ClaseBase` | ✅ | ✅ | ✅ |
| `class : IInterfaz` | ✅ | ❌ | ❌ (hasta C# 8, ver §5) |

→ **Puedo ser muchas cosas (subtipado múltiple), pero solo heredo el estado de una (herencia de implementación simple).**

- [ ] Leer: Cook, Hill y Canning, *Inheritance Is Not Subtyping* (1990)
- [ ] Leer: Liskov y Wing, *A Behavioral Notion of Subtyping* (1994): la L de SOLID (relacionar con la carpeta `Solid/`)

## 2. El problema del diamante

```
        ObraArte  { nombre }
        /            \
   Pintura          Escultura
        \            /
       ObraMixta  ← ¿un `nombre` o dos?  ¿qué ToString() gana?
```

- **Ambigüedad de comportamiento**: ¿qué `ToString()` se usa? Se puede resolver con reglas.
- **Duplicación de estado**: ¿una copia de `nombre` o dos? Es el problema difícil.
- Otros lenguajes: C++ usa `virtual` inheritance; Python, linealización **C3** (MRO). C# y Java: **las interfaces no tienen estado**, así que no hay nada que duplicar.

- [ ] Comparar cómo lo resuelven C++, Python, Scala/Rust (traits)

## 3. En memoria: cómo es un objeto en el CLR

```
[ object header ][ MethodTable* ][ campos de ObraArte ][ campos de Pintura ]
                   ↑ la referencia apunta aquí
```

- Con herencia simple, **los campos de la base siempre son un prefijo** de los de la derivada.
- **Convertir a la base no cuesta nada**: `ObraArte o = pintura;` es la misma dirección, sin ajuste.
- **La vtable también es un prefijo**: el slot N significa el mismo método en todas las derivadas. Llamada virtual = *leer el MethodTable → saltar al slot fijo*.
- En C++ con herencia múltiple hay que **ajustar `this`** y usar *thunks*. El CLR lo evita.

- [ ] Inspeccionar el layout de `Pintura` con `ObjectLayoutInspector` (NuGet)

## 4. En el runtime: por qué las interfaces son otro mecanismo

No existe un **número de slot global** para "el método `CompareTo` de `IComparable`" en todos los tipos, porque cada clase implementa sus interfaces en cualquier orden. Por eso existe el **Virtual Stub Dispatch** (ver §5 de los stubs, arriba):

1. La primera llamada pasa por un stub que **busca** la implementación en el mapa de interfaces del tipo.
2. Si siempre llega el mismo tipo (**monomórfico**), se vuelve una comparación rápida: "¿es `Pintura`? salta directo".
3. Si llegan muchos tipos (**megamórfico**), cae a una caché de resolución más lenta.

→ **Herencia simple = vtable (rápida, fija). Interfaces múltiples = dispatch con caché (flexible).** La regla sale directamente de esta diferencia de implementación.

- [ ] Leer *Book of the Runtime* (`dotnet/runtime`, `docs/design/coreclr/botr`): **"Virtual Stub Dispatch"** y **"Type System Overview"**

## 5. C# 8: default interface methods

```csharp
interface IA { void M() => Console.WriteLine("A"); }
interface IB : IA { void IA.M() => Console.WriteLine("B"); }
interface IC : IA { void IA.M() => Console.WriteLine("C"); }
class X : IB, IC { }   // ❌ CS8705: no hay implementación "más específica"
```

- **Volvió el diamante de comportamiento**: se resuelve con la regla de la *implementación más específica*.
  - Si es ambigua al compilar: error **CS8705**.
  - Si es ambigua en ejecución (un ensamblado actualizado sin recompilar): **`AmbiguousImplementationException`**.
- Las interfaces **siguen sin campos de instancia**: el diamante de **estado** sigue sin poder ocurrir. Ese es el límite exacto de la regla actual.
- **C# 11, `static abstract` en interfaces**: polimorfismo a nivel de **tipo**, no de instancia. Base de *generic math* (`INumber<T>`). Parecido a los traits de Rust o las type classes de Haskell.

- [ ] Reproducir el CS8705 en un proyecto aparte
- [ ] Escribir un método genérico con `where T : INumber<T>`
- [ ] Leer las propuestas en `dotnet/csharplang`: *default interface methods* y *static abstract members*

## 6. Detalles que suele saber alguien con experiencia

- [ ] **Implementación explícita**: `void IA.M()` y `void IB.M()` con cuerpos distintos cuando dos interfaces tienen la misma firma
- [ ] **Varianza `out`/`in`**: solo en **interfaces y delegates**, nunca en clases. `IEnumerable<Pintura>` → `IEnumerable<ObraArte>` funciona; `List<Pintura>` → `List<ObraArte>` no
- [ ] **`struct` + interfaz = boxing**: `IComparable c = miStruct;` copia al heap. Con `where T : IComparable` el JIT usa `constrained.` y **no hay boxing**
- [ ] **`sealed` = más rápido**: el JIT puede **devirtualizar** (llamada directa, incluso inline). Analizador **CA1852**. Si no diseño para herencia, sellar por defecto
- [ ] **Fragile base class problem**: cambiar la base puede romper derivadas desconocidas (Mikhajlov y Sekerinski, 1998) → *"favor composition over inheritance"* (GoF, 1994)
- [ ] **Retornos covariantes (C# 9)**: un `override` puede devolver un tipo **más derivado** que el de la base

## 7. Experimentos: estudiarlo de forma científica

| Hipótesis | Experimento | Herramienta |
|---|---|---|
| - [ ] Virtual es más barata que interfaz | 10⁸ llamadas a `obra.Apreciacion` vía clase base vs. vía interfaz | **BenchmarkDotNet** |
| - [ ] `sealed` permite devirtualizar | Comparar el ensamblador con y sin `sealed` | **SharpLab.io** (*JIT Asm*) o `DOTNET_JitDisasm=NombreMetodo` |
| - [ ] Un struct se *boxea* como interfaz | Buscar `box` en el IL; medir allocations | SharpLab (*IL*), `[MemoryDiagnoser]` |
| - [ ] Monomórfico es más rápido que megamórfico | Un mismo punto de llamada con 1, 2 y 10 tipos | BenchmarkDotNet |
| - [ ] Los campos de la base son un prefijo | Inspeccionar el layout | `ObjectLayoutInspector` |
