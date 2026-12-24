
1. La teoría: la herencia junta dos cosas distintas


-> puedes ser muchas cosas (subtipado múltiple), pero solo puedes heredar el estado de una (herencia de implementación simple).

Inheritance Is Not Subtyping" (Cook, Hill y Canning, 1990)


2. El problema del diamante



      ObraArte, se puede usar una pintura donde hay obra de arte
         la rama 1 tiene redefine to string

      Pintura
         la rama 2 tambien redefine to string
        
        ¿Quien gana?,

    no esta claro cual se usa, no esta claro cuantas copias hay, 
    c ++ lo resuelte con herencia multiple con virtual 
    python usa la linealizacion C3 (el MRO).

    Las interfaces no tienen estado en java y c#

Liskov y Wing, "A Behavioral Notion of Subtyping" (1994)


3. En la memoria: cómo es un objeto en el CLR

con herencia simple, los campos de la base siempre son un prefijo de los campos de la derivada. 

  [ object header ][ MethodTable* ][ campos de ObraArte ][ campos de Pintura ]
                   ↑ la referencia apunta aquí
  
   
   convertir a la base no cuesta nada, es la misma direccion de meoria, sin ajuste.
   la vtabke tambien es un prefijo, el metodo virtual de la base que ocupa en slot 5 sigue en el slot 5 en todas las derivadas. Llamar a obra.apreciacion es leer el methodtable -> saltar al slot fijo, solo una pocas instrucciones de maquina

   en c++ con herencia multiple, una de las dos bases np puede etar al inicio del objeto, Al convertir hay que ajustar el puntero this, y se necesitan thunks pequeños saltos intermedios. CLR en NET evita eso.



   4. En el runtime: por qué las interfaces son otro mecanismo

      una clase puede implementar interfaces (n), en cualquier orden. No existe un numero de slot global que valga para el metodo "CompareTo" de "IComparable" en todos los tipos.

      por eso el despacho por interfaz es otro mecanismo, en CoreCLR es el Virtual Stub Dispatch


5. C# 8 cambió las reglas: default interface methods
    
    C # 8 hay una interfaz que puede tener codigo 

    interface IA { 
         void M() => Console.WriteLine("A")
    };

    interface IB: IA {
        void IA.M(()=> Console.WriteLine("B"));
    }

    interface IC: IA {
        void IA.M(()=> Console.WriteLine("C"));
    }

    class X : IB, IC { }   // ❌ CS8705: no hay implementación "más específica"

    regla de la implementacion mas especifica, si es ambigua el compilador. Si la ambiguedad aparece en ejecucion porque alguien actualizo un ensablado si recompilar, AmbiguousImplementationException

    Las interfaces siguien sin tener campos de instancia. El diamante de estado, que era el problema dificil sigue sin poder ocurrir, 

    desde c# 1 hay ademas static abstract en interfaces, polimorfismo a nivel tipo, no de instancia. En eso se basa generic math INumber<T>. Es otra forma de polimormismo, as cercana a los traits en rust




6. Detalles que suele saber alguien con experiencia

     Implementacion explicita: 
        si dos interfaces tienen un metodo con la misma firma 
         void AI.M() e 
         void IB.M()
        pueden tener cuerpos distintos

     Varianza (out/int): 
        Solo existe en interfaces y delegados, nunca en clases.

        IEnumerable<Pintura> puede usarse como IEnumerable<ObraArte> porque es IEnumerable<out T>, 

        pero, List<Pintura> non puede usarse como List<ObraArte>

    struct + interfaz = boxing
        TComparable es JIT usa una llamada constrained, y no hay boxing.

    Sealed, hace el código mas rapido: 
        Si el JIT usasabe que no hay subclases, puede devirtualizar (llamada directa, incluso inline), una analizador recomienda sellar las clases internas. Cuando no diselas por herencia, sellar es la opcion por defecto.

    Fragile base class problem
        si cambias la base, puedes romper derviadas que no conoces 
          (Mikhajlov y Sekerinski, 1998). Por eso existe la recomendacion del libro GoF (1994), favor composition over inheritance".

    Retornos convariantes (C# 9), un override puede devolver un tipo mas derivado que el de la base



7. Cómo estudiarlo de forma científica: con experimentos

hipotesis

una llamada virtual es mas barata que una por interfaz
sealed permite devirtualizar
un struct se boxea al usarse como interfaz
el dispatch monomórfico es mas rapido que el megamórfico
los campos de la base donde un prefijo



lecturas mas profundas

Lecturas para profundizar
Cook, Hill y Canning — Inheritance Is Not Subtyping (1990)
Liskov y Wing — A Behavioral Notion of Subtyping (1994)
Book of the Runtime (repo dotnet/runtime, carpeta docs/design/coreclr/botr), en especial "Virtual Stub Dispatch" y "Type System Overview"
Las propuestas de diseño de C# (dotnet/csharplang) para default interface methods y static abstract members