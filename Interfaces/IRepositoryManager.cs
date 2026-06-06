namespace RepositoryManager.Interfaces;

public interface IRepositoryManager
{
    public void Initialize();

    public void Register(
        string itemName,
        string itemContent,
        int itemType);

    public string Retrieve(string itemName);

    public int GetType(string itemName);

    public void Deregister(string itemName);
}