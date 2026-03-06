using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace DepthChart.Api.Tests;

// Each class gets its own DepthChartApiFactory instance → isolated in-memory database.

public class GetFullDepthChartTests(DepthChartApiFactory factory)
    : IClassFixture<DepthChartApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task SeededTeam_ReturnsAllPositionsWithPlayers()
    {
        var response = await _client.GetAsync("/api/depthchart/TB");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadAsStringAsync();
        var chart = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(body, Json)!;

        chart.Should().ContainKey("QB");
        chart.Should().ContainKey("RB");
        chart.Should().ContainKey("LWR");
        chart["QB"].GetArrayLength().Should().Be(3);
    }

    [Fact]
    public async Task QbPosition_IsOrderedByDepth()
    {
        var chart = await _client.GetFromJsonAsync<Dictionary<string, List<JsonElement>>>(
            "/api/depthchart/TB", Json);

        var qbs = chart!["QB"];
        qbs[0].GetProperty("player").GetProperty("number").GetInt32().Should().Be(12); // Brady
        qbs[1].GetProperty("player").GetProperty("number").GetInt32().Should().Be(11); // Gabbert
        qbs[2].GetProperty("player").GetProperty("number").GetInt32().Should().Be(2);  // Trask
    }

    [Fact]
    public async Task UnknownTeam_Returns404()
    {
        var response = await _client.GetAsync("/api/depthchart/UNKNOWN");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

public class GetBackupsTests(DepthChartApiFactory factory)
    : IClassFixture<DepthChartApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task ForStarter_ReturnsAllBackups()
    {
        var backups = await _client.GetFromJsonAsync<List<JsonElement>>(
            "/api/depthchart/TB/backups?position=QB&playerNumber=12", Json);

        backups.Should().HaveCount(2);
        backups![0].GetProperty("number").GetInt32().Should().Be(11); // Gabbert
        backups![1].GetProperty("number").GetInt32().Should().Be(2);  // Trask
    }

    [Fact]
    public async Task ForLastPlayer_ReturnsEmptyList()
    {
        var backups = await _client.GetFromJsonAsync<List<JsonElement>>(
            "/api/depthchart/TB/backups?position=QB&playerNumber=2", Json);

        backups.Should().BeEmpty();
    }

    [Fact]
    public async Task PlayerNotOnChart_ReturnsEmptyList()
    {
        var backups = await _client.GetFromJsonAsync<List<JsonElement>>(
            "/api/depthchart/TB/backups?position=QB&playerNumber=99", Json);

        backups.Should().BeEmpty();
    }

    [Fact]
    public async Task UnknownTeam_Returns404()
    {
        var response = await _client.GetAsync(
            "/api/depthchart/UNKNOWN/backups?position=QB&playerNumber=12");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

public class AddPlayerToDepthChartTests(DepthChartApiFactory factory)
    : IClassFixture<DepthChartApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task WithoutDepth_AppendsToEnd()
    {
        var entry = new
        {
            teamId = "TB",
            position = "QB",
            player = new { number = 55, name = "New Player" }
        };

        var response = await _client.PostAsJsonAsync("/api/depthchartentry", entry);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var chart = await _client.GetFromJsonAsync<Dictionary<string, List<JsonElement>>>(
            "/api/depthchart/TB", Json);

        chart!["QB"].Last().GetProperty("player").GetProperty("number").GetInt32().Should().Be(55);
    }

    [Fact]
    public async Task AtDepth0_ShiftsExistingPlayersDown()
    {
        var entry = new
        {
            teamId = "TB",
            position = "RWR",
            positionDepth = 0,
            player = new { number = 77, name = "New Starter" }
        };

        var response = await _client.PostAsJsonAsync("/api/depthchartentry", entry);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var chart = await _client.GetFromJsonAsync<Dictionary<string, List<JsonElement>>>(
            "/api/depthchart/TB", Json);

        var rwr = chart!["RWR"];
        rwr[0].GetProperty("player").GetProperty("number").GetInt32().Should().Be(77);
        rwr[0].GetProperty("positionDepth").GetInt32().Should().Be(0);
        rwr[1].GetProperty("positionDepth").GetInt32().Should().Be(1); // shifted down
    }

    [Fact]
    public async Task UnknownTeam_Returns404()
    {
        var entry = new
        {
            teamId = "UNKNOWN",
            position = "QB",
            player = new { number = 1, name = "Nobody" }
        };

        var response = await _client.PostAsJsonAsync("/api/depthchartentry", entry);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MissingRequiredFields_Returns400()
    {
        var entry = new { teamId = "", position = "", player = new { number = 0, name = "" } };

        var response = await _client.PostAsJsonAsync("/api/depthchartentry", entry);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

public class RemovePlayerFromDepthChartTests(DepthChartApiFactory factory)
    : IClassFixture<DepthChartApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task ExistingPlayer_ReturnsRemovedPlayer()
    {
        var response = await _client.DeleteAsync(
            "/api/depthchartentry/TB?position=TE&playerNumber=87");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var player = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        player.GetProperty("number").GetInt32().Should().Be(87);
        player.GetProperty("name").GetString().Should().Be("Rob Gronkowski");
    }

    [Fact]
    public async Task RemovingStarter_ShiftsRemainingPlayersUp()
    {
        await _client.DeleteAsync("/api/depthchartentry/TB?position=LWR&playerNumber=13"); // Evans

        var chart = await _client.GetFromJsonAsync<Dictionary<string, List<JsonElement>>>(
            "/api/depthchart/TB", Json);

        var lwr = chart!["LWR"];
        lwr[0].GetProperty("positionDepth").GetInt32().Should().Be(0);
        lwr[0].GetProperty("player").GetProperty("number").GetInt32().Should().Be(1); // Darden now starter
    }

    [Fact]
    public async Task PlayerNotOnChart_Returns404()
    {
        var response = await _client.DeleteAsync(
            "/api/depthchartentry/TB?position=QB&playerNumber=99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UnknownTeam_Returns404()
    {
        var response = await _client.DeleteAsync(
            "/api/depthchartentry/UNKNOWN?position=QB&playerNumber=12");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}


public class BulkAddPlayersTests(DepthChartApiFactory factory) : IClassFixture<DepthChartApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task BulkAddNewPlayers_ReturnsOk()
    {
        var payload = new
        {
            teamId = "TB",
            entries = new[]
            {
                new { teamId = "TB", position = "K", positionDepth = (int?)0, player = new { number = 2, name = "Ryan Succop" } },
                new { teamId = "TB", position = "K", positionDepth = (int?)1, player = new { number = 19, name = "Jose Borregales" } }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/depthchartentries/bulk", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task BulkAddPlayers_AppearsInFullChart()
    {
        var payload = new
        {
            teamId = "TB",
            entries = new[]
            {
                new { teamId = "TB", position = "P", positionDepth = (int?)null, player = new { number = 5, name = "Jake Camarda" } }
            }
        };

        await _client.PostAsJsonAsync("/api/depthchartentries/bulk", payload);

        var chart = await _client.GetFromJsonAsync<Dictionary<string, List<JsonElement>>>(
            "/api/depthchart/TB", Json);

        chart!.Should().ContainKey("P");
        chart["P"][0].GetProperty("player").GetProperty("name").GetString().Should().Be("Jake Camarda");
    }

    [Fact]
    public async Task BulkAddToUnknownTeam_Returns404()
    {
        var payload = new
        {
            teamId = "UNKNOWN",
            entries = new[]
            {
                new { teamId = "UNKNOWN", position = "QB", positionDepth = (int?)null, player = new { number = 12, name = "Test Player" } }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/depthchartentries/bulk", payload);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task BulkAddWithEmptyEntries_Returns400()
    {
        var payload = new { teamId = "TB", entries = Array.Empty<object>() };

        var response = await _client.PostAsJsonAsync("/api/depthchartentries/bulk", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task BulkAddWithInvalidEntry_Returns400()
    {
        var payload = new
        {
            teamId = "TB",
            entries = new[]
            {
                new { teamId = "TB", position = "", positionDepth = (int?)null, player = new { number = 0, name = "" } }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/depthchartentries/bulk", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task BulkAddMultiplePositions_AllAppearInFullChart()
    {
        var payload = new
        {
            teamId = "TB",
            entries = new[]
            {
                new { teamId = "TB", position = "SS", positionDepth = (int?)null, player = new { number = 30, name = "Jordan Whitehead" } },
                new { teamId = "TB", position = "FS", positionDepth = (int?)null, player = new { number = 32, name = "Antoine Winfield Jr." } }
            }
        };

        await _client.PostAsJsonAsync("/api/depthchartentries/bulk", payload);

        var chart = await _client.GetFromJsonAsync<Dictionary<string, List<JsonElement>>>(
            "/api/depthchart/TB", Json);

        chart!.Should().ContainKey("SS");
        chart!.Should().ContainKey("FS");
        chart["SS"][0].GetProperty("player").GetProperty("number").GetInt32().Should().Be(30);
        chart["FS"][0].GetProperty("player").GetProperty("number").GetInt32().Should().Be(32);
    }
}
