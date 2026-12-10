namespace CvSite.Service;

public interface IGitHubService
{
    Task<IReadOnlyList<RepoInfo>> GetPortfolio();

    // מזהה הפעילות האחרונה של המשתמש ב-GitHub (null אם אין פעילות). משמש לבדיקת עדכניות ה-Cache.
    Task<string?> GetLatestActivityId();

    // כל הפרמטרים אופציונליים.
    Task<IReadOnlyList<RepoInfo>> SearchRepositories(string? name, string? language, string? user);
}
