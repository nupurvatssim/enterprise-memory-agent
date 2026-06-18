# Architecture — .NET MCP Enterprise Knowledge Agent

## High-Level Overview

```
┌─────────────────────────────────────────────────────────────┐
│                       AI Client Layer                        │
│      Claude Desktop      |      VS Code Copilot Chat        │
└──────────────────────────┬──────────────────────────────────┘
                           │  MCP Protocol (stdio)
                           │  JSON-RPC 2.0
┌──────────────────────────▼──────────────────────────────────┐
│           Enterprise Knowledge MCP Server (.NET 8)          │
│                                                             │
│  ┌─────────────────────┐   ┌─────────────────────────────┐  │
│  │     Tool Registry    │   │       MCP SDK Handler       │  │
│  │                     │   │  - tools/list               │  │
│  │  search_enterprise_ │   │  - tools/call               │  │
│  │  knowledge          │   │  - initialize / ping        │  │
│  │  search_decisions   │   └─────────────────────────────┘  │
│  │  search_approvals   │                                     │
│  │  get_project_       │                                     │
│  │  timeline           │                                     │
│  │  get_pending_       │                                     │
│  │  actions            │                                     │
│  └──────────┬──────────┘                                     │
│             │                                               │
│  ┌──────────▼──────────────────────────────────────────┐   │
│  │              Knowledge Service (C#)                  │   │
│  │  - KeywordSearch.Search(query, fields)               │   │
│  │  - Filter by type, project, date, status, owner     │   │
│  │  - Result ranking (match count, date desc)          │   │
│  └──────────┬──────────────────────────────────────────┘   │
│             │                                               │
│  ┌──────────▼──────────────────────────────────────────┐   │
│  │              DataLoader (startup, in-memory)         │   │
│  │  documents[]  emails[]  meetings[]                   │   │
│  │  actions[]    teams[]                                │   │
│  └──────────┬──────────────────────────────────────────┘   │
└─────────────│───────────────────────────────────────────────┘
              │  File.ReadAllText / JsonSerializer
┌─────────────▼───────────────────────────────────────────────┐
│                    Local JSON Data Files                     │
│   data/documents.json   data/emails.json                    │
│   data/meetings.json    data/actions.json                   │
│   data/teams.json                                           │
└─────────────────────────────────────────────────────────────┘
```

---

## Component Breakdown

### 1. MCP Server (Program.cs)
- Registered via `AddMcpServer()` builder extension from the .NET MCP SDK
- Transport: `UseStdioServerTransport()` for Claude Desktop / VS Code
- All tools decorated with `[McpServerTool]` attribute
- Startup: loads all JSON data into memory, then starts listening

### 2. Tool Handlers
Each tool is a static method in a `[McpServerToolType]` class:

```
EnterpriseKnowledgeTools
 ├── SearchEnterpriseKnowledge(query, top_k?, type?)
 ├── SearchDecisions(query, project?, from?)
 ├── SearchApprovals(query, status?, project?)
 ├── GetProjectTimeline(project_id, from?, to?)
 └── GetPendingActions(owner?, project?, due_before?)
```

### 3. Knowledge Service
Core search and filter logic — completely decoupled from MCP:

```csharp
public class KnowledgeService
{
    // Full-text keyword search across all data
    public IEnumerable<SearchResult> Search(string query, string? type = null, int topK = 10);

    // Decisions: documents/emails/meetings with type=="decision" tag
    public IEnumerable<SearchResult> SearchDecisions(string query, string? project, DateTime? from);

    // Approvals: records with "approved" or "rejected" in tags or content
    public IEnumerable<SearchResult> SearchApprovals(string query, string? status, string? project);

    // Timeline: all events for a project, sorted by date
    public IEnumerable<TimelineEvent> GetProjectTimeline(string projectId, DateTime? from, DateTime? to);

    // Pending actions: status == "pending", optional filters
    public IEnumerable<ActionItem> GetPendingActions(string? owner, string? project, DateTime? dueBefore);
}
```

### 4. DataLoader
Runs once at application startup:

