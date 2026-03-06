namespace DepthChart.Application.DTO;

public class DepthChartEntryDto
{
    public string TeamId { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int? PositionDepth { get; set; }
    public PlayerDto Player { get; set; } = new();
}
