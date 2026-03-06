using DepthChart.Api.Data;
using DepthChart.Api.Endpoints;
using DepthChart.Api.Extensions;
using DepthChart.Api.Middlewares;
using DepthChart.Persistence.Context;

namespace DepthChart.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDepthChartServices();
        builder.Services.AddDepthChartSwagger();

        var app = builder.Build();

        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        using (var scope = app.Services.CreateScope())
        {
            DatabaseSeeder.Seed(scope.ServiceProvider.GetRequiredService<DepthChartDbContext>());
        }

        app.MapTeamEndpoints();
        app.MapDepthChartCommandEndpoints();
        app.MapDepthChartQueryEndpoints();

        await app.RunAsync();
    }
}
