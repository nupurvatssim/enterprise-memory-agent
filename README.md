# Enterprise Memory Agent — .NET MCP Server

A **.NET 9 MCP (Model Context Protocol) server** that exposes enterprise knowledge stored in local JSON files as callable AI tools. Works with Claude Desktop, VS Code Copilot, and any MCP-compatible AI client.

## Tools

| Tool | Description |
|------|-------------|
| `search_enterprise_knowledge` | Full-text search across documents, emails, meetings, and actions |
| `search_decisions` | Find decisions recorded in documents and meeting notes |
| `search_approvals` | Find approvals and rejections across emails and meetings |
| `get_project_timeline` | Chronological timeline of events for a project |
| `get_pending_actions` | Open action items, filterable by owner or project |

## Quickstart

**Prerequisites:** .NET 9 SDK

```bash
git clone <repo-url>
cd enterprise-memory-agent
dotnet run --project src/
```

The server runs on **stdio** and is ready for MCP client connections.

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

Add to `.vscode/mcp.json`:

```json
{
  "servers": {
    "enterprise-knowledge": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "${workspaceFolder}/../enterprise-memory-agent/src"],
      "env": {
        "DATA_PATH": "${workspaceFolder}/../enterprise-memory-agent/data"
      }
    }
  }
}
```

## Data Files

All knowledge is stored in `data/` as plain JSON:

| File | Contents |
|------|----------|
| `documents.json` | Architecture decisions, standards, guides |
| `emails.json` | Approval emails, action requests, communications |
| `meetings.json` | Meeting notes, decisions, assigned actions |
| `actions.json` | Action items with owner, due date, and status |
| `teams.json` | Team membership, leads, and owned projects |

Add records to any JSON file — changes are picked up on next server start.

## Project Structure

```
enterprise-memory-agent/
├── src/
│   ├── Program.cs
│   ├── Models/          # Document, Email, Meeting, ActionItem, Team, SearchResult
│   ├── Services/        # DataLoader, KnowledgeService
│   ├── Tools/           # EnterpriseKnowledgeTools (MCP tool handlers)
│   └── Utils/           # KeywordSearch
├── data/                # JSON knowledge files
└── docs/                # Architecture, implementation, demo script
```
