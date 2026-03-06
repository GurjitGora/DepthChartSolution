using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Command;

public class RemovePlayerFromDepthChartRequest : IRequest<PlayerDto?>
{
    public string TeamId { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int PlayerNumber { get; set; }
}

public class RemovePlayerFromDepthChartHandler : IRequestHandler<RemovePlayerFromDepthChartRequest, PlayerDto?>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<RemovePlayerFromDepthChartHandler> _logger;

    public RemovePlayerFromDepthChartHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<RemovePlayerFromDepthChartHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PlayerDto?> Handle(RemovePlayerFromDepthChartRequest request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId);
        if (team is null)
        {
            _logger.LogError("Team not found for Id: {TeamId}", request.TeamId);
            return null;
        }

        var entry = team.DepthChartEntries.FirstOrDefault(e => e.Player.Number == request.PlayerNumber && e.Position == request.Position);
        if (entry is null)
        {
            _logger.LogError("Player {PlayerNumber} not found in position {Position}", request.PlayerNumber, request.Position);
            return null;
        }

        team.RemovePlayerFromDepthChart(request.Position, request.PlayerNumber);
        await _teamRepository.UpdateAsync(team);
        _logger.LogInformation("Player {PlayerNumber} removed from depth chart", request.PlayerNumber);

        return _mapper.Map<PlayerDto>(entry.Player);
    }
}
