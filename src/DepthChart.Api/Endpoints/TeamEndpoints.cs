using DepthChart.Application.Command;
using DepthChart.Application.DTO;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace DepthChart.Api.Endpoints;

public static class TeamEndpoints
{
    public static IEndpointRouteBuilder MapTeamEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/team", async (
            IValidator<TeamDto> validator,
            IMediator mediator,
            [FromBody] TeamDto team) =>
        {
            ValidationResult validation = await validator.ValidateAsync(team);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            var created = await mediator.Send(new AddTeamRequest { Team = team });
            return Results.Ok(created);
        })
        .WithName("AddTeam")
        .Produces<TeamDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .WithOpenApi(x => new OpenApiOperation(x)
        {
            Summary = "Create a team",
            Description = "Adds a new team for the given sport.",
            Tags = [new OpenApiTag { Name = "Command" }]
        });

        return app;
    }
}
