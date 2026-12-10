using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Service;

// Decorator: עוטף את GitHubService ומוסיף Cache, בלי לשנות את הקוד של השירות עצמו.
public class CachedGitHubService : IGitHubService
{
    private const string PortfolioKey = "portfolio";

    // הפורטפוליו יחד עם מזהה הפעילות האחרונה שהייתה בזמן שליפתו.
    private record CachedPortfolio(string? ActivityId, IReadOnlyList<RepoInfo> Repos);

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    // במקום תפוגה לפי זמן, בודקים בכל קריאה אם המשתמש עשה פעולה חדשה ב-GitHub.
    // אין פעילות חדשה: מחזירים מה-Cache. יש: שולפים מחדש ומחליפים את ה-Cache.
    public async Task<IReadOnlyList<RepoInfo>> GetPortfolio()
    {
        // המזהה נקרא לפני השליפה: פעולה שתתרחש תוך כדי השליפה תגרום לרענון בקריאה הבאה.
        var currentActivityId = await _inner.GetLatestActivityId();

        if (_cache.TryGetValue(PortfolioKey, out CachedPortfolio? cached) && cached!.ActivityId == currentActivityId)
            return cached.Repos;

        var repos = await _inner.GetPortfolio();
        _cache.Set(PortfolioKey, new CachedPortfolio(currentActivityId, repos));
        return repos;
    }

    public Task<string?> GetLatestActivityId() => _inner.GetLatestActivityId();

    // חיפוש משתנה בכל קריאה (פרמטרים שונים), ולכן עובר ישירות בלי Cache.
    public Task<IReadOnlyList<RepoInfo>> SearchRepositories(string? name, string? language, string? user)
        => _inner.SearchRepositories(name, language, user);
}
