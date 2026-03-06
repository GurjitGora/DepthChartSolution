using DepthChart.Application.Command;
using DepthChart.Application.Mapping;
using DepthChart.Application.Validations;
using DepthChart.Application.DTO;
using DepthChart.Domain.Interfaces;
using DepthChart.Persistence.Context;
using DepthChart.Persistence.Repository;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace DepthChart.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDepthChartServices(this IServiceCollection services)
    {
        services.AddDbContext<DepthChartDbContext>(options =>
            options.UseInMemoryDatabase("DepthChartDB"));

        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddAutoMapper(typeof(DepthChartProfile));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<AddPlayerToDepthChartRequest>());
        services.AddScoped<IValidator<TeamDto>, TeamDtoValidator>();
        services.AddScoped<IValidator<DepthChartEntryDto>, DepthChartEntryDtoValidator>();
        services.AddScoped<IValidator<BulkAddPlayersToDepthChartRequest>, BulkAddPlayersToDepthChartValidator>();

        return services;
    }

    public static IServiceCollection AddDepthChartSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Depth Chart API", Version = "v1" }));

        return services;
    }
}
