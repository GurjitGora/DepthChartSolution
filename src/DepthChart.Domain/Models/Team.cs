using DepthChart.Domain.Enums;

namespace DepthChart.Domain.Models;

public class Team
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Sport Sport { get; set; }

    private readonly List<DepthChartEntry> _depthChartEntries = new();
    public IReadOnlyCollection<DepthChartEntry> DepthChartEntries => _depthChartEntries.AsReadOnly();

    public Team() { }

    public Team(string id, string name, Sport sport)
    {
        Id = id;
        Name = name;
        Sport = sport;
    }

    public void AddPlayerToDepthChart(string position, Player player, int? positionDepth = null)
    {
        if (_depthChartEntries.Any(e => e.Player.Number == player.Number && e.Position == position))
            return;

        int targetDepth = positionDepth ?? _depthChartEntries.Count(e => e.Position == position);

        foreach (var existing in _depthChartEntries.Where(e => e.Position == position && e.PositionDepth >= targetDepth))
            existing.ShiftDown();

        _depthChartEntries.Add(new DepthChartEntry(Id, position, targetDepth, player));
    }

    public void RemovePlayerFromDepthChart(string position, int playerNumber)
    {
        var entry = _depthChartEntries.FirstOrDefault(e => e.Position == position && e.Player.Number == playerNumber);
        if (entry is null) return;

        _depthChartEntries.Remove(entry);

        foreach (var below in _depthChartEntries.Where(e => e.Position == position && e.PositionDepth > entry.PositionDepth))
            below.ShiftUp();
    }

    public List<Player> GetBackups(string position, int playerNumber)
    {
        var entry = _depthChartEntries.FirstOrDefault(e => e.Position == position && e.Player.Number == playerNumber);
        if (entry is null) return [];

        return _depthChartEntries
            .Where(e => e.Position == position && e.PositionDepth > entry.PositionDepth)
            .OrderBy(e => e.PositionDepth)
            .Select(e => e.Player)
            .ToList();
    }
}
