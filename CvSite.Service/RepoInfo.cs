namespace CvSite.Service;

// נתוני repository שמוחזרים ללקוח.
public record RepoInfo(
    string Name,
    string Owner,
    string? Description,
    IReadOnlyList<string> Languages,
    DateTimeOffset? LastCommit,
    int Stars,
    int PullRequestCount,
    string? HomepageUrl,
    string HtmlUrl);
