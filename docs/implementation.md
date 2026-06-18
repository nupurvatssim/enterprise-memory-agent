# Implementation Guide — .NET MCP Enterprise Knowledge Agent

## Prerequisites

- .NET 8 SDK (`dotnet --version` → 8.x)
- Claude Desktop or VS Code with GitHub Copilot (MCP support)
- Git

---

## Step 1: Project Scaffold

```bash
dotnet new console -n EnterpriseMemoryAgent -o src
cd src
dotnet add package ModelContextProtocol --prerelease
dotnet add package Microsoft.Extensions.Hosting
```

**`src/EnterpriseMemoryAgent.csproj`** (key settings):
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="ModelContextProtocol" Version="0.2.*-*" />
    <PackageReference Include="Microsoft.Extensions.Hosting" Version="8.*" />
  </ItemGroup>
</Project>
```

---

## Step 2: C# Model Classes (`src/Models/`)

### Document.cs
```csharp
public record Document(
    string Id, string Title, string Project, string Type,
    string Content, string Author, string Date, List<string> Tags
);
```

### Email.cs
```csharp
public record Email(
    string Id, string Subject, string From, List<string> To,
    string Project, string Body, string Date, List<string> Tags
);
```

### Meeting.cs
```csharp
public record Meeting(
    string Id, string Title, string Project, string Date,
    List<string> Attendees, string Summary,
    List<string> Decisions, List<string> Actions, List<string> Tags
);
```

### ActionItem.cs
```csharp
public record ActionItem(
    string Id, string Title, string Owner, string Project,
    string Due, string Status, string SourceMeeting
);
```

### Team.cs
```csharp
public record Team(
    string Id, string Name, string Lead,
    List<string> Members, List<string> Owns
);
```

---

## Step 3: DataLoader (`src/Services/DataLoader.cs`)

```csharp
using System.Text.Json;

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
```

---

## Step 4: Keyword Search Utility (`src/Utils/KeywordSearch.cs`)

```csharp
public static class KeywordSearch
{
    /// Returns true if ALL query terms appear (case-insensitive) in ANY of the provided fields.
    public static bool Matches(string query, params string?[] fields)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var haystack = string.Join(" ", fields.Where(f => f != null)).ToLowerInvariant();
        return terms.All(t => haystack.Contains(t.ToLowerInvariant()));
    }

    /// Counts how many query terms appear in the given fields (for ranking).
    public static int MatchCount(string query, params string?[] fields)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var haystack = string.Join(" ", fields.Where(f => f != null)).ToLowerInvariant();
        return terms.Count(t => haystack.Contains(t.ToLowerInvariant()));
    }
}
```

---

## Step 5: Knowledge Service (`src/Services/KnowledgeService.cs`)

```csharp
public class KnowledgeService(DataLoader data)
{
    public object SearchAll(string query, string? type, int topK)
    {
        var results = new List<object>();

        if (type is null or "document")
            results.AddRange(data.Documents
                .Where(d => KeywordSearch.Matches(query, d.Title, d.Content, string.Join(" ", d.Tags)))
                .Select(d => new { source = "document", d.Id, d.Title, d.Date, d.Project, summary = d.Content[..Math.Min(200, d.Content.Length)], d.Tags }));

        if (type is null or "email")
            results.AddRange(data.Emails
                .Where(e => KeywordSearch.Matches(query, e.Subject, e.Body, string.Join(" ", e.Tags)))
                .Select(e => new { source = "email", e.Id, title = e.Subject, e.Date, e.Project, summary = e.Body[..Math.Min(200, e.Body.Length)], e.Tags }));

        if (type is null or "meeting")
            results.AddRange(data.Meetings
                .Where(m => KeywordSearch.Matches(query, m.Title, m.Summary, string.Join(" ", m.Tags)))
                .Select(m => new { source = "meeting", m.Id, m.Title, m.Date, m.Project, summary = m.Summary, m.Tags }));

        if (type is null or "action")
            results.AddRange(data.Actions
                .Where(a => KeywordSearch.Matches(query, a.Title, a.Owner, a.Project))
                .Select(a => new { source = "action", a.Id, title = a.Title, date = a.Due, a.Project, summary = $"Owner: {a.Owner} | Status: {a.Status}", tags = new[] { a.Status } }));

        return results
            .OrderByDescending(r => KeywordSearch.MatchCount(query, r.ToString()))
            .Take(topK)
            .ToList();
    }

    public object SearchDecisions(string query, string? project, string? from)
    {
        var fromDate = from is not null ? DateTime.Parse(from) : (DateTime?)null;

