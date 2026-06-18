using System.ComponentModel;
using EnterpriseMemoryAgent.Services;
using ModelContextProtocol.Server;

namespace EnterpriseMemoryAgent.Tools;

[McpServerToolType]
public class EnterpriseKnowledgeTools
{
    [McpServerTool]
    [Description("Full-text search across all enterprise knowledge (documents, emails, meetings, action items)")]
    public static object SearchEnterpriseKnowledge(
        KnowledgeService svc,
        [Description("Search keywords")] string query,
        [Description("Optional filter: document, email, meeting, or action")] string? type = null,
        [Description("Maximum number of results to return")] int top_k = 10)
        => svc.SearchAll(query, type, top_k);

    [McpServerTool]
    [Description("Search for decisions recorded in documents or meeting notes")]
    public static object SearchDecisions(
        KnowledgeService svc,
        [Description("Search keywords")] string query,
        [Description("Optional project ID filter (e.g. project-atlas)")] string? project = null,
        [Description("Optional ISO date — return decisions on or after this date (e.g. 2025-11-01)")] string? from = null)
        => svc.SearchDecisions(query, project, from);

    [McpServerTool]
    [Description("Search for approvals or rejections across emails and meetings")]
    public static object SearchApprovals(
        KnowledgeService svc,
        [Description("Search keywords")] string query,
        [Description("Optional status filter: approved, rejected, or pending")] string? status = null,
        [Description("Optional project ID filter")] string? project = null)
        => svc.SearchApprovals(query, status, project);

    [McpServerTool]
    [Description("Get the chronological timeline of events, decisions, and communications for a project")]
    public static object GetProjectTimeline(
        KnowledgeService svc,
        [Description("Project ID to get timeline for (e.g. project-atlas)")] string project_id,
        [Description("Optional ISO start date (e.g. 2025-11-01)")] string? from = null,
        [Description("Optional ISO end date (e.g. 2025-12-31)")] string? to = null)
        => svc.GetProjectTimeline(project_id, from, to);

    [McpServerTool]
    [Description("Get open (pending) action items, optionally filtered by owner or project")]
    public static object GetPendingActions(
        KnowledgeService svc,
        [Description("Filter by owner email address (e.g. bob@contoso.com)")] string? owner = null,
        [Description("Filter by project ID")] string? project = null,
        [Description("Only return actions due before this ISO date")] string? due_before = null)
        => svc.GetPendingActions(owner, project, due_before);
}
