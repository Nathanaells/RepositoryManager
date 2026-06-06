namespace RepositoryManager.Interfaces;

using RepositoryManager.Models;


public interface IStorage
{
    bool Add(RepositoryItem item);
    RepositoryItem Get(string itemName);
    bool Remove(string itemName);
}