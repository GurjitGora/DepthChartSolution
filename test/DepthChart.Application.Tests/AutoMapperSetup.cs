using AutoMapper;
using DepthChart.Application.Mapping;

namespace DepthChart.Application.Tests;

public static class AutoMapperSetup
{
    public static IMapper Initialize()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<DepthChartProfile>());
        return config.CreateMapper();
    }
}
