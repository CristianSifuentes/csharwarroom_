public class StreamService
{
    /*
    Func<int, T> resolver se lee como:
     "una variable llamada resolver que guarda
     una función (delegado) que recibe un int 
     y devuelve un T."
    */

    /*
    where T : class
    
    */
    
    public IEnumerable<OperationResult<T>> StreamResults<T>
    (
        IEnumerable<int> ids, 
        Func<int, T> resolver) where T : class
    
    {
        foreach (var id in ids)
        {
            var result = new OperationResult<T>();
            // Simulate some processing or data retrieval


            if (id <= 0)
            {
                result.AddMessage($"Invalid ID: {id}");
                yield return result;
                continue;
            }
            result.SetSuccessResponse(resolver(id));
            yield return result;
       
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