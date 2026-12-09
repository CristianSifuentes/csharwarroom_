public class LazyNumberGenerator
{
    // No ejecuta el bucle al llamarse; entrega un número a la vez cuando el foreach lo pide.
    public IEnumerable<int> GetNumbers(int param1)
    {
        for (int i = 0; i <= param1; i += 2)
        {
            yield return i;
        }
    }
}