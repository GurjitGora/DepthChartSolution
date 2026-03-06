using DepthChart.Application.Command;
using DepthChart.Application.DTO;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace DepthChart.Api.Endpoints;

public static class DepthChartCommandEndpoints
{
    public static IEndpointRouteBuilder MapDepthChartCommandEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/depthchartentry", async (
            IValidator<DepthChartEntryDto> validator,
            IMediator mediator,
            [FromBody] DepthChartEntryDto entry) =>
        {
            ValidationResult validation = await validator.ValidateAsync(entry);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var (success, message) = await mediator.Send(new AddPlayerToDepthChartRequest { DepthChartEntry = entry });
            return success ? Results.Ok() : Results.NotFound(message);
        })
        .WithName("AddPlayerToDepthChart")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Add player to depth chart",
            Description = "Adds a single player to the depth chart for the specified team and position.",
            Tags = [new OpenApiTag { Name = "Command" }]
        });

        app.MapPost("/api/depthchartentries/bulk", async (
            IValidator<BulkAddPlayersToDepthChartRequest> validator,
            IMediator mediator,
            [FromBody] BulkAddPlayersToDepthChartRequest request) =>
        {
            ValidationResult validation = await validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var (success, message) = await mediator.Send(request);
            return success ? Results.Ok() : Results.NotFound(message);
        })
        .WithName("BulkAddPlayersToDepthChart")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Bulk add players to depth chart",
            Description = "Adds multiple players to the depth chart for a team in a single request.",
            Tags = [new OpenApiTag { Name = "Command" }]
        });

        app.MapDelete("/api/depthchartentry/{teamId}", async (
            IMediator mediator,
            [FromRoute] string teamId,
            string position,
            int playerNumber) =>
        {
            var player = await mediator.Send(new RemovePlayerFromDepthChartRequest
            {
                TeamId = teamId,
                Position = position,
                PlayerNumber = playerNumber
            });

            return player is null ? Results.NotFound() : Results.Ok(player);
        })
        .WithName("RemovePlayerFromDepthChart")
        .Produces<PlayerDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Remove player from depth chart",
            Description = "Removes a player from the depth chart and returns the removed player.",
            Tags = [new OpenApiTag { Name = "Command" }]
        });

        return app;
    }
}
