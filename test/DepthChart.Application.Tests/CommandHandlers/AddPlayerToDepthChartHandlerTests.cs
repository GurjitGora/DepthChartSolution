using AutoMapper;
using DepthChart.Application.Command;
using DepthChart.Application.DTO;
using DepthChart.Domain.Enums;
using DepthChart.Domain.Models;
using DepthChart.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace DepthChart.Application.Tests.CommandHandlers;

public class AddPlayerToDepthChartHandlerTests
{
    private readonly Mock<ITeamRepository> _mockRepo = new();
    private readonly Mock<ILogger<AddPlayerToDepthChartHandler>> _mockLogger = new();
    private readonly IMapper _mapper = AutoMapperSetup.Initialize();

    [Fact]
    public async Task Handle_TeamExists_NoDepthSpecified_ShouldAppendPlayer()
    {
        var handler = new AddPlayerToDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        var team = new Team("TB", "Tampa Bay", Sport.NFL);
        team.AddPlayerToDepthChart("QB", new Player(1, "Existing Player", 1), 0);

        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var request = new AddPlayerToDepthChartRequest
        {
            DepthChartEntry = new DepthChartEntryDto
            {
                TeamId = "TB",
                Position = "QB",
                Player = new PlayerDto { Name = "Tom Brady", Number = 12 }
            }
        };

        var (success, _) = await handler.Handle(request, CancellationToken.None);

        success.Should().BeTrue();
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Team>(t =>
            t.DepthChartEntries.Any(e =>
                e.Position == "QB" &&
                e.Player.Number == 12 &&
                e.PositionDepth == 1))), Times.Once);
    }

    [Fact]
    public async Task Handle_TeamExists_DepthSpecified_ShouldInsertAtPosition()
    {
        var handler = new AddPlayerToDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        var team = new Team("TB", "Tampa Bay", Sport.NFL);
        team.AddPlayerToDepthChart("QB", new Player(1, "Existing Player", 1), 1);

        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var request = new AddPlayerToDepthChartRequest
        {
            DepthChartEntry = new DepthChartEntryDto
            {
                TeamId = "TB",
                Position = "QB",
                PositionDepth = 0,
                Player = new PlayerDto { Name = "Tom Brady", Number = 12 }
            }
        };

        var (success, _) = await handler.Handle(request, CancellationToken.None);

        success.Should().BeTrue();
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Team>(t =>
            t.DepthChartEntries.Any(e =>
                e.Position == "QB" &&
                e.Player.Number == 12 &&
                e.PositionDepth == 0))), Times.Once);
    }

    [Fact]
    public async Task Handle_TeamNotFound_ShouldReturnFailure()
    {
        var handler = new AddPlayerToDepthChartHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        _mockRepo.Setup(r => r.GetByIdAsync("UNKNOWN")).ReturnsAsync((Team?)null);

        var request = new AddPlayerToDepthChartRequest
        {
            DepthChartEntry = new DepthChartEntryDto
            {
                TeamId = "UNKNOWN",
                Position = "QB",
                Player = new PlayerDto { Name = "Tom Brady", Number = 12 }
            }
        };

        var (success, message) = await handler.Handle(request, CancellationToken.None);

        success.Should().BeFalse();
        message.Should().NotBeEmpty();
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Team>()), Times.Never);
    }
}
