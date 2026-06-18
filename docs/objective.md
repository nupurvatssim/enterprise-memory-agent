# Objective — .NET MCP Enterprise Knowledge Agent

## Overview

Build an **Enterprise Knowledge Agent** using the **Model Context Protocol (MCP)** and **.NET (C#)** that gives AI assistants structured, searchable access to enterprise data stored in local JSON files — including documents, emails, meeting notes, team information, and action items.

The agent surfaces the right organisational knowledge at the right moment, backed entirely by local JSON files with no external dependencies.

---

## Problem Statement

Enterprise teams accumulate critical knowledge across scattered sources:

- **Decisions** buried in email threads nobody re-reads.
- **Approvals** granted verbally in meetings, never formally recorded.
- **Action items** assigned in standups, lost before the next sprint.
- **Project timelines** living in someone's spreadsheet, invisible to the AI assistant.
- **Team context** (who owns what, who approved what) unknown to AI tools.

AI assistants have no access to this structured enterprise data. They can't answer:
- *"Was this architecture decision ever approved?"*
- *"What are the pending actions from last week's steering meeting?"*
- *"Who is the owner of the payments module?"*

---

## Goals

| # | Goal | Success Indicator |
|---|------|-------------------|
| 1 | Expose enterprise JSON data via MCP tools | AI client can call tools and get structured results |
| 2 | Full-text keyword search across all data types | Relevant results returned for natural language queries |
| 3 | Dedicated tools per knowledge domain | search_decisions, search_approvals, get_project_timeline, get_pending_actions |
| 4 | Zero external dependencies | Runs entirely on local JSON files with no external dependencies |
| 5 | Drop-in MCP server for Claude Desktop / VS Code | Plug-and-play with any MCP-compatible AI client |

---

## Scope

**In scope:**
- .NET 8 MCP server (C#) using stdio transport
- 5 MCP tools backed by local JSON data files
- Full-text keyword search (in-memory, .NET)
- Local JSON files: documents, emails, meetings, teams, actions
- Claude Desktop and VS Code Copilot integration

**Out of scope:**
- Multi-user authentication and RBAC (post-hackathon)
- Authentication / multi-user (post-hackathon stretch)

---

## Value Proposition

> *"Your AI assistant finally knows what your organisation has decided, approved, and committed to — without leaving your machine."*

- **Instant context** — AI answers questions about past decisions in seconds.
- **Offline-first** — runs entirely on local data, no external services required.
- **Open standard** — MCP means it works with any compliant AI client today and tomorrow.
- **Extensible** — add more JSON data sources without changing the MCP interface.

---

## Hackathon Scenario

**Theme:** AI-Powered Enterprise Productivity
**Track:** MCP Tool / Agent Integration
**Stack:** .NET 8 (C#), local JSON files, MCP SDK for .NET
**Time Limit:** 24 hours
**Deliverable:** Working MCP server + live AI client demo + architecture presentation
