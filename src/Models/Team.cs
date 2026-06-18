namespace EnterpriseMemoryAgent.Models;

public record Team(
    string Id,
    string Name,
    string Lead,
    List<string> Members,
    List<string> Owns
);
