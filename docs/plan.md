# Project Plan — .NET MCP Enterprise Knowledge Agent

## Summary

A 24-hour hackathon project to build a .NET 8 MCP server that exposes enterprise knowledge (stored as local JSON files) as callable AI tools. AI clients like Claude Desktop and VS Code Copilot can query decisions, approvals, timelines, and action items in real time — with no external dependencies required.

---

## Milestones

### Milestone 1: Foundation (Hour 0-3)
- [ ] .NET 8 console app created (`dotnet new console`)
- [ ] `ModelContextProtocol` NuGet package added
- [ ] Folder structure in place: `src/`, `data/`, `docs/`
- [ ] JSON schema finalised for all 5 data types
- [ ] Sample JSON files created with 5+ records each
- [ ] C# model classes generated matching JSON schema

### Milestone 2: Data Layer (Hour 3-6)
- [ ] `DataLoader` service reads all JSON files at startup
- [ ] In-memory collections populated (no DB required)
- [ ] `KeywordSearch` utility: case-insensitive multi-field text search
- [ ] Unit-testable: data layer is pure C# with no MCP coupling

### Milestone 3: MCP Tools (Hour 6-12)
- [ ] `search_enterprise_knowledge` implemented and tested
- [ ] `search_decisions` implemented and tested
- [ ] `search_approvals` implemented and tested
- [ ] `get_project_timeline` implemented and tested
- [ ] `get_pending_actions` implemented and tested
- [ ] All tools registered with MCP server

### Milestone 4: Integration (Hour 12-16)
- [ ] MCP server running via stdio transport
- [ ] Tools visible in Claude Desktop or VS Code tool list
- [ ] All 5 tools callable end-to-end from AI client
- [ ] Realistic Contoso demo data loaded (20+ records)

### Milestone 5: Demo Ready (Hour 16-24)
- [ ] Demo script rehearsed (5-minute flow)
- [ ] All acceptance criteria verified
- [ ] README with quickstart (3 commands to run)
- [ ] Architecture diagram ready for slides

---

## Technology Choices

| Concern | Choice | Rationale |
|---------|--------|-----------|
| Language / Runtime | C# / .NET 8 | Official MCP SDK available, strongly typed, fast startup |
| MCP SDK | `ModelContextProtocol` NuGet | Official .NET MCP SDK, stdio support |
| Data storage | Local JSON files | Zero infrastructure, version-controllable, hackathon-friendly |
| Search | In-memory keyword matching | Simple, no dependencies, sufficient for structured enterprise data |
| Serialisation | `System.Text.Json` | Built-in to .NET, no extra packages |
| Test runner | `dotnet test` + xUnit | Standard .NET testing |

---

## Data Model Overview

### documents.json
```json
[
  {
    "id": "doc-001",
    "title": "API Gateway Architecture Decision",
    "project": "project-atlas",
    "type": "decision",
    "content": "We will use Azure API Management for all public-facing APIs...",
    "author": "alice@contoso.com",
    "date": "2025-11-10",
    "tags": ["architecture", "api", "decision"]
  }
]
```

### emails.json
```json
[
  {
    "id": "email-001",
    "subject": "Approval: Budget increase for Q1",
    "from": "cfo@contoso.com",
    "to": ["pm@contoso.com"],
    "project": "project-atlas",
    "body": "I approve the additional $50k budget for Q1 infrastructure...",
    "date": "2025-12-01",
    "tags": ["approval", "budget", "finance"]
  }
]
```

### meetings.json
```json
[
  {
    "id": "meet-001",
    "title": "Architecture Review Board — Nov 2025",
    "project": "project-atlas",
    "date": "2025-11-15",
    "attendees": ["alice@contoso.com", "bob@contoso.com"],
    "summary": "Reviewed API Gateway proposal. Decision: approved with conditions.",
    "decisions": ["Use APIM for public APIs", "Review private API strategy in Q1"],
    "actions": ["action-001", "action-002"],
    "tags": ["architecture", "review", "approval"]
  }
]
```

### actions.json
```json
[
  {
    "id": "action-001",
    "title": "Create APIM proof-of-concept",
    "owner": "bob@contoso.com",
    "project": "project-atlas",
    "due": "2025-12-15",
    "status": "pending",
    "source_meeting": "meet-001"
  }
]
```

### teams.json
```json
[
  {
    "id": "team-platform",
    "name": "Platform Engineering",
    "lead": "alice@contoso.com",
    "members": ["alice@contoso.com", "bob@contoso.com", "charlie@contoso.com"],
    "owns": ["project-atlas", "api-gateway"]
  }
]
```

---

## Risk Register

| Risk | Likelihood | Impact | Mitigation |
|------|-----------|--------|------------|
| MCP SDK .NET version incompatibility | Low | High | Pin to known-good NuGet version; test on Day 0 |
| JSON data too sparse for convincing demo | Medium | High | Prepare 20+ records across 5 types before coding tools |
| Keyword search returns too many/few results | Medium | Medium | Tune with AND logic for multi-term, fallback to OR |
| Claude Desktop MCP config path wrong | Medium | Medium | Test connection in first 2 hours, not at demo time |
| Demo machine has no .NET 8 SDK | Low | High | Pre-install and verify `dotnet --version` day before |

---

## Definition of Done

A task is **done** when:
1. Code compiles with `dotnet build` and no warnings.
2. The MCP tool returns correct results for at least 3 test inputs.
3. The feature is exercisable from the AI client (Claude / VS Code).
4. No unhandled exceptions on valid input.
