using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Interfaces;
using DepthChart.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Command;

public class BulkAddPlayersToDepthChartRequest : IRequest<(bool Success, string Message)>
{
    public string TeamId { get; set; } = string.Empty;
    public List<DepthChartEntryDto> Entries { get; set; } = [];
}

public class BulkAddPlayersToDepthChartHandler : IRequestHandler<BulkAddPlayersToDepthChartRequest, (bool Success, string Message)>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<BulkAddPlayersToDepthChartHandler> _logger;

    public BulkAddPlayersToDepthChartHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<BulkAddPlayersToDepthChartHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<(bool Success, string Message)> Handle(BulkAddPlayersToDepthChartRequest request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId);
        if (team is null)
        {
            _logger.LogError("Team not found for Id: {TeamId}", request.TeamId);
            return (false, "Team not found");
        }

        foreach (var entry in request.Entries)
        {
            var player = _mapper.Map<Player>(entry.Player);
            team.AddPlayerToDepthChart(entry.Position, player, entry.PositionDepth);
        }

        await _teamRepository.UpdateAsync(team);
        _logger.LogInformation("{Count} players added to depth chart for team {TeamId}", request.Entries.Count, team.Id);
        return (true, string.Empty);
    }
}
