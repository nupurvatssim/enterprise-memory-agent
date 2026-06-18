namespace EnterpriseMemoryAgent.Models;

public record Document(
    string Id,
    string Title,
    string Project,
    string Type,
    string Content,
    string Author,
    string Date,
    List<string> Tags
);
