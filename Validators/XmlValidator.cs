using RepositoryManager.Enums;
using RepositoryManager.Interfaces;

namespace RepositoryManager.Validators;

public class XmlValidator : IContentValidator
{
    public bool CanHandle(ContentType type)
    {
        return type == ContentType.Xml;
    }

    public bool Validate(string content)
    {
        return true;
    }
}