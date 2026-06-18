namespace EnterpriseMemoryAgent.Models;

/// <summary>Unified search result returned by all knowledge service methods.</summary>
public record SearchResult(
    string Source,
    string Id,
    string Title,
    string Date,
    string Project,
    string Author,
    string Summary,
    List<string> Tags
);

public record TimelineEvent(
    string Type,
    string Id,
    string Title,
    string Date,
    string Author,
    List<string> Tags
);
