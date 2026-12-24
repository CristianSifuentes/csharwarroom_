// using System.Globalization;
// using Warroom.Demos;

// // Moneda fija para que $ y separadores se vean igual en cualquier máquina.
// CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-MX");

// OopDemo.Run();
// SolidDemo.Run();

// // ─────────────────────────────────────────────────────────────────────────────
// // PENDIENTE DE MIGRAR A MUSA (siguiente paso): yield, StreamService, PriorityQueue, lambdas.
// // ─────────────────────────────────────────────────────────────────────────────
// // //Console.WriteLine("Hello, World!");

// // // IEnumerable es una interfaz que representa 
// // // una secuencia de elementos que puedes recorrer uno por uno.
// // // Se puede usar con foreach y con consultas LINQ.
// // IEnumerable<int> Numbers(int param1)
// // {
// //     for (int i = 0; i <= param1; i += 2)
// //     {
// //         yield return i;
    
// //     }
// //     //return null;
// // }



// // // el codigo dentro del iterador  no corre al llamada Numbers
// // //, sino cuando el foreach empieza a pedir valores.

// // // foreach (var number in Numbers(10))
// // // {
// // //     // El cuerpo del metodo no recorre al llamarlo, avanza paso a paso en cada MoveNext() del foreach, hasta que se acaben los elementos.
// // //     Console.WriteLine("number: " + number);
// // // }


// // /*
// // Esta instrucción nos permite devolver elementos uno por uno sin tener que cargar toda la colección en memoria. Esto se conoce como "iteración perezosa" o "lazy loading", ya que los elementos solo se generan cuando los necesitamos.
// // */
// // /*Pausan la ejecución del iterador hasta que se solicite el siguiente elemento*/


// // //Todo el bucle corre al invocar el método, incluso si nunca recorres el resultado.

// // NumberGenerator generator = new NumberGenerator();
// // List<int> numbers = generator.GetNumbers(10);
// // // foreach (var number in numbers)
// // // {
// // //     Console.WriteLine("number from GetNumbers: " + number);
// // // }

// // // Perezoso vs materializado: 
// // //La diferencia principal entre 
// // // IEnumerable y List es que IEnumerable 
// // // permite la iteración perezosa, 
// // // mientras que List almacena 
// // // todos los elementos en memoria. 
// // // Esto significa que con IEnumerable, 
// // // los elementos se generan bajo demanda,
// // //  mientras que con List, todos los elementos se crean 
// // // y almacenan en memoria de una vez.


// // var service = new StreamService();
// // int [] ids = new [] { 1, -5, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 , 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 , 31, 32, 33, 34, 35, 36, 37, 38, 39, 40 , 41, 42, 43, 44, 45, 46, 47, 48, 49, 50 ,51 ,52 ,53 ,54 ,55 ,56 ,57 ,58 ,59 ,60 ,61 ,62 ,63 ,64 ,65 ,66 ,67 ,68 ,69 ,70 ,};


// // var x = service.StreamResults(ids, id => new Persona { Id = id, Nombre = $"Persona {id}" });

// // foreach (var result in x)
// // {
// //     Console.WriteLine("result: " + result.Response?.Nombre);
// // }
// //     // .Where(result => result.Success && result.Response != null)
// //     // .Select(result => result.Response!)
// //     // .Take(2);

// // // var primerosDos 
// // // = service.StreamResults(ids,)
// // //     .Where(id => id > 0)
// // //     .Take(2);



// // // foreach (var id in primerosDos)
// // // {
// // //     Console.WriteLine("primerosDos id: " + id);
// // // }

// // var todos
// // = service.GetResults(ids)
// //     .Where(id => id > 0).Take(2);
   

// // foreach (var id in todos)
// // {
// //     Console.WriteLine("id: " + id);
// // }



// // var taks = 
// // new PriorityQueue<string, int>();

// // var pq = 
// //  new PriorityQueue<string, int>(
// //    comparer: Comparer<int>.Create((a, b) => b.CompareTo(a))

// //  );

// // taks.Enqueue("Muy baja prioridad", 5);
// // taks.Enqueue("Muy baja prioridad x2", 5);
// // taks.Enqueue("Tarea normal", 2);
// // taks.Enqueue("Baja prioridad", 3);
// // taks.Enqueue("Urgente", 1);


// // Console.WriteLine($"Siguiente tarea en realizar: {taks.Peek()}\n");

// // while(taks.Count > 0)
// // {
// //     string task = 
// //        taks.Dequeue();
// //          Console.WriteLine($"Atendiendo la tarea: {task}");
// // }


// // var add = (int x, int y) => x + y;

// // static int Add(int x, int y)
// // {
// //     return x + y;
// // }

// // Console.WriteLine($"add(2, 3) = {Add(2, 3)}");


using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

// algo real es aquello que tiene existencia objetiva, 
// verdarera o ofectiva, independientemente de si lo imaginamos o no

// lo tangible, concreto o comprobable
// verdarero, autentico, existente, tangible, concreto, veridico



// algo abstracto es un concepto, idea o cualidad que no tiene existencia fisica ni puede
// tocarse, y que se entiende reparado mentalmente sus rasgos esenciales de lo material



namespace HelloWorld
{
	public class Program
	{

        #region Interfaces

