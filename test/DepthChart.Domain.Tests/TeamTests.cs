using DepthChart.Domain.Models;
using FluentAssertions;

namespace DepthChart.Domain.Tests;

public class TeamTests
{
    [Fact]
    public void AddPlayerToDepthChart_ShouldAddPlayerAtSpecifiedDepth()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player = new Player { Name = "Tom Brady", Number = 12 };

        team.AddPlayerToDepthChart("QB", player, 0);

        team.DepthChartEntries.Should().HaveCount(1);
        team.DepthChartEntries.First().Position.Should().Be("QB");
        team.DepthChartEntries.First().PositionDepth.Should().Be(0);
        team.DepthChartEntries.First().Player.Should().Be(player);
    }

    [Fact]
    public void AddPlayerToDepthChart_WithoutDepth_ShouldAppendToEnd()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player1 = new Player { Name = "Tom Brady", Number = 12 };
        var player2 = new Player { Name = "Blaine Gabbert", Number = 11 };

        team.AddPlayerToDepthChart("QB", player1);
        team.AddPlayerToDepthChart("QB", player2);

        var entries = team.DepthChartEntries.OrderBy(e => e.PositionDepth).ToList();
        entries[0].Player.Should().Be(player1);
        entries[1].Player.Should().Be(player2);
        entries[1].PositionDepth.Should().Be(1);
    }

    [Fact]
    public void AddPlayerToDepthChart_ShouldShiftPlayersDownWhenDepthIsOccupied()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player1 = new Player { Name = "Player 1", Number = 1 };
        var player2 = new Player { Name = "Player 2", Number = 2 };
        var player3 = new Player { Name = "Player 3", Number = 3 };

        team.AddPlayerToDepthChart("QB", player1, 0);
        team.AddPlayerToDepthChart("QB", player2, 1);
        team.AddPlayerToDepthChart("QB", player3, 1);

        var entries = team.DepthChartEntries.OrderBy(e => e.PositionDepth).ToList();
        entries[0].Player.Should().Be(player1);
        entries[1].Player.Should().Be(player3);
        entries[2].Player.Should().Be(player2);
        entries[2].PositionDepth.Should().Be(2);
    }

    [Fact]
    public void AddPlayerToDepthChart_ShouldShiftPlayersCorrectlyWhenInsertingInMiddle()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player1 = new Player { Name = "Player 1", Number = 1 };
        var player2 = new Player { Name = "Player 2", Number = 2 };
        var player3 = new Player { Name = "Player 3", Number = 3 };

        team.AddPlayerToDepthChart("QB", player1, 0);
        team.AddPlayerToDepthChart("QB", player2, 1);
        team.AddPlayerToDepthChart("QB", player3, 1);

        var entries = team.DepthChartEntries.OrderBy(e => e.PositionDepth).ToList();
        entries[0].Player.Should().Be(player1);
        entries[1].Player.Should().Be(player3);
        entries[2].Player.Should().Be(player2);
    }

    [Fact]
    public void AddPlayerToDepthChart_SamePlayerDifferentPositions_ShouldBothBeTracked()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var joshWells = new Player { Name = "Josh Wells", Number = 72 };

        team.AddPlayerToDepthChart("LT", joshWells, 1);
        team.AddPlayerToDepthChart("RT", joshWells, 1);

        team.DepthChartEntries.Should().HaveCount(2);
        team.DepthChartEntries.Should().Contain(e => e.Position == "LT" && e.Player.Number == 72);
        team.DepthChartEntries.Should().Contain(e => e.Position == "RT" && e.Player.Number == 72);
    }

    [Fact]
    public void AddPlayerToDepthChart_DuplicatePlayerForSamePosition_ShouldBeIgnored()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player = new Player { Name = "Tom Brady", Number = 12 };

        team.AddPlayerToDepthChart("QB", player, 0);
        team.AddPlayerToDepthChart("QB", player, 1);

        team.DepthChartEntries.Should().HaveCount(1);
    }

    [Fact]
    public void AddPlayerToDepthChart_MultiplePositions_ShouldTrackIndependently()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var qbPlayer = new Player { Name = "Tom Brady", Number = 12 };
        var rbPlayer = new Player { Name = "Leonard Fournette", Number = 7 };

        team.AddPlayerToDepthChart("QB", qbPlayer, 0);
        team.AddPlayerToDepthChart("RB", rbPlayer, 0);

        team.DepthChartEntries.Should().Contain(e => e.Position == "QB" && e.Player == qbPlayer);
        team.DepthChartEntries.Should().Contain(e => e.Position == "RB" && e.Player == rbPlayer);
    }

    [Fact]
    public void RemovePlayerFromDepthChart_ShouldRemoveAndShiftBackupsUp()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player1 = new Player { Name = "Player 1", Number = 1 };
        var player2 = new Player { Name = "Player 2", Number = 2 };
        var player3 = new Player { Name = "Player 3", Number = 3 };

        team.AddPlayerToDepthChart("QB", player1, 0);
        team.AddPlayerToDepthChart("QB", player2, 1);
        team.AddPlayerToDepthChart("QB", player3, 2);

        team.RemovePlayerFromDepthChart("QB", 2);

        var entries = team.DepthChartEntries.OrderBy(e => e.PositionDepth).ToList();
        entries.Should().HaveCount(2);
        entries[0].Player.Should().Be(player1);
        entries[1].Player.Should().Be(player3);
        entries[1].PositionDepth.Should().Be(1);
    }

    [Fact]
    public void RemovePlayerFromDepthChart_PlayerNotFound_ShouldDoNothing()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };

        team.RemovePlayerFromDepthChart("QB", 99);

        team.DepthChartEntries.Should().BeEmpty();
    }

    [Fact]
    public void GetBackups_ShouldReturnAllPlayersRankedBelow()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player1 = new Player { Name = "Player 1", Number = 1 };
        var player2 = new Player { Name = "Player 2", Number = 2 };
        var player3 = new Player { Name = "Player 3", Number = 3 };

        team.AddPlayerToDepthChart("QB", player1, 0);
        team.AddPlayerToDepthChart("QB", player2, 1);
        team.AddPlayerToDepthChart("QB", player3, 2);

        var backups = team.GetBackups("QB", 1);

        backups.Should().HaveCount(2);
        backups.Should().Contain(player2);
        backups.Should().Contain(player3);
    }

    [Fact]
    public void GetBackups_ForLastPlayer_ShouldReturnEmpty()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };
        var player1 = new Player { Name = "Player 1", Number = 1 };
        var player2 = new Player { Name = "Player 2", Number = 2 };

        team.AddPlayerToDepthChart("QB", player1, 0);
        team.AddPlayerToDepthChart("QB", player2, 1);

        var backups = team.GetBackups("QB", 2);

        backups.Should().BeEmpty();
    }

    [Fact]
    public void GetBackups_PlayerNotInPosition_ShouldReturnEmpty()
    {
        var team = new Team { Id = "TB", Name = "Tampa Bay" };

        var backups = team.GetBackups("QB", 99);

        backups.Should().BeEmpty();
    }
}
