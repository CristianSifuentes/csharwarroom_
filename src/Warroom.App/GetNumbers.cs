public class NumberGenerator
{
    public  List<int> GetNumbers(int param1)
    {
        List<int> numbers = new List<int>();
        for (int i = 0; i <= param1; i += 2)
        {
                numbers.Add(i);
        }
        return numbers;
    }

}

