using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Models;
using DepthChart.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Command;

public class AddPlayerToDepthChartRequest : IRequest<(bool Success, string Message)>
{
    public DepthChartEntryDto DepthChartEntry { get; set; } = new();
}

public class AddPlayerToDepthChartHandler : IRequestHandler<AddPlayerToDepthChartRequest, (bool Success, string Message)>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<AddPlayerToDepthChartHandler> _logger;

    public AddPlayerToDepthChartHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<AddPlayerToDepthChartHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<(bool Success, string Message)> Handle(AddPlayerToDepthChartRequest request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.DepthChartEntry.TeamId);
        if (team is null)
        {
            _logger.LogError("Team not found for Id: {TeamId}", request.DepthChartEntry.TeamId);
            return (false, "Team not found");
        }

        var player = _mapper.Map<Player>(request.DepthChartEntry.Player);
        team.AddPlayerToDepthChart(request.DepthChartEntry.Position, player, request.DepthChartEntry.PositionDepth);

        await _teamRepository.UpdateAsync(team);
        _logger.LogInformation("Player {PlayerNumber} added to depth chart for team {TeamId}", player.Number, team.Id);
        return (true, string.Empty);
    }
}
