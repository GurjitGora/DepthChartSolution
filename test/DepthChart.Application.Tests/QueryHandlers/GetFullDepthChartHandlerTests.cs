using AutoMapper;
using DepthChart.Application.Query;
using DepthChart.Domain.Models;
using DepthChart.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace DepthChart.Application.Tests.QueryHandlers;

public class GetFullDepthChartHandlerTests
{
    private readonly Mock<ITeamRepository> _mockRepo = new();
    private readonly Mock<ILogger<GetFullDepthChartHandler>> _mockLogger = new();
    private readonly IMapper _mapper = AutoMapperSetup.Initialize();

    [Fact]
    public async Task Handle_ShouldReturnGroupedDepthChart()
    {
        var handler = new GetFullDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);

        var team = new Team { Id = "TB" };
        team.AddPlayerToDepthChart("QB", new Player { Number = 12, Name = "Tom Brady" }, 0);
        team.AddPlayerToDepthChart("QB", new Player { Number = 11, Name = "Blaine Gabbert" }, 1);
        team.AddPlayerToDepthChart("LWR", new Player { Number = 13, Name = "Mike Evans" }, 0);
        team.AddPlayerToDepthChart("LWR", new Player { Number = 1, Name = "Jaelon Darden" }, 1);

        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var result = await handler.Handle(new GetFullDepthChartRequest { TeamId = "TB" }, CancellationToken.None);

        result.Should().NotBeNull().And.HaveCount(2);
        result!["QB"].Should().HaveCount(2)
            .And.Contain(e => e.Player.Name == "Tom Brady" && e.PositionDepth == 0)
            .And.Contain(e => e.Player.Name == "Blaine Gabbert" && e.PositionDepth == 1);
        result["LWR"].Should().HaveCount(2)
            .And.Contain(e => e.Player.Name == "Mike Evans")
            .And.Contain(e => e.Player.Name == "Jaelon Darden");
    }

    [Fact]
    public async Task Handle_EmptyTeam_ShouldReturnEmptyDictionary()
    {
        var handler = new GetFullDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        var team = new Team { Id = "TB" };
        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var result = await handler.Handle(new GetFullDepthChartRequest { TeamId = "TB" }, CancellationToken.None);

        result.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public async Task Handle_TeamNotFound_ShouldReturnNull()
    {
        var handler = new GetFullDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        _mockRepo.Setup(r => r.GetByIdAsync("UNKNOWN")).ReturnsAsync((Team?)null);

        var result = await handler.Handle(new GetFullDepthChartRequest { TeamId = "UNKNOWN" }, CancellationToken.None);

        result.Should().BeNull();
    }
}
