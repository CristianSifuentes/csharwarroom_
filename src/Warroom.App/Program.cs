//Console.WriteLine("Hello, World!");

// IEnumerable es una interfaz que representa 
// una secuencia de elementos que puedes recorrer uno por uno.
// Se puede usar con foreach y con consultas LINQ.
IEnumerable<int> Numbers(int param1)
{
    for (int i = 0; i <= param1; i += 2)
    {
        yield return i;
    
    }
    //return null;
}



// el codigo dentro del iterador  no corre al llamada Numbers
//, sino cuando el foreach empieza a pedir valores.

// foreach (var number in Numbers(10))
// {
//     // El cuerpo del metodo no recorre al llamarlo, avanza paso a paso en cada MoveNext() del foreach, hasta que se acaben los elementos.
//     Console.WriteLine("number: " + number);
// }


/*
Esta instrucción nos permite devolver elementos uno por uno sin tener que cargar toda la colección en memoria. Esto se conoce como "iteración perezosa" o "lazy loading", ya que los elementos solo se generan cuando los necesitamos.
*/
/*Pausan la ejecución del iterador hasta que se solicite el siguiente elemento*/


//Todo el bucle corre al invocar el método, incluso si nunca recorres el resultado.

NumberGenerator generator = new NumberGenerator();
List<int> numbers = generator.GetNumbers(10);
// foreach (var number in numbers)
// {
//     Console.WriteLine("number from GetNumbers: " + number);
// }

// Perezoso vs materializado: 
//La diferencia principal entre 
// IEnumerable y List es que IEnumerable 
// permite la iteración perezosa, 
// mientras que List almacena 
// todos los elementos en memoria. 
// Esto significa que con IEnumerable, 
// los elementos se generan bajo demanda,
//  mientras que con List, todos los elementos se crean 
// y almacenan en memoria de una vez.


var service = new StreamService();
int [] ids = new [] { 1, -5, 2, 3, 4};


var primerosDos 
= service.StreamResults(ids)
    .Where(id => id > 0)
    .Take(2);



foreach (var id in primerosDos)
{
    Console.WriteLine("id: " + id);
}

var todos
= service.GetResults(ids)
    .Where(id => id > 0);
   

foreach (var id in todos)
{
    Console.WriteLine("id: " + id);
}



