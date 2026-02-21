using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace catalog.Tests.Integration;

public class CatalogIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    public CatalogIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        var res = await _client.GetAsync("/health");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateAndGet_ReturnsCreatedAndOk()
    {
        // create entity
        var create = new { Name = "integration-test-catalog" };
        var post = await _client.PostAsJsonAsync("/catalog", create);
        post.StatusCode.Should().Be(HttpStatusCode.Created);

        var get = await _client.GetAsync("/catalog");
        get.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
