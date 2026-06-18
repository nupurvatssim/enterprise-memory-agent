# Acceptance Criteria — .NET MCP Enterprise Knowledge Agent

## Overview

These criteria define what "done" looks like for the hackathon submission. Each criterion has a clear, testable pass/fail condition. P0 = must pass for submission. P1 = should pass for full marks.

---

## AC-1: MCP Server Starts Successfully (P0)

**Given** the repo is cloned, `data/` folder has all JSON files, and .NET 8 SDK is installed
**When** `dotnet run --project src/` is executed
**Then:**
- Process starts without exceptions
- No error output on stderr within 3 seconds
- Server is ready to receive MCP requests via stdio

**Pass Condition:** Clean startup, exit code remains 0 (process stays running).

---

## AC-2: All 5 Tools Listed via MCP `tools/list` (P0)

**Given** the MCP server is running and connected to an AI client
**When** the AI client requests the tool list
**Then** exactly these 5 tools are returned:
- `search_enterprise_knowledge`
- `search_decisions`
- `search_approvals`
- `get_project_timeline`
- `get_pending_actions`

Each tool must include a non-empty `description` and valid `inputSchema`.

**Pass Condition:** All 5 tools present with descriptions and schemas.

---

## AC-3: `search_enterprise_knowledge` Returns Results Across Data Types (P0)

**Given** seed data contains documents, emails, meetings, and actions
**When** called with `{ "query": "API gateway" }`
**Then:**
- Returns at least 2 results
- Results span at least 2 different source types (e.g., document + meeting)
- Each result contains: `source`, `id`, `title`, `date`, `project`, `summary`
- Results ranked by relevance (match count)

**Pass Condition:** ≥2 results from ≥2 source types; all required fields present.

---

## AC-4: `search_enterprise_knowledge` Filters by Type (P1)

**Given** seed data exists across all types
**When** called with `{ "query": "API", "type": "email" }`
**Then:**
- All returned results have `source == "email"`
- No documents, meetings, or actions appear in results

**Pass Condition:** Zero cross-type results when `type` filter is specified.

---

## AC-5: `search_decisions` Returns Only Decision-Tagged Records (P0)

**Given** documents and meeting records tagged with `"decision"` exist in seed data
**When** called with `{ "query": "architecture", "project": "project-atlas" }`
**Then:**
- At least 1 result returned
- All results are decisions (tagged or sourced from `Meeting.decisions[]`)
- No untagged general documents appear in results
- Results include: `source`, `id`, `title`, `date`, `project`, `summary`

**Pass Condition:** ≥1 decision result; no non-decision results.

---

## AC-6: `search_decisions` Filters by Date (P1)

**Given** decisions exist both before and after 2025-11-01
**When** called with `{ "query": "architecture", "from": "2025-11-01" }`
**Then:**
- No results with `date < "2025-11-01"` are returned

**Pass Condition:** All returned results have date >= from filter.

---

## AC-7: `search_approvals` Returns Approval Records (P0)

**Given** emails tagged with `"approval"` and body containing "approved" or "rejected" exist
**When** called with `{ "query": "budget", "status": "approved" }`
**Then:**
- At least 1 result returned
- All results have approval-related tags or content
- Results include: `source`, `id`, `title`, `date`, `project`, `from`, `summary`

**Pass Condition:** ≥1 approval result; all results approval-related.

---

## AC-8: `get_project_timeline` Returns Chronological Events (P0)

**Given** documents, emails, and meetings all reference `"project-atlas"` in seed data
**When** called with `{ "project_id": "project-atlas" }`
**Then:**
- Results include events from at least 2 different source types (document, email, meeting)
- Results are ordered by date ascending
- Each result contains: `type`, `id`, `title`, `date`, `author`

**Pass Condition:** ≥3 events; ordered ascending by date; all required fields present.

---

## AC-9: `get_project_timeline` Filters by Date Range (P1)

**Given** project-atlas has events spanning multiple months
**When** called with `{ "project_id": "project-atlas", "from": "2025-12-01", "to": "2025-12-31" }`
**Then:**
- Only events with date in December 2025 are returned
- No events outside the range appear

**Pass Condition:** All results fall within the specified date range.

---

## AC-10: `get_pending_actions` Returns Only Open Items (P0)

**Given** actions with `status: "pending"` and `status: "done"` exist in seed data
**When** called with `{}` (no filters)
**Then:**
- Only actions with `status == "pending"` are returned
- No completed actions appear
- Results ordered by `due` date ascending (soonest first)

**Pass Condition:** Zero non-pending actions in results; ordered by due date.

---

## AC-11: `get_pending_actions` Filters by Owner (P0)

**Given** pending actions are assigned to multiple owners
**When** called with `{ "owner": "bob@contoso.com" }`
**Then:**
- Only actions where `owner == "bob@contoso.com"` are returned
- Actions owned by other people do not appear

**Pass Condition:** All returned actions owned by specified owner.

---

## AC-12: Server Survives Invalid Inputs (P1)

| Scenario | Expected Behaviour |
|----------|-------------------|
| `search_decisions` with empty query `""` | Returns empty array, no crash |
| `get_project_timeline` with unknown project_id | Returns empty array, no crash |
| `get_pending_actions` with unknown owner | Returns empty array, no crash |
| `search_approvals` with invalid status value | Returns empty array or error message, no crash |
| Any tool called with missing required parameter | MCP error response returned, server stays running |

**Pass Condition:** Server process does not crash on any of the 5 scenarios.

---

## AC-13: End-to-End Demo Flow (P0)

**Given** the demo script in `docs/demo-script.md` is followed in sequence
**When** all 5 acts are executed in Claude Desktop or VS Code Copilot
**Then:**
- Acts 2-5 each produce at least 1 meaningful result
- No unhandled exceptions or server crashes during demo
- AI client correctly calls the expected tool for each question
- Total demo completes within 7 minutes

**Pass Condition:** All 4 active demo acts produce results; zero crashes.

---

## AC-14: Quickstart in README (P1)

**Given** a developer clones the repo on a machine with .NET 8 SDK
**When** they follow only the README quickstart (≤5 commands)
**Then:**
- Server starts within 2 minutes of cloning
- At least one tool call works from Claude Desktop or VS Code
- No undocumented manual steps required

**Pass Condition:** A team member unfamiliar with the code can run the server in < 5 minutes.

---

## Summary Scorecard

| # | Criterion | Priority | Status |
|---|-----------|----------|--------|
| AC-1 | Server starts | P0 | ⬜ |
| AC-2 | All 5 tools listed | P0 | ⬜ |
| AC-3 | search_enterprise_knowledge works | P0 | ⬜ |
| AC-4 | Type filter on search | P1 | ⬜ |
| AC-5 | search_decisions works | P0 | ⬜ |
| AC-6 | Date filter on decisions | P1 | ⬜ |
| AC-7 | search_approvals works | P0 | ⬜ |
| AC-8 | get_project_timeline works | P0 | ⬜ |
| AC-9 | Timeline date range filter | P1 | ⬜ |
| AC-10 | get_pending_actions works | P0 | ⬜ |
| AC-11 | Owner filter on actions | P0 | ⬜ |
| AC-12 | Invalid input handling | P1 | ⬜ |
| AC-13 | End-to-end demo | P0 | ⬜ |
| AC-14 | README quickstart | P1 | ⬜ |

**P0 criteria: 9 — all must pass for valid submission.**
**P1 criteria: 5 — polish and completeness score.**
