namespace CvSite.Service;

// ההגדרות מסעיף "GitHub" בקונפיגורציה. הטוקן מגיע מ-User Secrets, לא מהקוד.
public class GitHubOptions
{
    public const string SectionName = "GitHub";

    public string UserName { get; set; } = "";
    public string Token { get; set; } = "";
}
