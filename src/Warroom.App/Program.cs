using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Formats.Asn1;
using System.Dynamic;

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

		interface IOtra: AlgoAbstracto, AlgoAbstractoHijo
		{
			public string NuevaOtra();
			// no estoy obligado usar lo definido en el contrado que heredas
			// puedo usar n interfaces 
		}

        public class Otraclase : IOtra
        {
			// se esta obligado implementar lo que se valla acumulando
            public int DependenciaUnSoporte()
            {
                throw new NotImplementedException();
            }

            public int Inmaterialidad()
            {
                throw new NotImplementedException();
            }

            public string NuevaOtra()
            {
                throw new NotImplementedException();
            }

            public int ReutilizacionGeneralidad()
            {
                throw new NotImplementedException();
            }

            public int SeparacionDeLosDetalles()
            {
                throw new NotImplementedException();
            }

            public int ValidezEstructuralLogia()
            {
                throw new NotImplementedException();
            }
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



		public abstract class ObraArte
		{
			public decimal precio = 0;
			public string nombre {get; set;} = string.Empty;
            
			public string autor {get; set;} = string.Empty;

			// Only auto-implemented properties, or properties that use the 'field' keyword, can have initializers.CS8050
			// public abstract string Apreciacion { get; set; } = string.Empty;
			
			public abstract string Apreciacion { get; set; }

            public override string ToString() => $"El autor {autor} creo la obra {nombre}: {precio:F2}";
			public ObraArte()
			{
				
			}
			
		}

	    public class Pintura: ObraArte
		{
			// una propiedad guarda un dato o estado de un objeto, 
			// mientras que una función es un bloque de código que
			// ejecuta una acción o calcula un resultado


			// The modifier 'override' is not valid for this item.CS0106
			// public override string Apreciacion = $"{nombre}";  <- con '=' y sin { } es un CAMPO, no una propiedad
			
			// A field initializer cannot reference the non-static field, method, or property 'nombre'.CS0236
			// public override string Apreciacion { get; set; } = $"{nombre}";  <- el inicializador corre UNA vez al crear el objeto, antes de que exista 'nombre'
			// solución: calcular en el get (se evalúa cada vez que se lee); 'field' (C# 14) guarda lo que se asigne con set

			public override string Apreciacion { get=> $"{nombre}: {field}"; set;} = "se mira";

        }
		public class Novela: ObraArte
		{
			public override string Apreciacion { get => $"{nombre}: {field}"; set; } = "se lee";

        }
		
		// las clases abstractas no estan obligadas a implementar nada de otra clase abstracta
		public abstract class ObraArteAbstracta: ObraArte
		{
			// la apreciacion es abstracta para obras tangibles o no tangibles
            public override string Apreciacion { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

			
		}
        public class ObraArteNoAbstracta : ObraArte
        {
			// Unhandled exception. System.NotImplementedException (en tiempo de ejecución, NO de compilación)
			// public override string Apreciacion { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
			// el stub que genera el IDE compila, pero revienta en cuanto alguien llama al get o al set
            public override string Apreciacion { get; set; } = string.Empty;
        }

        public static void Main(string[] args)
		{

            // Non-invocable member 'Program.ObraArteAbstracta' cannot be used like a method.CS1955
			//ObraArte obraArte = ObraArteAbstracta();}

            // si me dejo hacer la instancia, porque la clase ObraArteNoAbstracta NO es abstracta
			ObraArte obraArte = new ObraArteNoAbstracta();
			obraArte.Apreciacion ="esta fea";
			obraArte.nombre="obra1";
			obraArte.autor = "piccaso";

			Console.WriteLine(obraArte.nombre.ToString());


			// Cannot create an instance of the abstract type or interface 'Program.ObraArteAbstracta'.CS0144
			// aunque ObraArteAbstracta ya implementa Apreciacion, sigue marcada como abstract y no se puede usar con new
			//ObraArte obraAbstracta = new ObraArteAbstracta();

			ObraArte obraArteAbstracta = new ObraArteNoAbstracta();
			obraArteAbstracta.Apreciacion ="esta bonita";
			obraArteAbstracta.nombre="obra2";
			obraArteAbstracta.autor = "garcia marquez";

			Console.WriteLine(obraArteAbstracta.nombre.ToString());

			// Em c# no se puede instanciar directamente una Interfaace

			// Inteerfaz
		    IOtra otra = new Otraclase();
			otra.NuevaOtra();




		

			
			
		}


	}
}