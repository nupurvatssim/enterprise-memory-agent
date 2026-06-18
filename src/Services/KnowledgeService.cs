using EnterpriseMemoryAgent.Models;
using EnterpriseMemoryAgent.Utils;

namespace EnterpriseMemoryAgent.Services;

public class KnowledgeService(DataLoader data)
{
    public List<SearchResult> SearchAll(string query, string? type, int topK)
    {
        var results = new List<(SearchResult Result, int Score)>();

        if (type is null or "document")
            results.AddRange(data.Documents
                .Where(d => KeywordSearch.Matches(query, d.Title, d.Content, string.Join(" ", d.Tags)))
                .Select(d => (
                    new SearchResult("document", d.Id, d.Title, d.Date, d.Project, d.Author,
                        d.Content[..Math.Min(200, d.Content.Length)], d.Tags),
                    KeywordSearch.MatchCount(query, d.Title, d.Content, string.Join(" ", d.Tags))
                )));

        if (type is null or "email")
            results.AddRange(data.Emails
                .Where(e => KeywordSearch.Matches(query, e.Subject, e.Body, string.Join(" ", e.Tags)))
                .Select(e => (
                    new SearchResult("email", e.Id, e.Subject, e.Date, e.Project, e.From,
                        e.Body[..Math.Min(200, e.Body.Length)], e.Tags),
                    KeywordSearch.MatchCount(query, e.Subject, e.Body, string.Join(" ", e.Tags))
                )));

        if (type is null or "meeting")
            results.AddRange(data.Meetings
                .Where(m => KeywordSearch.Matches(query, m.Title, m.Summary, string.Join(" ", m.Tags)))
                .Select(m => (
                    new SearchResult("meeting", m.Id, m.Title, m.Date, m.Project,
                        string.Join(", ", m.Attendees), m.Summary, m.Tags),
                    KeywordSearch.MatchCount(query, m.Title, m.Summary, string.Join(" ", m.Tags))
                )));

        if (type is null or "action")
            results.AddRange(data.Actions
                .Where(a => KeywordSearch.Matches(query, a.Title, a.Owner, a.Project))
                .Select(a => (
                    new SearchResult("action", a.Id, a.Title, a.Due, a.Project, a.Owner,
                        $"Owner: {a.Owner} | Status: {a.Status}", [a.Status]),
                    KeywordSearch.MatchCount(query, a.Title, a.Owner, a.Project)
                )));

        return results
            .OrderByDescending(r => r.Score)
            .ThenByDescending(r => r.Result.Date)
            .Take(topK)
            .Select(r => r.Result)
            .ToList();
    }

    public List<SearchResult> SearchDecisions(string query, string? project, string? from)
    {
        var fromDate = from is not null ? DateTime.Parse(from) : (DateTime?)null;

        var docDecisions = data.Documents
            .Where(d => d.Tags.Contains("decision", StringComparer.OrdinalIgnoreCase))
            .Where(d => project is null || d.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(d => fromDate is null || DateTime.Parse(d.Date) >= fromDate)
            .Where(d => KeywordSearch.Matches(query, d.Title, d.Content))
            .Select(d => new SearchResult("document", d.Id, d.Title, d.Date, d.Project, d.Author,
                d.Content[..Math.Min(300, d.Content.Length)], d.Tags));

        var meetingDecisions = data.Meetings
            .Where(m => project is null || m.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(m => fromDate is null || DateTime.Parse(m.Date) >= fromDate)
            .SelectMany(m => m.Decisions
                .Where(dec => KeywordSearch.Matches(query, dec))
                .Select(dec => new SearchResult("meeting", m.Id, m.Title, m.Date, m.Project,
                    string.Join(", ", m.Attendees), dec, m.Tags)));

        return docDecisions
            .Concat(meetingDecisions)
            .OrderByDescending(r => r.Date)
            .ToList();
    }

    public List<SearchResult> SearchApprovals(string query, string? status, string? project)
    {
        var approvalKeywords = new[] { "approved", "rejected", "approval", "denied" };

        return data.Emails
            .Where(e => approvalKeywords.Any(k =>
                e.Tags.Contains(k, StringComparer.OrdinalIgnoreCase) ||
                e.Body.Contains(k, StringComparison.OrdinalIgnoreCase)))
            .Where(e => project is null || e.Project.Equals(project, StringComparison.OrdinalIgnoreCase))
            .Where(e => status is null || e.Tags.Contains(status, StringComparer.OrdinalIgnoreCase))
            .Where(e => KeywordSearch.Matches(query, e.Subject, e.Body))
            .OrderByDescending(e => e.Date)
            .Select(e => new SearchResult("email", e.Id, e.Subject, e.Date, e.Project, e.From,
                e.Body[..Math.Min(300, e.Body.Length)], e.Tags))
            .ToList();
    }

    public List<TimelineEvent> GetProjectTimeline(string projectId, string? from, string? to)
    {
        var fromDate = from is not null ? DateTime.Parse(from) : (DateTime?)null;
        var toDate   = to   is not null ? DateTime.Parse(to)   : (DateTime?)null;

        bool InRange(string dateStr)
        {
            var d = DateTime.Parse(dateStr);
            return (fromDate is null || d >= fromDate) && (toDate is null || d <= toDate);
        }

        var events = new List<TimelineEvent>();

        events.AddRange(data.Documents
            .Where(d => d.Project.Equals(projectId, StringComparison.OrdinalIgnoreCase) && InRange(d.Date))
            .Select(d => new TimelineEvent("document", d.Id, d.Title, d.Date, d.Author, d.Tags)));

        events.AddRange(data.Meetings
            .Where(m => m.Project.Equals(projectId, StringComparison.OrdinalIgnoreCase) && InRange(m.Date))
            .Select(m => new TimelineEvent("meeting", m.Id, m.Title, m.Date,
                string.Join(", ", m.Attendees), m.Tags)));

        events.AddRange(data.Emails
            .Where(e => e.Project.Equals(projectId, StringComparison.OrdinalIgnoreCase) && InRange(e.Date))
            .Select(e => new TimelineEvent("email", e.Id, e.Subject, e.Date, e.From, e.Tags)));

        return events.OrderBy(e => e.Date).ToList();
    }

    public List<ActionItem> GetPendingActions(string? owner, string? project, string? dueBefore)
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
