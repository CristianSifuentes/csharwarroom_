// //Console.WriteLine("Hello, World!");

// // IEnumerable es una interfaz que representa 
// // una secuencia de elementos que puedes recorrer uno por uno.
// // Se puede usar con foreach y con consultas LINQ.
// IEnumerable<int> Numbers(int param1)
// {
//     for (int i = 0; i <= param1; i += 2)
//     {
//         yield return i;
    
//     }
//     //return null;
// }



// // el codigo dentro del iterador  no corre al llamada Numbers
// //, sino cuando el foreach empieza a pedir valores.

// // foreach (var number in Numbers(10))
// // {
// //     // El cuerpo del metodo no recorre al llamarlo, avanza paso a paso en cada MoveNext() del foreach, hasta que se acaben los elementos.
// //     Console.WriteLine("number: " + number);
// // }


// /*
// Esta instrucción nos permite devolver elementos uno por uno sin tener que cargar toda la colección en memoria. Esto se conoce como "iteración perezosa" o "lazy loading", ya que los elementos solo se generan cuando los necesitamos.
// */
// /*Pausan la ejecución del iterador hasta que se solicite el siguiente elemento*/


// //Todo el bucle corre al invocar el método, incluso si nunca recorres el resultado.

// NumberGenerator generator = new NumberGenerator();
// List<int> numbers = generator.GetNumbers(10);
// // foreach (var number in numbers)
// // {
// //     Console.WriteLine("number from GetNumbers: " + number);
// // }

// // Perezoso vs materializado: 
// //La diferencia principal entre 
// // IEnumerable y List es que IEnumerable 
// // permite la iteración perezosa, 
// // mientras que List almacena 
// // todos los elementos en memoria. 
// // Esto significa que con IEnumerable, 
// // los elementos se generan bajo demanda,
// //  mientras que con List, todos los elementos se crean 
// // y almacenan en memoria de una vez.


// var service = new StreamService();
// int [] ids = new [] { 1, -5, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 , 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 , 31, 32, 33, 34, 35, 36, 37, 38, 39, 40 , 41, 42, 43, 44, 45, 46, 47, 48, 49, 50 ,51 ,52 ,53 ,54 ,55 ,56 ,57 ,58 ,59 ,60 ,61 ,62 ,63 ,64 ,65 ,66 ,67 ,68 ,69 ,70 ,};


// var x = service.StreamResults(ids, id => new Persona { Id = id, Nombre = $"Persona {id}" });

// foreach (var result in x)
// {
//     Console.WriteLine("result: " + result.Response?.Nombre);
// }
//     // .Where(result => result.Success && result.Response != null)
//     // .Select(result => result.Response!)
//     // .Take(2);

// // var primerosDos 
// // = service.StreamResults(ids,)
// //     .Where(id => id > 0)
// //     .Take(2);



// // foreach (var id in primerosDos)
// // {
// //     Console.WriteLine("primerosDos id: " + id);
// // }

// var todos
// = service.GetResults(ids)
//     .Where(id => id > 0).Take(2);
   

// foreach (var id in todos)
// {
//     Console.WriteLine("id: " + id);
// }



// var taks = 
// new PriorityQueue<string, int>();

// var pq = 
//  new PriorityQueue<string, int>(
//    comparer: Comparer<int>.Create((a, b) => b.CompareTo(a))

//  );

// taks.Enqueue("Muy baja prioridad", 5);
// taks.Enqueue("Muy baja prioridad x2", 5);
// taks.Enqueue("Tarea normal", 2);
// taks.Enqueue("Baja prioridad", 3);
// taks.Enqueue("Urgente", 1);


// Console.WriteLine($"Siguiente tarea en realizar: {taks.Peek()}\n");

// while(taks.Count > 0)
// {
//     string task = 
//        taks.Dequeue();
//          Console.WriteLine($"Atendiendo la tarea: {task}");
// }


// var add = (int x, int y) => x + y;

// static int Add(int x, int y)
// {
//     return x + y;
// }

// Console.WriteLine($"add(2, 3) = {Add(2, 3)}");

// Vehicle vehicle = new Vehicle();
// vehicle.Kilometraje = 100;

List<Vehicle> vehicles = 
[
    new Car("Sentra"), 
    new Moto("Italika")
];

foreach(var o in vehicles)
{
    // POLIMORFISMO: la MISMA llamada da resultados distintos según el tipo real (Car o Moto).
    // Interpolación $"...{valor}" + formato :N0 (miles con separador, sin decimales).
    Console.WriteLine($"{o.Describir()} → tarifa 10 días: {o.CalcularTarifa(10):N0}");

    // Pattern matching
    // Es una caracteristica que permite evaluar si un valor
    // cumple con un tipo, valor constante, rango, propiedad o estructura especifica

    // [BUG A corregido]
    //  1) Se pregunta al ELEMENTO (o), no a la lista (vehicles).
    //  2) Antes: Console.WriteLine("texto: ", valor) → sin {0} el valor se descartaba.
    //     Ahora con interpolación $ el valor va dentro de { }.
    if (o is IInsurable asegurable)
        Console.WriteLine($"   Seguro: {asegurable.CostoSeguro():N0}");

    // La sobrecarga con descuento solo existe en Car → primero pregunto si es Car.
    if (o is Car car)
        Console.WriteLine($"   Con 20 % de descuento: {car.CalcularTarifa(10, conDescuento: true):N0}");
}

// ENCAPSULAMIENTO: Kilometraje solo cambia a través de Recorrer(), que valida.
var sentra = vehicles[0];
sentra.Recorrer(120);
sentra.Recorrer(30);
Console.WriteLine($"{sentra.Describir()} recorrió {sentra.Kilometraje} km");

// sentra.Kilometraje = 100;   // ❌ no compila: Kilometraje no tiene set
// sentra.Modelo = "Hackeado"; // ❌ no compila: Modelo tiene private set (antes del BUG 3 sí compilaba en Car)

// La validación de .NET 8+ en acción:
try
{
    sentra.Recorrer(-5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error esperado → {ex.GetType().Name}: {ex.ParamName} = {ex.ActualValue}");
}


// clases abstractas -> vehicle
// metodos abstractos y metros concreetos
// abstrato CalcularTarifa
// metodo concreto Recorrer
// propiedad virtual Describir

// .NET 8+ , ArgumentException and ArgumentOutOfRangeException


// 2 clases, llamada Moto, Card
// ambas heredan de vehicle, estan obligadas a seguir las reglas semanticas del codigo 
// Tenemos 1 interz, IInsurable y la unica que esta obligada a imoplementar el contrato o contratos que definamos alli es Card


// herencia, modificadores de acceso, poliformismo,  solid


// Parte 1: SOLID (S, O, I, D), tienen como objetivo no repetir código y evitar errores en tiempo de ejecucion
// S -> Single Reponsability 
// "Una clase debe tener una sola razon de para cambiar"
// O Open/Closed
// "Abierto a extesion, cerrado a modificacion
// Liskov (ya hecho porque)
// Interface segregation
// "Ninguna clase debe ser obligada a depender de metodos que no usa"

// Dependency Inversion +
// "Los modulos de alto nivel no dependen de detalles; anmbos dependen de abstracciones"


// Parte 2;  try/ catch / finally

// 
RentaServiceMal rentaServicio = new RentaServiceMal(
    new CalculadoraRenta(), new ImpresoraRecibo(new Car("Toyota"), 10, 310m), new RegistroRentas()
);

