using CvSite.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Options Pattern: סעיף "GitHub" (שם משתמש מ-appsettings, טוקן מ-User Secrets) נקשר למחלקה.
builder.Services.Configure<GitHubOptions>(builder.Configuration.GetSection(GitHubOptions.SectionName));
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IGitHubService, GitHubService>();
// Scrutor: כל בקשה ל-IGitHubService תקבל את CachedGitHubService, שעוטף את GitHubService.
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
