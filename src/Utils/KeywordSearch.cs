namespace EnterpriseMemoryAgent.Utils;

public static class KeywordSearch
{
    /// <summary>Returns true if ALL query terms appear (case-insensitive) in ANY of the provided fields.</summary>
    public static bool Matches(string query, params string?[] fields)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var haystack = string.Join(" ", fields.Where(f => f != null)).ToLowerInvariant();
        return terms.All(t => haystack.Contains(t.ToLowerInvariant()));
    }

    /// <summary>Counts how many unique query terms appear in the given fields (used for ranking).</summary>
    public static int MatchCount(string query, params string?[] fields)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var haystack = string.Join(" ", fields.Where(f => f != null)).ToLowerInvariant();
        return terms.Count(t => haystack.Contains(t.ToLowerInvariant()));
    }
}
