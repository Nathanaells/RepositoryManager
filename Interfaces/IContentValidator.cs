namespace RepositoryManager.Interfaces;

using RepositoryManager.Enums;

public interface IContentValidator
{
    bool CanHandle(ContentType type);

    bool Validate(string content);
}