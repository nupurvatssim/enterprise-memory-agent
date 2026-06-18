namespace EnterpriseMemoryAgent.Models;

public record ActionItem(
    string Id,
    string Title,
    string Owner,
    string Project,
    string Due,
    string Status,
    string SourceMeeting
);
