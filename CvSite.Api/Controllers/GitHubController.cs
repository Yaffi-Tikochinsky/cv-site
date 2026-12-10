using CvSite.Service;
using Microsoft.AspNetCore.Mvc;
using Octokit;

namespace CvSite.Api.Controllers;

[ApiController]
[Route("api")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _github;

    public GitHubController(IGitHubService github) => _github = github;

    // GET api/portfolio
    [HttpGet("portfolio")]
    public Task<ActionResult<IReadOnlyList<RepoInfo>>> GetPortfolio()
        => Run(() => _github.GetPortfolio());

    // GET api/repositories/search?name=&language=&user=
    [HttpGet("repositories/search")]
    public Task<ActionResult<IReadOnlyList<RepoInfo>>> SearchRepositories(string? name, string? language, string? user)
    {
        // GitHub דורש לפחות קריטריון אחד.
        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(language) && string.IsNullOrWhiteSpace(user))
            return Task.FromResult<ActionResult<IReadOnlyList<RepoInfo>>>(
                BadRequest("יש לספק לפחות אחד מהפרמטרים: name, language, user."));

        return Run(() => _github.SearchRepositories(name, language, user));
    }

    // שגיאת GitHub (מגבלת קריאות, טוקן שגוי, משתמש לא קיים) מוחזרת ללקוח עם הקוד והסיבה שלה.
    private async Task<ActionResult<IReadOnlyList<RepoInfo>>> Run(Func<Task<IReadOnlyList<RepoInfo>>> action)
    {
        try
        {
            return Ok(await action());
        }
        catch (ApiException e)
        {
            return StatusCode((int)e.StatusCode, $"GitHub error: {e.Message}");
        }
    }
}
