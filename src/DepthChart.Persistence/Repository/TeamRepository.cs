using DepthChart.Domain.Enums;
using DepthChart.Domain.Models;
using DepthChart.Persistence.Context;
using DepthChart.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DepthChart.Persistence.Repository;

public class TeamRepository : ITeamRepository
{
    private readonly DepthChartDbContext _context;

    public TeamRepository(DepthChartDbContext context)
    {
        _context = context;
    }

    public async Task<Team?> GetByIdAsync(string teamId)
    {
        return await _context.Teams
            .Where(t => t.Id == teamId)
            .Include(t => t.DepthChartEntries)
            .ThenInclude(e => e.Player)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(Team team)
    {
        await _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Team team)
    {
        _context.Teams.Update(team);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Team team)
    {
        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Team>> GetTeamsBySportAsync(Sport sport)
    {
        return await _context.Teams
            .Where(t => t.Sport == sport)
            .ToListAsync();
    }
}
