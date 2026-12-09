using System.Net.Http.Json;
using System.Text.Json;

namespace BlazorApp1.Services;

public sealed class TournamentApiClient(IHttpClientFactory httpClientFactory)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task<List<TournamentSummary>> GetTournamentsAsync(CancellationToken cancellationToken = default) =>
        (await GetAsync<TournamentsResponse>("tournaments", cancellationToken))?.Tournaments ?? [];

    public Task<TournamentInfo?> GetInfoAsync(int tournamentId, CancellationToken cancellationToken = default) =>
        GetAsync<TournamentInfo>($"tournaments/{tournamentId}/info", cancellationToken);

    public async Task<List<Team>> GetTeamsAsync(int tournamentId, CancellationToken cancellationToken = default) =>
        (await GetAsync<TeamsResponse>($"tournaments/{tournamentId}/teams", cancellationToken))?.Teams ?? [];

    public async Task<List<TournamentVenue>> GetVenuesAsync(int tournamentId, CancellationToken cancellationToken = default) =>
        (await GetAsync<VenuesResponse>($"tournaments/{tournamentId}/venues", cancellationToken))?.Venues ?? [];

    public async Task<List<Match>> GetMatchesAsync(int tournamentId, CancellationToken cancellationToken = default) =>
        (await GetAsync<MatchesResponse>($"tournaments/{tournamentId}/matches", cancellationToken))?.Matches ?? [];

    private async Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var client = httpClientFactory.CreateClient("TournamentApi");
        return await client.GetFromJsonAsync<T>(path, JsonOptions, cancellationToken);
    }

    private sealed record TournamentsResponse(List<TournamentSummary> Tournaments);
    private sealed record TeamsResponse(List<Team> Teams);
    private sealed record VenuesResponse(List<TournamentVenue> Venues);
    private sealed record MatchesResponse(List<Match> Matches);
}

public sealed record TournamentSummary(int TournamentId, string TournamentName);
public sealed record TournamentInfo(string TournamentName, DateTime StartDate, DateTime EndDate, List<ScoringRule> ScoringRules);
public sealed record ScoringRule(string PointName, int PointValue);

public sealed record Team(
    int TeamId, string TeamName, int CoachId, string CoachName, string CoachEmail,
    int AgeGroupId, string AgeGroup, int? DivisionId, string? DivisionName);

public sealed record TournamentVenue(int VenueId, string VenueName, List<AvailabilityWindow> Availability);
public sealed record AvailabilityWindow(DateTimeOffset AvailableFrom, DateTimeOffset AvailableUntil);

public sealed record Match(
    int MatchId, string HomeTeamName, string AwayTeamName, string VenueName,
    DateTimeOffset StartTime, DateTimeOffset EndTime);
