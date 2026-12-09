using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace BlazorApp1.Tests;

public class PageControlsTests
{
    [Fact]
    public async Task TeamsPageDisablesActionsThatRequireASelection()
    {
        var page = await FrontendPage.Client.GetStringAsync("");

        Assert.True(IsDisabled(FindButton(page, "Edit Team")));
        Assert.True(IsDisabled(FindButton(page, "Delete Team")));
        Assert.True(IsDisabled(FindButton(page, "Create Schedule")));
        Assert.False(IsDisabled(FindButton(page, "Create Team")));
    }

    [Fact]
    public async Task TournamentPageOffersNamedChoicesAndADeleteButton()
    {
        var page = await FrontendPage.Client.GetStringAsync("tournament");

        var picker = Regex.Match(page,
            """<select\b[^>]*\bid="tournament-picker"[^>]*>(.*?)</select>""", RegexOptions.Singleline);
        Assert.True(picker.Success, "The page did not render a tournament picker.");
        var options = Regex.Matches(picker.Groups[1].Value,
            """<option\b[^>]*\bvalue="([^"]+)"[^>]*>(.*?)</option>""", RegexOptions.Singleline);
        Assert.NotEmpty(options);
        Assert.All(options, option =>
        {
            Assert.True(int.TryParse(option.Groups[1].Value, out var id) && id > 0);
            Assert.False(string.IsNullOrWhiteSpace(FrontendPage.VisibleText(option.Groups[2].Value)));
        });
        Assert.False(IsDisabled(FindButton(page, "Delete Tournament")));
    }

    private static Match FindButton(string page, string label) =>
        Assert.Single(Regex.Matches(page, @"<button\b([^>]*)>(.*?)</button>", RegexOptions.Singleline),
            button => FrontendPage.VisibleText(button.Groups[2].Value) == label);

    private static bool IsDisabled(Match button) =>
        Regex.IsMatch(button.Groups[1].Value, @"(?:^|\s)disabled(?:\s|=|$)");
}

internal static class FrontendPage
{
    internal static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri(
            (Environment.GetEnvironmentVariable("FRONTEND_BASE_URL") ?? "http://localhost:5015").TrimEnd('/') + "/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    internal static string VisibleText(string html) =>
        Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", "")), @"\s+", " ").Trim();
}