        var docDecisions = data.Documents
            .Where(d => d.Tags.Contains("decision", StringComparer.OrdinalIgnoreCase))
            .Where(d => project is null || d.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(d => fromDate is null || DateTime.Parse(d.Date) >= fromDate)
            .Where(d => KeywordSearch.Matches(query, d.Title, d.Content))
            .Select(d => new { source = "document", d.Id, d.Title, d.Date, d.Project, d.Author, summary = d.Content[..Math.Min(300, d.Content.Length)] });

        var meetingDecisions = data.Meetings
            .Where(m => project is null || m.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(m => fromDate is null || DateTime.Parse(m.Date) >= fromDate)
            .SelectMany(m => m.Decisions
                .Where(dec => KeywordSearch.Matches(query, dec))
                .Select(dec => new { source = "meeting", id = m.Id, title = m.Title, date = m.Date, project = m.Project, author = string.Join(", ", m.Attendees), summary = dec }));

        return docDecisions.Cast<object>()
            .Concat(meetingDecisions)
            .OrderByDescending(r => r.GetType().GetProperty("date")?.GetValue(r))
            .ToList();
    }

    public object SearchApprovals(string query, string? status, string? project)
    {
        var approvalKeywords = new[] { "approved", "rejected", "approval", "denied" };

        var emailApprovals = data.Emails
            .Where(e => approvalKeywords.Any(k => e.Tags.Contains(k, StringComparer.OrdinalIgnoreCase) || e.Body.Contains(k, StringComparison.OrdinalIgnoreCase)))
            .Where(e => project is null || e.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(e => status is null || e.Tags.Contains(status, StringComparer.OrdinalIgnoreCase))
            .Where(e => KeywordSearch.Matches(query, e.Subject, e.Body))
            .Select(e => new { source = "email", e.Id, title = e.Subject, e.Date, e.Project, e.From, summary = e.Body[..Math.Min(300, e.Body.Length)], e.Tags });

        return emailApprovals.OrderByDescending(e => e.Date).Cast<object>().ToList();
    }

    public object GetProjectTimeline(string projectId, string? from, string? to)
    {
        var fromDate = from is not null ? DateTime.Parse(from) : (DateTime?)null;
        var toDate   = to   is not null ? DateTime.Parse(to)   : (DateTime?)null;

        bool InRange(string dateStr)
        {
            var d = DateTime.Parse(dateStr);
            return (fromDate is null || d >= fromDate) && (toDate is null || d <= toDate);
        }

        var events = new List<object>();

        events.AddRange(data.Documents
            .Where(d => d.Project.Equals(projectId, StringComparison.OrdinalIgnoreCase) && InRange(d.Date))
            .Select(d => new { type = "document", d.Id, d.Title, d.Date, d.Author, d.Tags }));

        events.AddRange(data.Meetings
            .Where(m => m.Project.Equals(projectId, StringComparison.OrdinalIgnoreCase) && InRange(m.Date))
            .Select(m => new { type = "meeting", m.Id, m.Title, m.Date, author = string.Join(", ", m.Attendees), tags = m.Tags }));

        events.AddRange(data.Emails
            .Where(e => e.Project.Equals(projectId, StringComparison.OrdinalIgnoreCase) && InRange(e.Date))
            .Select(e => new { type = "email", e.Id, title = e.Subject, e.Date, author = e.From, tags = e.Tags }));

        return events.OrderBy(e => e.GetType().GetProperty("Date")?.GetValue(e)).ToList();
    }

    public object GetPendingActions(string? owner, string? project, string? dueBefore)
    {
        var dueBeforeDate = dueBefore is not null ? DateTime.Parse(dueBefore) : (DateTime?)null;

        return data.Actions
            .Where(a => a.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))
            .Where(a => owner   is null || a.Owner.Equals(owner, StringComparison.OrdinalIgnoreCase))
            .Where(a => project is null || a.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(a => dueBeforeDate is null || DateTime.Parse(a.Due) <= dueBeforeDate)
            .OrderBy(a => a.Due)
            .ToList();
    }
}
```

---

## Step 6: MCP Tool Registration (`src/Tools/EnterpriseKnowledgeTools.cs`)

```csharp
using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class EnterpriseKnowledgeTools
{
    [McpServerTool, Description("Full-text search across all enterprise knowledge (documents, emails, meetings, actions)")]
    public static object SearchEnterpriseKnowledge(
        KnowledgeService svc,
        [Description("Search keywords")] string query,
        [Description("Optional: document, email, meeting, action")] string? type = null,
        [Description("Max results to return")] int top_k = 10)
        => svc.SearchAll(query, type, top_k);

    [McpServerTool, Description("Search for decisions made in documents, emails, or meetings")]
    public static object SearchDecisions(
        KnowledgeService svc,
        [Description("Search keywords")] string query,
        [Description("Optional project ID filter")] string? project = null,
        [Description("Optional ISO date — return decisions on or after this date")] string? from = null)
        => svc.SearchDecisions(query, project, from);

    [McpServerTool, Description("Search for approvals or rejections across emails and meetings")]
    public static object SearchApprovals(
        KnowledgeService svc,
        [Description("Search keywords")] string query,
        [Description("Optional: approved, rejected, pending")] string? status = null,
        [Description("Optional project ID filter")] string? project = null)
        => svc.SearchApprovals(query, status, project);

    [McpServerTool, Description("Get the chronological timeline of events for a project")]
    public static object GetProjectTimeline(
        KnowledgeService svc,
        [Description("Project ID (e.g. project-atlas)")] string project_id,
        [Description("Optional ISO start date")] string? from = null,
        [Description("Optional ISO end date")] string? to = null)
        => svc.GetProjectTimeline(project_id, from, to);

    [McpServerTool, Description("Get pending action items, optionally filtered by owner or project")]
    public static object GetPendingActions(
        KnowledgeService svc,
        [Description("Filter by owner email")] string? owner = null,
        [Description("Filter by project ID")] string? project = null,
        [Description("Only show items due before this ISO date")] string? due_before = null)
        => svc.GetPendingActions(owner, project, due_before);
}
```

---

## Step 7: Program.cs (Entry Point)

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var dataPath = Environment.GetEnvironmentVariable("DATA_PATH")
    ?? Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "data");

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(new DataLoader(dataPath));
builder.Services.AddSingleton<KnowledgeService>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
```

---

## Running the Server

```bash
# From the src/ directory
dotnet run

# Expected output:
# Enterprise Knowledge MCP server started (stdio)
```

## Build for Distribution

```bash
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish
```
