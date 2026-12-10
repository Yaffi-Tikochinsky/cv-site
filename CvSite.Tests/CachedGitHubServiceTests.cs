using CvSite.Service;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Tests;

public class CachedGitHubServiceTests
{
    // שירות מזויף: סופר כמה פעמים נשלף הפורטפוליו, ומאפשר לשנות את מזהה הפעילות.
    private class FakeGitHubService : IGitHubService
    {
        public string? ActivityId = "event-1";
        public int PortfolioCalls;
        public int SearchCalls;

        public Task<string?> GetLatestActivityId() => Task.FromResult(ActivityId);

        public Task<IReadOnlyList<RepoInfo>> GetPortfolio()
        {
            PortfolioCalls++;
            IReadOnlyList<RepoInfo> repos =
                [new RepoInfo($"repo-v{PortfolioCalls}", "me", null, [], null, 0, 0, null, "url")];
            return Task.FromResult(repos);
        }

        public Task<IReadOnlyList<RepoInfo>> SearchRepositories(string? name, string? language, string? user)
        {
            SearchCalls++;
            return Task.FromResult<IReadOnlyList<RepoInfo>>([]);
        }
    }

    private static (CachedGitHubService cached, FakeGitHubService fake) Create()
    {
        var fake = new FakeGitHubService();
        var cached = new CachedGitHubService(fake, new MemoryCache(new MemoryCacheOptions()));
        return (cached, fake);
    }

    [Fact]
    public async Task NoNewActivity_ReturnsFromCache()
    {
        var (cached, fake) = Create();

        var first = await cached.GetPortfolio();
        var second = await cached.GetPortfolio();

        Assert.Equal(1, fake.PortfolioCalls);
        Assert.Same(first, second);
    }

    [Fact]
    public async Task NewActivity_RefetchesAndReplacesCache()
    {
        var (cached, fake) = Create();

        await cached.GetPortfolio();
        fake.ActivityId = "event-2"; // המשתמש ביצע פעולה חדשה ב-GitHub
        var afterChange = await cached.GetPortfolio();
        await cached.GetPortfolio(); // אין שינוי נוסף: חוזר מה-Cache החדש

        Assert.Equal(2, fake.PortfolioCalls);
        Assert.Equal("repo-v2", afterChange[0].Name);
    }

    [Fact]
    public async Task Search_IsNeverCached()
    {
        var (cached, fake) = Create();

        await cached.SearchRepositories("a", null, null);
        await cached.SearchRepositories("a", null, null);

        Assert.Equal(2, fake.SearchCalls);
    }
}
