namespace DepthChart.Domain.Models;

public class DepthChartEntry
{
    public int Id { get; set; }
    public string TeamId { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int PositionDepth { get; set; }
    public Player Player { get; set; } = new();

    public DepthChartEntry() { }

    public DepthChartEntry(string teamId, string position, int positionDepth, Player player)
    {
        TeamId = teamId;
        Position = position;
        Player = player;
        PositionDepth = positionDepth;
    }

    public void ShiftDown() => PositionDepth++;

    public void ShiftUp() => PositionDepth--;
}
