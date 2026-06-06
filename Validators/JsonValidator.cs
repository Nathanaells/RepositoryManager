namespace RepositoryManager.Validators;

using RepositoryManager.Enums;
using RepositoryManager.Interfaces;
public class JsonValidator : IContentValidator
{
    public bool CanHandle(ContentType type)
    {
        return type == ContentType.Json;
    }

    public bool Validate(string content)
    {
        return true;
    }
}