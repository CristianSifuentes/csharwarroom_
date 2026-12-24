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
