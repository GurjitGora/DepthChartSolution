using DepthChart.Domain.Enums;
using DepthChart.Domain.Models;

namespace DepthChart.Domain.Interfaces;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(string teamId);
    Task AddAsync(Team team);
    Task UpdateAsync(Team team);
    Task RemoveAsync(Team team);
    Task<List<Team>> GetTeamsBySportAsync(Sport sport);
}
