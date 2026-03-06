using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Enums;
using DepthChart.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Query;

public class GetTeamsBySportRequest : IRequest<List<TeamDto>>
{
    public Sport Sport { get; set; }
}

public class GetTeamsBySportHandler : IRequestHandler<GetTeamsBySportRequest, List<TeamDto>>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTeamsBySportHandler> _logger;

    public GetTeamsBySportHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<GetTeamsBySportHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<TeamDto>> Handle(GetTeamsBySportRequest request, CancellationToken cancellationToken)
    {
        var teams = await _teamRepository.GetTeamsBySportAsync(request.Sport);
        _logger.LogInformation("Retrieved {Count} teams for sport {Sport}", teams.Count, request.Sport);
        return teams.Select(t => _mapper.Map<TeamDto>(t)).ToList();
    }
}
