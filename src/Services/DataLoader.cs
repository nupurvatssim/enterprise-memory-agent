using System.Text.Json;
using EnterpriseMemoryAgent.Models;

namespace EnterpriseMemoryAgent.Services;

public class DataLoader
{
    private static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    public List<Document>   Documents { get; }
    public List<Email>      Emails    { get; }
    public List<Meeting>    Meetings  { get; }
    public List<ActionItem> Actions   { get; }
    public List<Team>       Teams     { get; }

    public DataLoader(string dataPath)
    {
        Documents = Load<Document>(dataPath, "documents.json");
        Emails    = Load<Email>(dataPath, "emails.json");
        Meetings  = Load<Meeting>(dataPath, "meetings.json");
        Actions   = Load<ActionItem>(dataPath, "actions.json");
        Teams     = Load<Team>(dataPath, "teams.json");
    }

    private static List<T> Load<T>(string dataPath, string fileName)
    {
        var path = Path.Combine(dataPath, fileName);
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json, Opts) ?? [];
    }
}
