namespace RepositoryManager.Storage;

using System.Collections.Concurrent;
using RepositoryManager.Interfaces;
using RepositoryManager.Models;


public class InMemoryStorage : IStorage
{
    private readonly ConcurrentDictionary<string, RepositoryItem>
        _items = new();

    public bool Add(RepositoryItem item)
    {
        return _items.TryAdd(item.Name, item);
    }

    public RepositoryItem Get(string itemName)
    {
        return _items[itemName];
    }

    public bool Remove(string itemName)
    {
        return _items.TryRemove(itemName, out _);
    }
}