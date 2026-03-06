using DepthChart.Api;
using DepthChart.Persistence.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DepthChart.Api.Tests;

/// <summary>
/// Each instance uses a unique in-memory database name so test classes
/// never share mutable state, regardless of execution order.
/// </summary>
public class DepthChartApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var existing = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<DepthChartDbContext>));

            if (existing != null)
                services.Remove(existing);

            services.AddDbContext<DepthChartDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }
}
