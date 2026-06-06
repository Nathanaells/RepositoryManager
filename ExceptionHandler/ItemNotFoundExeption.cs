namespace RepositoryManager.ExceptionHandler;

public class ItemNotFoundException
    : Exception
{
    public ItemNotFoundException(string itemName)
        : base($"Item '{itemName}' not found.")
    {
    }
}