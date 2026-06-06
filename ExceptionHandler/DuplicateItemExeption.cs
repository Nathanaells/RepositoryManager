namespace RepositoryManager.ExceptionHandler;

public class DuplicateItemException
    : Exception
{
    public DuplicateItemException(string itemName)
        : base($"Item '{itemName}' already exists.")
    {
    }
}