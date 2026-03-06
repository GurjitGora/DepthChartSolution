using AutoMapper;
using DepthChart.Application.Query;
using DepthChart.Domain.Models;
using DepthChart.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace DepthChart.Application.Tests.QueryHandlers;

public class GetBackupsHandlerTests
{
    private readonly Mock<ITeamRepository> _mockRepo = new();
    private readonly Mock<ILogger<GetBackupsHandler>> _mockLogger = new();
    private readonly IMapper _mapper = AutoMapperSetup.Initialize();

    [Fact]
    public async Task Handle_PlayerHasBackups_ShouldReturnBackups()
    {
        var handler = new GetBackupsHandler(_mockRepo.Object, _mapper, _mockLogger.Object);

        var team = new Team { Id = "TB" };
        team.AddPlayerToDepthChart("QB", new Player { Number = 12, Name = "Tom Brady" }, 0);
        team.AddPlayerToDepthChart("QB", new Player { Number = 11, Name = "Blaine Gabbert" }, 1);
        team.AddPlayerToDepthChart("QB", new Player { Number = 2, Name = "Kyle Trask" }, 2);

        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var result = await handler.Handle(new GetBackupsRequest
        {
            TeamId = "TB", Position = "QB", PlayerNumber = 12
        }, CancellationToken.None);

        result.Should().NotBeNull().And.HaveCount(2);
        result!.Should().Contain(p => p.Number == 11 && p.Name == "Blaine Gabbert");
        result.Should().Contain(p => p.Number == 2 && p.Name == "Kyle Trask");
    }

    [Fact]
    public async Task Handle_PlayerIsLast_ShouldReturnEmpty()
    {
        var handler = new GetBackupsHandler(_mockRepo.Object, _mapper, _mockLogger.Object);

        var team = new Team { Id = "TB" };
        team.AddPlayerToDepthChart("QB", new Player { Number = 12, Name = "Tom Brady" }, 0);
        team.AddPlayerToDepthChart("QB", new Player { Number = 2, Name = "Kyle Trask" }, 1);

        _mockRepo.Setup(r => r.GetByIdAsync("TB")).ReturnsAsync(team);

        var result = await handler.Handle(new GetBackupsRequest
        {
            TeamId = "TB", Position = "QB", PlayerNumber = 2
        }, CancellationToken.None);

        result.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public async Task Handle_TeamNotFound_ShouldReturnNull()
    {
        var handler = new GetBackupsHandler(_mockRepo.Object, _mapper, _mockLogger.Object);
        _mockRepo.Setup(r => r.GetByIdAsync("UNKNOWN")).ReturnsAsync((Team?)null);

        var result = await handler.Handle(new GetBackupsRequest
        {
            TeamId = "UNKNOWN", Position = "QB", PlayerNumber = 12
        }, CancellationToken.None);

        result.Should().BeNull();
    }
}
