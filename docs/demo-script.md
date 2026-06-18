# Demo Script — .NET MCP Enterprise Knowledge Agent

## Demo Overview

**Duration:** 5-7 minutes
**Format:** Live AI client (Claude Desktop or VS Code Copilot Chat)
**Scenario:** "Contoso Ltd." — a fictional company running Project Atlas (API platform modernisation)
**Goal:** Show an AI assistant instantly answering enterprise knowledge questions using MCP tools backed by local JSON data

---

## Setup Checklist (Before Demo)

- [ ] `dotnet run` in `src/` starts without errors
- [ ] Claude Desktop restarted after MCP config added
- [ ] All 5 tools visible in Claude's tool list (or VS Code Copilot)
- [ ] `data/` folder has realistic seed data (20+ records)
- [ ] Terminal font size 18+, dark theme
- [ ] Test all 5 tools with one quick call each (10 min before demo)

---

## Demo Scenario Context

> **Contoso Ltd.** has been running **Project Atlas** — a 6-month API platform modernisation.
> Bob is a new technical lead who just joined. He has no context. The AI does.

---

## Act 1: The Problem (45 sec)

**Narrate:**
> "Bob just joined Contoso as the new tech lead for Project Atlas. It is Day 1. He needs to understand what decisions have been made, what's been approved, and what is still pending — before his first meeting in 2 hours."

Open Claude Desktop (no MCP connected):
```
Bob: What database decisions were made for Project Atlas?
Claude: I don't have access to your organisation's internal records...
```

> "That's the world today. Let's change it."

---

## Act 2: Searching for Decisions (1.5 min)

**Narrate:**
> "With the Enterprise Knowledge Agent running as an MCP server, Claude now has tools to query our local enterprise data — documents, emails, meetings, all indexed as JSON."

In Claude Desktop (MCP connected):

```
Bob: What architecture decisions were made for Project Atlas?

Claude: [calls search_decisions({ query: "architecture", project: "project-atlas" })]

Found 2 decisions:

1. **API Gateway Architecture Decision** (2025-11-10)
   Author: alice@contoso.com | Type: Document
   "We will use Azure API Management for all public-facing APIs.
    Private service-to-service communication uses gRPC..."

2. **Architecture Review Board — Nov 2025** (meeting, 2025-11-15)
   Decision recorded: "Use APIM for public APIs. Review private API strategy in Q1."
```

> "Instant. Accurate. From our actual documents and meeting notes — not hallucinated."

---

## Act 3: Checking Approvals (1 min)

**Narrate:**
> "Bob needs to know: was the budget increase actually approved?"

```
Bob: Was the Q1 budget increase approved for Project Atlas?

Claude: [calls search_approvals({ query: "budget Q1", project: "project-atlas", status: "approved" })]

Found 1 approval:

**Email: "Approval: Budget increase for Q1"** (2025-12-01)
From: cfo@contoso.com → pm@contoso.com
"I approve the additional $50k budget for Q1 infrastructure.
 Please proceed with the Azure APIM subscription."

Status: APPROVED ✓
```

---

## Act 4: Pending Actions (1 min)

**Narrate:**
> "Now Bob wants to know what action items from the Architecture Review are still open."

```
Bob: What are the pending actions from the architecture review?

Claude: [calls get_pending_actions({ project: "project-atlas" })]

3 pending action items for project-atlas:

1. **Create APIM proof-of-concept** — bob@contoso.com
   Due: 2025-12-15 | Source: Architecture Review Board (meet-001)

2. **Document gRPC service contracts** — charlie@contoso.com
   Due: 2025-12-20 | Source: Architecture Review Board (meet-001)

3. **Security review for public API endpoints** — security-team@contoso.com
   Due: 2026-01-10 | Source: Security Sign-off Meeting (meet-003)
```

> "Bob now knows he personally owns action item #1, due in 4 days."

---

## Act 5: Full Project Timeline (1 min)

**Narrate:**
> "Finally, Bob asks for the full picture — a timeline of everything that happened on this project."

```
Bob: Give me a timeline of Project Atlas from November 2025.

Claude: [calls get_project_timeline({ project_id: "project-atlas", from: "2025-11-01" })]

Project Atlas Timeline:

📄 2025-11-10 — Document: "API Gateway Architecture Decision" (alice@contoso.com)
🗓️ 2025-11-15 — Meeting: "Architecture Review Board" (alice, bob, charlie)
📧 2025-12-01 — Email: "Approval: Budget increase for Q1" (cfo@contoso.com)
🗓️ 2025-12-05 — Meeting: "Security Sign-off Meeting" (security-team)
📄 2025-12-08 — Document: "gRPC Service Contract Standards" (charlie@contoso.com)
```

> "Five months of project history. Surfaced in seconds. Bob is ready for his meeting."

---

## Closing Statement (30 sec)

> "Enterprise Knowledge Agent is a .NET MCP server that turns your local JSON files — documents, emails, meetings, actions — into a queryable knowledge layer for any AI assistant."

> "Just your data, your AI, and the open Model Context Protocol — running entirely on your machine."

> "Add a new data source? Drop a JSON file in the data folder. The AI finds it on next run."

Show architecture diagram briefly.

---

## Fallback Plan (if demo breaks)

If Claude Desktop MCP connection fails, run queries via the REST fallback (if built), or show pre-captured terminal output:

```bash
# Direct dotnet invocation test (shows tool works independently of AI client)
echo '{"jsonrpc":"2.0","id":1,"method":"tools/call","params":{"name":"get_pending_actions","arguments":{"project":"project-atlas"}}}' | dotnet run --project src/
```

---

## Anticipated Judge Questions

| Question | Answer |
|----------|--------|
| Why JSON files and not a real database? | By design — local JSON files are version-controllable, portable, and require zero infrastructure. The DataLoader can be swapped for any data source without changing the tools. |
| How does keyword search work? | Case-insensitive keyword matching across all text fields. Simple, fast, and sufficient for structured enterprise data. |
| Why .NET instead of Python/Node? | Official MCP SDK for .NET exists and is production-ready. Strong typing makes the tool contracts explicit and safe. |
| Can it handle real enterprise data volume? | JSON files load fully into memory and handle thousands of records with sub-millisecond search. For larger datasets, the DataLoader interface can be swapped without changing the tools. |
| What does MCP give you over a REST API? | Any MCP-compatible AI client (Claude, VS Code Copilot, future tools) works automatically. No custom integration per client. |
