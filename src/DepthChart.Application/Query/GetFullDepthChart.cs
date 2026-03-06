using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Query;

public class GetFullDepthChartRequest : IRequest<Dictionary<string, List<DepthChartSlotDto>>?>
{
    public string TeamId { get; set; } = string.Empty;
}

public class GetFullDepthChartHandler : IRequestHandler<GetFullDepthChartRequest, Dictionary<string, List<DepthChartSlotDto>>?>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetFullDepthChartHandler> _logger;

    public GetFullDepthChartHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<GetFullDepthChartHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Dictionary<string, List<DepthChartSlotDto>>?> Handle(GetFullDepthChartRequest request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId);
        if (team is null)
        {
            _logger.LogError("Team not found for Id: {TeamId}", request.TeamId);
            return null;
        }

        var slotsByPosition = team.DepthChartEntries
            .GroupBy(e => e.Position)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(e => e.PositionDepth)
                      .Select(e => _mapper.Map<DepthChartSlotDto>(e))
                      .ToList());

        _logger.LogInformation("Full depth chart retrieved for team {TeamId}", request.TeamId);
        return slotsByPosition;
    }
}
