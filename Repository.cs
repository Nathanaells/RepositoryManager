namespace RepositoryManager;

using RepositoryManager.Enums;
using RepositoryManager.ExceptionHandler;
using RepositoryManager.Interfaces;
using RepositoryManager.Models;

public class Repository : IRepositoryManager
{
    private readonly IStorage _storage;

    private readonly IEnumerable<IContentValidator>
        _validators;

    public Repository(
        IStorage storage,
        IEnumerable<IContentValidator> validators)
    {
        _storage = storage;
        _validators = validators;
    }

    public void Initialize()
    {
    }

    public void Register(
        string itemName,
        string itemContent,
        int itemType)
    {
        if (!Enum.IsDefined(
                typeof(ContentType),
                itemType))
        {
            throw new InvalidOperationException(
                "Unsupported content type.");
        }

        ContentType type = (ContentType)itemType;

        IContentValidator? validator =
            _validators.FirstOrDefault(
                x => x.CanHandle(type));

        if (validator == null)
        {
            throw new InvalidOperationException(
                "No validator found for the specified content type.");
        }

        if (!validator.Validate(itemContent))
        {
            throw new InvalidOperationException(
                "Validation failed.");
        }

        RepositoryItem item = new RepositoryItem
        {
            Name = itemName,
            Content = itemContent,
            ContentType = type
        };

        if (!_storage.Add(item))
        {
            throw new DuplicateItemException(
                itemName);
        }
    }

    public string Retrieve(string itemName)
    {
        RepositoryItem? item = _storage.Get(itemName);

        if (item == null)
        {
            throw new ItemNotFoundException(
                itemName);
        }

        return item.Content;
    }

    public int GetType(string itemName)
    {
        RepositoryItem? item = _storage.Get(itemName);

        if (item == null)
        {
            throw new ItemNotFoundException(
                itemName);
        }

        return (int)item.ContentType;
    }

    public void Deregister(string itemName)
    {
        if (!_storage.Remove(itemName))
        {
            throw new ItemNotFoundException(
                itemName);
        }
    }
}