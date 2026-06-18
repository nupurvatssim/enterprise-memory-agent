namespace EnterpriseMemoryAgent.Models;

public record Email(
    string Id,
    string Subject,
    string From,
    List<string> To,
    string Project,
    string Body,
    string Date,
    List<string> Tags
);
