using System.Net;
using Microsoft.Extensions.Options;
using Octokit;

namespace CvSite.Service;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;
        _client = new GitHubClient(new ProductHeaderValue("CvSite"));
        // בלי טוקן נשארים ללא הזדהות: החיפוש הציבורי עובד, אבל עם מגבלת קריאות נמוכה.
        if (!string.IsNullOrEmpty(_options.Token))
            _client.Credentials = new Credentials(_options.Token);
    }

    public async Task<IReadOnlyList<RepoInfo>> GetPortfolio()
    {
        // רק repositories ציבוריים, כי הרשימה מוצגת באתר פומבי.
        var repos = await _client.Repository.GetAllForUser(_options.UserName);

        var result = new List<RepoInfo>();
        foreach (var repo in repos)
        {
            var owner = repo.Owner.Login;

            var languages = await _client.Repository.GetAllLanguages(owner, repo.Name);
            var lastCommit = await GetLastCommitDate(owner, repo.Name);
            var pullRequests = await _client.PullRequest.GetAllForRepository(
                owner, repo.Name,
                new PullRequestRequest { State = ItemStateFilter.All },
                new ApiOptions { PageSize = 100 });

            result.Add(new RepoInfo(
                repo.Name,
                owner,
                repo.Description,
                languages.Select(l => l.Name).ToList(),
                lastCommit,
                repo.StargazersCount,
                pullRequests.Count,
                string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage,
                repo.HtmlUrl));
        }
        return result;
    }

    public async Task<string?> GetLatestActivityId()
    {
        // קריאה אחת קלה: רק האירוע האחרון שהמשתמש ביצע (push, PR, יצירת repo וכו').
        var events = await _client.Activity.Events.GetAllUserPerformed(
            _options.UserName, new ApiOptions { PageSize = 1, PageCount = 1 });
        return events.FirstOrDefault()?.Id;
    }

    public async Task<IReadOnlyList<RepoInfo>> SearchRepositories(string? name, string? language, string? user)
    {
        // השפה נכנסת כ-qualifier בטקסט החיפוש ("language:C#"), כי Octokit מגדיר אותה כ-enum סגור.
        // הקידוד נחוץ: בלעדיו התו # (ב-C#) חותך את שאילתת ה-URL וגורם לאובדן שאר הפילטרים.
        var term = name ?? "";
        if (!string.IsNullOrWhiteSpace(language))
            term += $" language:{Uri.EscapeDataString(language)}";

        var request = new SearchRepositoriesRequest(term.Trim()) { User = user };
        var found = await _client.Search.SearchRepo(request);

        return found.Items.Select(repo => new RepoInfo(
            repo.Name,
            repo.Owner.Login,
            repo.Description,
            string.IsNullOrEmpty(repo.Language) ? [] : [repo.Language],
            repo.PushedAt,
            repo.StargazersCount,
            0, // החיפוש לא מחזיר מספר pull-requests; לא ממציאים ערך.
            string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage,
            repo.HtmlUrl)).ToList();
    }

    private async Task<DateTimeOffset?> GetLastCommitDate(string owner, string repoName)
    {
        try
        {
            var commits = await _client.Repository.Commit.GetAll(
                owner, repoName, new ApiOptions { PageSize = 1, PageCount = 1 });
            return commits.FirstOrDefault()?.Commit.Committer.Date;
        }
        catch (ApiException e) when (e.StatusCode == HttpStatusCode.Conflict)
        {
            // GitHub מחזיר 409 עבור repository ריק (ללא commits). זה מצב תקין, לא תקלה.
            return null;
        }
    }
}
