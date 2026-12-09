using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace BlazorApp1.Tests;

public class SidebarNavigationTests
{
    [Theory]
    [InlineData("Teams", "/", "Teams")]
    [InlineData("Tournament", "/tournament", "Tournament games")]
    [InlineData("Venues", "/venues", "Venues")]
    [InlineData("Other Information", "/information", "Scoring rules", "Tournament Information")]
    public async Task SidebarLinkOpensExpectedPage(
        string linkText, string expectedPath, string expectedHeading, string? emptyStateHeading = null)
    {
        // Start on a different page so each case follows a sidebar link to its destination.
        var startingPage = expectedPath == "/tournament" ? "venues" : "tournament";
        var html = await FrontendPage.Client.GetStringAsync(startingPage);
        var sidebar = Regex.Match(html, @"<nav-menu\b[^>]*>(.*?)</nav-menu>", RegexOptions.Singleline);
        Assert.True(sidebar.Success, "The page did not render a sidebar.");

        var link = Assert.Single(
            Regex.Matches(sidebar.Groups[1].Value, """<a\b[^>]*\bhref="([^"]*)"[^>]*>(.*?)</a>""", RegexOptions.Singleline),
            match => FrontendPage.VisibleText(match.Groups[2].Value) == linkText);
        var target = new Uri(FrontendPage.Client.BaseAddress!, WebUtility.HtmlDecode(link.Groups[1].Value));
        Assert.Equal(expectedPath, target.AbsolutePath);

        using var response = await FrontendPage.Client.GetAsync(target);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedPath, response.RequestMessage!.RequestUri!.AbsolutePath);

        var destination = await response.Content.ReadAsStringAsync();
        var headings = Regex.Matches(destination, @"<h([12])\b[^>]*>(.*?)</h\1>", RegexOptions.Singleline)
            .Select(match => FrontendPage.VisibleText(match.Groups[2].Value)).ToArray();
        Assert.Contains(headings, heading => heading == expectedHeading || heading == emptyStateHeading);
    }
}
