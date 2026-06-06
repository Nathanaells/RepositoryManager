namespace RepositoryManager.Models;

using RepositoryManager.Enums;

public class RepositoryItem
{
    public string Name { get; set; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public ContentType ContentType { get; init; }
}