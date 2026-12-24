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

namespace HelloWorld
{
	public class Program
	{
		public class Usuario
		{
			public string nombre;
			public int edad;
		}

        public interface IntetfaceGenerica<T>
		{
			public string hacerAlgo();
			public int hacerAlgoEntero();

			void Guardar(T entidad);
			T ObtenerPorId(int id);
		}

        public abstract class RepositoryUsuario : IntetfaceGenerica<T>
        {
            public void Guardar(T entidad)
            {
                throw new NotImplementedException();
            }

            public string hacerAlgo()
            {
                throw new NotImplementedException();
            }

            public int hacerAlgoEntero()
            {
                throw new NotImplementedException();
            }

            public T ObtenerPorId(int id)
            {
                throw new NotImplementedException();
            }
        }

        public interface InteefaceNoGenerica<T>
		{
		     T AlgoNoGenericoEnING();
		}

		public class Abstraction {

			public Abstraction(){

			}
			public string puenteMethod(int x, int y){
				return interno( x, y);
			}
			private string interno(int x, int y){
				return $"la multiplicacion {x} y {y}, es {x*y}";
			}
		
		}

        public class Abstractio2 : Abstraction
        {
            public Abstractio2(): base()
            {
                
            }

            public string [] propiedades()
            {
                return [];
            }
        }
		public static void Main(string[] args)
		{
			var variable = 1;
			var variable2 = 2;
			int variabler = 0;
		    variabler = variable + variable2;

            int [] array = new int[variabler];
			Console.WriteLine("Suma {0}:", SumaTripleSinIguales(variable, variable2));
		    var arrais  = ArrayResultInt(variable, variable2);
             Abstraction abs = new Abstraction();
			 
			foreach(var x in arrais){
                string xx = x.GetType().ToString();
               
               
                Console.WriteLine(xx);
				Console.WriteLine(abs.puenteMethod(Random.Shared.Next(), Random.Shared.Next()));
                
			}

			//Console.WriteLine("Suma{0}:", variabler);
			//static int sumaNumeros (int a, int b) => 
			//      a == b ? (a + b) * 3: a + b;

			// comprobaciones directas en el lenguaje;
			     // if y comprobaciones logicas
				 // pattern matching (is)
				 // Conversion Segura
				 // NRT, nullable ref

			// Guard Clauses
			     // en .NET tienes helpers staticos
				   // ArgumentNullException
				   // ArgumentOutOfRangeException

			// Validacion declarativa de modelos, DTOs
                 // Data Annotations 
				     // System.ComponentModel.DataAnnotations
					    // [Required]
						// [Range]
						// [EmailAdress]
						    // ValidateDataAnnotations
							// ValidateOnStart
						// IValidatableObject
			// Reglas complejas y librerias
                  // FluentValidation, muy popular para formatos muy especificos cuando no basta con la entandar

				  // variable suelta o entrada cruda, TryParse / if / Patter matching



		}

         static bool IsNumeric(object? value)
        {


            int random = Random.Shared.Next();
            if (value is null) return false;

            return Type.GetTypeCode(value.GetType()) switch
            {
                TypeCode.Byte or TypeCode.SByte or
                TypeCode.Int16 or TypeCode.UInt16 or
                TypeCode.Int32 or TypeCode.UInt32 or
                TypeCode.Int64 or TypeCode.UInt64 or
                TypeCode.Single or TypeCode.Double or
                TypeCode.Decimal => true, _ => false
            };


           
        }
		static int SumaTripleSinIguales(int a, int b) {
			return a + b;
		}
		static int[] ArrayResultInt(int a, int b){
			return new int[a + b];
		}
	}
}