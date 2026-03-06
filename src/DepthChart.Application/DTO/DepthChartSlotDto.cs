namespace DepthChart.Application.DTO;

public class DepthChartSlotDto
{
    public int? PositionDepth { get; set; }
    public PlayerDto Player { get; set; } = new();
}
