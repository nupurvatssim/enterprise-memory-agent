namespace EnterpriseMemoryAgent.Models;

public record Meeting(
    string Id,
    string Title,
    string Project,
    string Date,
    List<string> Attendees,
    string Summary,
    List<string> Decisions,
    List<string> Actions,
    List<string> Tags
);
