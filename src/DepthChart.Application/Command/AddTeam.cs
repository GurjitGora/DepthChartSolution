using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Models;
using DepthChart.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DepthChart.Application.Command;

public class AddTeamRequest : IRequest<TeamDto>
{
    public TeamDto Team { get; set; } = new();
}

public class AddTeamHandler : IRequestHandler<AddTeamRequest, TeamDto>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<AddTeamHandler> _logger;

    public AddTeamHandler(ITeamRepository teamRepository, IMapper mapper, ILogger<AddTeamHandler> logger)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TeamDto> Handle(AddTeamRequest request, CancellationToken cancellationToken)
    {
        var team = _mapper.Map<Team>(request.Team);
        await _teamRepository.AddAsync(team);
        _logger.LogInformation("Team {TeamId} added successfully", team.Id);
        return _mapper.Map<TeamDto>(team);
    }
}
