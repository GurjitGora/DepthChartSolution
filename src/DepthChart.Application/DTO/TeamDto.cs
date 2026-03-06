using DepthChart.Domain.Enums;

namespace DepthChart.Application.DTO;

public class TeamDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Sport Sport { get; set; }
}
