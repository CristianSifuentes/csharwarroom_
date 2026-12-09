public class OperationResult<T>
{
    // si MessageList.Count == 0, entonces Success es true,
    // si MessageList.Count > 0, entonces Success es false.
    public bool Success => MessageList.Count == 0;
    public List<string> MessageList { get; } 
         = new List<string>();

    public T? Response { get; private set; }

    public void AddMessage(string message) => MessageList.Add(message);

    public void SetSuccessResponse(T response) => Response = response;
    
}