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

foreach (var number in Numbers(10))
{
    Console.WriteLine("number: " + number);
}