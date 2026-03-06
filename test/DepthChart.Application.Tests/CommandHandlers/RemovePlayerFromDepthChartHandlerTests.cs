using AutoMapper;
using DepthChart.Application.Command;
using DepthChart.Domain.Models;
using DepthChart.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace DepthChart.Application.Tests.CommandHandlers;

public class RemovePlayerFromDepthChartHandlerTests
{
    private readonly Mock<ITeamRepository> _mockRepo = new();
    private readonly Mock<ILogger<RemovePlayerFromDepthChartHandler>> _mockLogger = new();
    private readonly IMapper _mapper = AutoMapperSetup.Initialize();

    [Fact]
    public async Task Handle_PlayerExists_ShouldRemoveAndReturnPlayerDto()
    {
        var handler = new RemovePlayerFromDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);

        var team = new Team { Id = "TB" };
        team.AddPlayerToDepthChart("QB", new Player { Number = 12, Name = "Tom Brady" }, 0);
        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var request = new RemovePlayerFromDepthChartRequest
        {
            TeamId = "TB",
            Position = "QB",
            PlayerNumber = 12
        };

        var result = await handler.Handle(request, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Number.Should().Be(12);
        result.Name.Should().Be("Tom Brady");
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Team>()), Times.Once);
    }

    [Fact]
    public async Task Handle_PlayerNotInPosition_ShouldReturnNull()
    {
        var handler = new RemovePlayerFromDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);

        var team = new Team { Id = "TB" };
        team.AddPlayerToDepthChart("QB", new Player { Number = 12, Name = "Tom Brady" }, 0);
        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var request = new RemovePlayerFromDepthChartRequest
        {
            TeamId = "TB",
            Position = "QB",
            PlayerNumber = 99
        };

        var result = await handler.Handle(request, CancellationToken.None);

        result.Should().BeNull();
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Team>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TeamNotFound_ShouldReturnNull()
    {
        var handler = new RemovePlayerFromDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        _mockRepo.Setup(r => r.GetByIdAsync("UNKNOWN")).ReturnsAsync((Team?)null);

        var request = new RemovePlayerFromDepthChartRequest
        {
            TeamId = "UNKNOWN",
            Position = "QB",
            PlayerNumber = 12
        };

        var result = await handler.Handle(request, CancellationToken.None);

        result.Should().BeNull();
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Team>()), Times.Never);
    }
}
