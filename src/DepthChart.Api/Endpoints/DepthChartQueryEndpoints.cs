using DepthChart.Application.DTO;
using DepthChart.Application.Query;
using DepthChart.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace DepthChart.Api.Endpoints;

public static class DepthChartQueryEndpoints
{
    public static IEndpointRouteBuilder MapDepthChartQueryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/depthchart/{teamId}/backups", async (
            IMediator mediator,
            [FromRoute] string teamId,
            string position,
            int playerNumber) =>
        {
            var backups = await mediator.Send(new GetBackupsRequest
            {
                TeamId = teamId,
                Position = position,
                PlayerNumber = playerNumber
            });

            return backups is null ? Results.NotFound("Team not found.") : Results.Ok(backups);
        })
        .WithName("GetBackups")
        .Produces<List<PlayerDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Get backups for a player",
            Description = "Returns all players ranked below the specified player at the given position.",
            Tags = [new OpenApiTag { Name = "Query" }]
        });

        app.MapGet("/api/depthchart/{teamId}", async (
            IMediator mediator,
            [FromRoute] string teamId) =>
        {
            var chart = await mediator.Send(new GetFullDepthChartRequest { TeamId = teamId });
            return chart is null ? Results.NotFound("Team not found.") : Results.Ok(chart);
        })
        .WithName("GetFullDepthChart")
        .Produces<Dictionary<string, List<DepthChartSlotDto>>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Get full depth chart",
            Description = "Returns the full depth chart for the specified team.",
            Tags = [new OpenApiTag { Name = "Query" }]
        });

        app.MapGet("/api/teams/{sport}", async (
            IMediator mediator,
            [FromRoute] Sport sport) =>
        {
            var teams = await mediator.Send(new GetTeamsBySportRequest { Sport = sport });
            return teams.Count == 0 ? Results.NotFound("No teams found for this sport.") : Results.Ok(teams);
        })
        .WithName("GetTeamsBySport")
        .Produces<List<TeamDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Get teams by sport",
            Description = "Returns all teams registered for the specified sport.",
            Tags = [new OpenApiTag { Name = "Query" }]
        });

        return app;
    }
}