        // se distingue por no tener cuerpo fisico ni ubicacion
		// en el espacio-tiempo, existe como concepto, relacion, regla o estructura que se
		// comprende mediante el pensamiento
		public interface AlgoAbstracto
		{
			int Inmaterialidad();
			// no ocupa espacio ni esta hecho de materia o energia
			
			int SeparacionDeLosDetalles();
			// Se construye tomando unicamente lo esenciaal de varios 
			// casos y dejando fuera lo irrelevante

			int DependenciaUnSoporte();
			// para cominicarse opera o necesita una representacion concreta
			// lenguaje, simbolos, diaramas, codigo o neuronas
			
			int ValidezEstructuralLogia();
			// No se comprueba chocando con ello, sino verificando
			// su coherencia interna dentro de un sistema de reglas

			int ReutilizacionGeneralidad();
			// Un mmismo concepto abstracto abstracto puede aplicarse a infinitos
			// casos particulares sin agotarse ni cambiar de definicion.

		}
        
		// acumula todas los contratos de la interface base sin obligacion de implementarlos
		// pero imponiendo ciertas reglas de diseño, visibilidad y resolucion
		public interface AlgoAbstractoHijo: AlgoAbstracto
		{
			// sin implementacion obligatoria, la interfaz derivada no está obligada a 
			// proporcionar cuerpo o logica para los miembros heredados; esa responsabilidad
			// reace en la primmera clase o struct no abstracta que implemente la interfaz derivada

			// herencia multiple permitida, a diferencia de las clasess una interfaz puede 
			// heredar de multiples interfaces separadas por comas.

			// Consistencia de accesibilidad: La interfaz derivada no puede ser mas accesible que sus interfaces base.
			// por ejemplo, una interfaz public no puede heredar de una interfaz internak

			// Ocultamiento de miembros (new). Si la interfaz hija define un miembro con el mismo nombre
			// y firma que uno que la interfaz padre, oculta al miembro base. Debes usar la palabra clave new
			// para indicar que es intencional y evitar advertencias del compilador

		    // Implemenracion por defecto C# 8.0, Si la interfaz base tiene un metodo con implementacion 
			// por defecto
			// la interfaz derivada lo hereda tal cual, pero puede sobreescrirlo (usando new o override según la jerarquia)
			// o redeclararlo como aobstracto para forzar a las clases a implementarlo.

			// sin ciclos de herencia, Una interfaz no puede heredar de si misma, ni directa ni indirectamente a travez de otra interfaz


		}

		// Algo abstracto se distingue por no tener cuerpo físico ni ubicación en el espacio-tiempo: 
		// existe como concepto, relación, regla o estructura que se comprende mediante el pensamiento, 
		// aunque no pueda tocarse ni medirse directamente con un instrumento físico.
		public interface AlgoReal
		{
			int Independencia(); // Sigue existiendo aunque no lo estes mirando o
			// pensando en este momento

			int VerificabilidadIntersubjetiva();
			// Otras personas pueden observarlo, medirlo o coincidir en su existencia
			// bajo condiciones parecidad.

			int EfectosConcecuencias();
			// Interactua con los demas, deja huella y produce resultados 
			// (no es solo un deseo o una ilusion pasajera)

			int ContinuidadCambio();//Mantiene cierta identidad o estructura base
			// pero tambien puede transformarse con el tiempo

			int ResistenciaFantasia(); // No cambia a voluntad por capricho mental;
			// si chocas con ello, responde
			
			
		}


		#endregion
        
		#region Clases
		// Las clases en C#, gobiernan el estado, la memoria en el heap y la cadena de herencia.
        // cuando algo se va a ejecutar, hay un espacio para ejecutar
		// stack-> metodico, estricto, ordenado y delgado
		// LIFO (Last In, First Out)
		// StackOverFlow

		// heap-> desordenado, lento, menos estricto y no tiene ordern
		// dinamica, no hay reglas, memoria peligorsa, si no hay control de ella, puede 
		// haber un OutOfMemoryException
		// Garbache Collector

		public class Clase1
		{
			// herencia simple, una clase solo puede heredar de una clase base, 
			// pero puede implementar muchas interfaces

			// sin ciclos, de herencia, una clase no puede heredar de si misma sin cerrar un ciclo directo o indirecto.

			// Clases abstract, no se puede instanciar con new, pueden mezclar campos, constructores, metodos concretos 
			// y miembros abstract que la primera subclase no abstracta debe implementar

			// Sellado y estatico, sealed corta la cadena de herencia (y permite ciertas devirtualizaciones al JIT), 
			// static impide instanciar y restringe el tipo a miembros estaticos.

			// Polimorfismo (virtual, override, new): virtual + override mantienen despacho polimorfico;
			// new oculta el miembro de la base sin reemplazar su entrada en la tabla virtual (trampa clasica al castear a la clase base)

			// consistencia de accesibilidad; una clase derivada o sus miembros 
			// expuestos no pueden exigir un nivel de acceso mas permisivo que el tipo base en su firma publica
			// public no puede exponer un tipo internal sin advertencia/error 

			// Constructores y orden de arranque: los constructores no se heredan; primero corren inicializadores de campos/base y 
			// luego el cuerpo del constructor derivado.

			// Estado, identidad y liberacion; las clases viven como referencia en el managed/headp comprobacio 
			// por referencia salvo que sobrescribas igualdad o uses record class; 
			// Si envuelven recuersos no adminisrtados, deben implementar IDisposable / IAsyncDisposable
		}


		#endregion
		public static void Main(string[] args)
		{
			




		}


	}
}