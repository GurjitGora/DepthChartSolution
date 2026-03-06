using AutoMapper;
using DepthChart.Application.DTO;
using DepthChart.Domain.Models;

namespace DepthChart.Application.Mapping;

public class DepthChartProfile : Profile
{
    public DepthChartProfile()
    {
        CreateMap<Player, PlayerDto>().ReverseMap();
        CreateMap<Team, TeamDto>().ReverseMap();
        CreateMap<DepthChartEntry, DepthChartEntryDto>().ReverseMap();
        CreateMap<DepthChartEntry, DepthChartSlotDto>();
    }
}