```csharp
public class DataLoader
{
    public List<Document> Documents { get; }
    public List<Email>    Emails    { get; }
    public List<Meeting>  Meetings  { get; }
    public List<ActionItem> Actions { get; }
    public List<Team>     Teams     { get; }

    public DataLoader(string dataPath)
    {
        Documents = Load<Document>("documents.json");
        Emails    = Load<Email>("emails.json");
        Meetings  = Load<Meeting>("meetings.json");
        Actions   = Load<ActionItem>("actions.json");
        Teams     = Load<Team>("teams.json");
    }
}
```

### 5. Keyword Search Utility
Simple, dependency-free text matching:

```csharp
public static class KeywordSearch
{
    // Returns true if ALL terms appear (case-insensitive) in any of the given fields
    public static bool Matches(string query, params string[] fields)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var text  = string.Join(" ", fields).ToLowerInvariant();
        return terms.All(t => text.Contains(t.ToLowerInvariant()));
    }
}
```

---

## Data Flow: `search_decisions`

```
AI: "What decisions were made about the API gateway?"
  │
  ▼
Claude calls tool: search_decisions({
  query: "API gateway",
  project: "project-atlas"
})
  │
  ▼
MCP Server receives CallTool request
  │
  ▼
KnowledgeService.SearchDecisions("API gateway", "project-atlas", null)
  │
  ├── Filter Documents where tags contains "decision" AND project matches
  ├── Filter Emails where tags contains "decision" AND project matches
  ├── Filter Meeting.decisions[] where text matches query
  │
  ├── Run KeywordSearch.Matches("API gateway", title, content) on each
  │
  └── Rank by match count desc, then date desc
  │
  ▼
Return JSON array:
[
  {
    "type": "document",
    "id": "doc-001",
    "title": "API Gateway Architecture Decision",
    "date": "2025-11-10",
    "summary": "We will use Azure API Management...",
    "project": "project-atlas"
  }
]
```

## Data Flow: `get_pending_actions`

```
AI: "What are Bob's pending action items?"
  │
  ▼
Claude calls tool: get_pending_actions({
  owner: "bob@contoso.com"
})
  │
  ▼
KnowledgeService.GetPendingActions("bob@contoso.com", null, null)
  │
  ├── Filter Actions where status == "pending"
  ├── Filter where owner == "bob@contoso.com"
  └── Sort by due date asc (soonest first)
  │
  ▼
Return JSON array:
[
  {
    "id": "action-001",
    "title": "Create APIM proof-of-concept",
    "owner": "bob@contoso.com",
    "due": "2025-12-15",
    "project": "project-atlas",
    "source_meeting": "meet-001"
  }
]
```

---

## Project Structure

```
enterprise-memory-agent/
├── src/
│   ├── Program.cs                  # MCP server startup
│   ├── Tools/
│   │   └── EnterpriseKnowledgeTools.cs  # All 5 [McpServerTool] methods
│   ├── Services/
│   │   ├── KnowledgeService.cs     # Search & filter logic
│   │   └── DataLoader.cs           # JSON file loading
│   ├── Models/
│   │   ├── Document.cs
│   │   ├── Email.cs
│   │   ├── Meeting.cs
│   │   ├── ActionItem.cs
│   │   └── Team.cs
│   └── Utils/
│       └── KeywordSearch.cs
├── data/
│   ├── documents.json
│   ├── emails.json
│   ├── meetings.json
│   ├── actions.json
│   └── teams.json
├── docs/
├── EnterpriseMemoryAgent.sln
└── README.md
```

---

## Claude Desktop Configuration

Add to `%APPDATA%\Claude\claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "enterprise-knowledge": {
      "command": "dotnet",
      "args": ["run", "--project", "C:\\repos\\enterprise-memory-agent\\src"],
      "env": {
        "DATA_PATH": "C:\\repos\\enterprise-memory-agent\\data"
      }
    }
  }
}
```

## VS Code Copilot Configuration

Add to `.vscode/mcp.json` in your workspace:

```json
{
  "servers": {
    "enterprise-knowledge": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "${workspaceFolder}/../enterprise-memory-agent/src"]
    }
  }
}
```
