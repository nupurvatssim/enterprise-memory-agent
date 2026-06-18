# Task Breakdown — .NET MCP Enterprise Knowledge Agent

## Hackathon Deliverables

### Must-Have (MVP)

| ID | Task | Est. Time |
|----|------|-----------|
| T1 | Create .NET 8 console app, add MCP SDK for .NET NuGet package | 30 min |
| T2 | Define JSON schema and create sample data files (documents, emails, meetings, teams, actions) | 1 h |
| T3 | Implement `DataLoader` service — reads and deserialises all JSON files at startup | 1 h |
| T4 | Implement `search_enterprise_knowledge` tool — full-text search across all data types | 1.5 h |
| T5 | Implement `search_decisions` tool — filter documents/emails tagged as decisions | 1 h |
| T6 | Implement `search_approvals` tool — filter records tagged as approved/rejected | 1 h |
| T7 | Implement `get_project_timeline` tool — return timeline events for a given project | 1 h |
| T8 | Implement `get_pending_actions` tool — return open action items, optionally filtered by owner | 1 h |
| T9 | Register all tools with MCP server, wire up stdio transport | 30 min |
| T10 | Connect MCP server to Claude Desktop or VS Code Copilot and smoke test | 1 h |
| T11 | Seed realistic demo data (Contoso project scenario) | 1 h |

### Should-Have (Polish)

| ID | Task | Est. Time |
|----|------|-----------|
| T12 | Case-insensitive keyword search with multi-term AND/OR support | 1 h |
| T13 | Result ranking by date (newest first) and relevance (match count) | 1 h |
| T14 | `get_team_info` tool — return members, roles, and ownership for a team | 45 min |
| T15 | Pagination support (top_k / offset) on search tools | 30 min |
| T16 | Pretty JSON response formatting for AI readability | 30 min |

### Nice-to-Have (Stretch)

| ID | Task | Est. Time |
|----|------|-----------|
| T17 | File watcher — hot-reload JSON data without server restart | 1.5 h |
| T18 | MCP resource exposing raw JSON files as browsable resources | 1 h |
| T19 | Simple HTML dashboard showing all data (read-only) | 2 h |
| T20 | CLI tool to add action items and decisions from terminal | 1.5 h |

---

## MCP Tools Specification

### `search_enterprise_knowledge`
Searches across all data sources: documents, emails, meetings, teams, actions.

```json
{
  "name": "search_enterprise_knowledge",
  "description": "Full-text search across all enterprise knowledge (documents, emails, meetings, action items)",
  "inputSchema": {
    "type": "object",
    "properties": {
      "query":    { "type": "string", "description": "Search keywords" },
      "top_k":   { "type": "integer", "default": 10 },
      "type":    { "type": "string", "enum": ["document","email","meeting","action","team"], "description": "Optional: filter by data type" }
    },
    "required": ["query"]
  }
}
```

### `search_decisions`
Returns records explicitly tagged as decisions.

```json
{
  "name": "search_decisions",
  "description": "Search for decisions made in documents, emails, or meetings",
  "inputSchema": {
    "type": "object",
    "properties": {
      "query":   { "type": "string" },
      "project": { "type": "string", "description": "Optional project filter" },
      "from":    { "type": "string", "description": "ISO date filter: decisions on or after this date" }
    },
    "required": ["query"]
  }
}
```

### `search_approvals`
Returns approval records (approved or rejected), optionally filtered by status.

```json
{
  "name": "search_approvals",
  "description": "Search for approvals or rejections across meetings and emails",
  "inputSchema": {
    "type": "object",
    "properties": {
      "query":   { "type": "string" },
      "status":  { "type": "string", "enum": ["approved", "rejected", "pending"] },
      "project": { "type": "string" }
    },
    "required": ["query"]
  }
}
```

### `get_project_timeline`
Returns chronological events for a specific project.

```json
{
  "name": "get_project_timeline",
  "description": "Get the timeline of events, decisions, and milestones for a project",
  "inputSchema": {
    "type": "object",
    "properties": {
      "project_id": { "type": "string" },
      "from":       { "type": "string", "description": "ISO date start filter" },
      "to":         { "type": "string", "description": "ISO date end filter" }
    },
    "required": ["project_id"]
  }
}
```

### `get_pending_actions`
Returns open (incomplete) action items.

```json
{
  "name": "get_pending_actions",
  "description": "Get pending action items, optionally filtered by owner or project",
  "inputSchema": {
    "type": "object",
    "properties": {
      "owner":   { "type": "string", "description": "Filter by assigned person" },
      "project": { "type": "string" },
      "due_before": { "type": "string", "description": "ISO date — only show items due before this date" }
    }
  }
}
```

---

## Sprint Plan (24-Hour Hackathon)

| Hour | Activity |
|------|----------|
| 0-1  | Project scaffold, NuGet packages, folder structure |
| 1-3  | JSON schema design + create all sample data files |
| 3-5  | DataLoader service + deserialization models |
| 5-8  | Implement search_enterprise_knowledge + search_decisions |
| 8-10 | Implement search_approvals + get_project_timeline |
| 10-11| Implement get_pending_actions |
| 11-13| MCP server wiring, stdio transport, tool registration |
| 13-15| Claude Desktop / VS Code integration + smoke test |
| 15-17| Seed realistic demo data, end-to-end test |
| 17-20| Polish: ranking, pagination, pretty output |
| 20-22| Demo rehearsal, fix last bugs |
| 22-24| Slides, README, final submission |
