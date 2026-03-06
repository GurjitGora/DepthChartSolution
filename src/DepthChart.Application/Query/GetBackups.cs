using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Query;

public class GetBackupsRequest : IRequest<List<PlayerDto>?>
{
    public string TeamId { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int PlayerNumber { get; set; }
}

public class GetBackupsHandler : IRequestHandler<GetBackupsRequest, List<PlayerDto>?>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetBackupsHandler> _logger;

    public GetBackupsHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<GetBackupsHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<PlayerDto>?> Handle(GetBackupsRequest request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId);
        if (team is null)
        {
            _logger.LogError("Team not found for Id: {TeamId}", request.TeamId);
            return null;
        }

        var backups = team.GetBackups(request.Position, request.PlayerNumber);
        _logger.LogInformation("Retrieved {Count} backups for player {PlayerNumber}", backups.Count, request.PlayerNumber);
        return backups.Select(p => _mapper.Map<PlayerDto>(p)).ToList();
    }
}
