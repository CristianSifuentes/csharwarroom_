public class StreamService
{
    public IEnumerable<T> StreamResults<T>(IEnumerable<T> ids)
    {
        foreach (var id in ids)
        {
            // Simulate some processing or data retrieval
            yield return id;
        }
    }   

}