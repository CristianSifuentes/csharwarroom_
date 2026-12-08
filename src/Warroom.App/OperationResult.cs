public class OperationResult<T>
{
    public bool Success => Errors.Count == 0;
    public List<string> Errors { get; } 
         = new List<string>();

    public T? Response { get; private set; }

    public void AddMessage(string message) => Errors.Add(message);

    public void SetSuccessResponse(T response) => Response = response;
    
}