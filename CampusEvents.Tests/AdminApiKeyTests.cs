using System.Net;
using System.Net.Http.Json;
using CampusEvents.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CampusEvents.Tests;

public class AdminApiKeyTests : IClassFixture<TestAppFactory>
{
    private static readonly Guid IntroToAzureId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly HttpClient _client;

    public AdminApiKeyTests(TestAppFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    [Fact]
    public async Task CreateEvent_WithoutApiKey_ReturnsUnauthorized()
    {
        HttpResponseMessage response =
            await _client.PostAsJsonAsync("/api/events", NewEvent());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateEvent_WithWrongApiKey_ReturnsUnauthorized()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/events")
        {
            Content = JsonContent.Create(NewEvent())
        };
        request.Headers.Add("X-Api-Key", "wrong-key");

        HttpResponseMessage response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateEvent_WithApiKey_ReturnsCreated()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/events")
        {
            Content = JsonContent.Create(NewEvent())
        };
        request.Headers.Add("X-Api-Key", TestAppFactory.AdminApiKey);

        HttpResponseMessage response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithoutApiKey_StillWorks()
    {
        var registration = new RegisterRequest("Test Person", "test.person@example.com");

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/api/events/{IntroToAzureId}/registrations", registration);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static object NewEvent() => new
    {
        title = "Locked-door test",
        description = "Created by the integration tests",
        startsAtUtc = DateTime.UtcNow.AddDays(1),
        location = "D113",
        capacity = 5
    };
}
