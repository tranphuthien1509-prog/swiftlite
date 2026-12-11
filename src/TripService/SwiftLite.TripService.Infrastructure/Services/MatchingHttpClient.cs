
using System.Net;
using System.Net.Http.Json;
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;

namespace SwiftLite.TripService.Infrastructure.Services;

public class MatchingHttpClient : IMatchingService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MatchingHttpClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IReadOnlyList<MatchingDriverDto>> FindNearestDriversAsync(
        double latitude,
        double longitude,
        int limit)
    {
        var client = _httpClientFactory.CreateClient("MatchingClient");

        var response = await client.PostAsJsonAsync("match", new
        {
            Latitude = latitude,
            Longitude = longitude,
            Limit = limit
        });

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<MatchingDriverDto>>()
               ?? new List<MatchingDriverDto>();
    }

    public async Task<bool> TryReserveDriverAsync(string driverId)
    {
        var client = _httpClientFactory.CreateClient("MatchingClient");

        var response = await client.PostAsync(
            $"drivers/{Uri.EscapeDataString(driverId)}/reserve",
            null);

        if (response.StatusCode == HttpStatusCode.Conflict)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }

    public async Task<bool> ReleaseDriverAsync(string driverId)
    {
        var client = _httpClientFactory.CreateClient("MatchingClient");

        var response = await client.PostAsync(
            $"drivers/{Uri.EscapeDataString(driverId)}/release",
            null);

        if (response.StatusCode == HttpStatusCode.Conflict)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }
}
