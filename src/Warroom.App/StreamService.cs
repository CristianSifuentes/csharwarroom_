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

    public IList<T> GetResults<T>(IEnumerable<T> ids)
    {
        var results = new List<T>();
        foreach (var id in ids)
        {
            // Simulate some processing or data retrieval
            results.Add(id);
        }
        return results;
    }

}