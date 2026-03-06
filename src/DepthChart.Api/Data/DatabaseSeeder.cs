using DepthChart.Domain.Enums;
using DepthChart.Domain.Models;
using DepthChart.Persistence.Context;

namespace DepthChart.Api.Data;

public static class DatabaseSeeder
{
    public static void Seed(DepthChartDbContext db)
    {
        db.Teams.Add(new Team { Id = "TB", Name = "Tampa Bay Buccaneers", Sport = Sport.NFL });

        db.DepthChartEntries.AddRange(
            new DepthChartEntry { TeamId = "TB", Position = "QB", PositionDepth = 0, Player = new Player { Name = "Tom Brady", Number = 12 } },
            new DepthChartEntry { TeamId = "TB", Position = "QB", PositionDepth = 1, Player = new Player { Name = "Blaine Gabbert", Number = 11 } },
            new DepthChartEntry { TeamId = "TB", Position = "QB", PositionDepth = 2, Player = new Player { Name = "Kyle Trask", Number = 2 } },
            new DepthChartEntry { TeamId = "TB", Position = "RB", PositionDepth = 0, Player = new Player { Name = "Leonard Fournette", Number = 7 } },
            new DepthChartEntry { TeamId = "TB", Position = "RB", PositionDepth = 1, Player = new Player { Name = "Ronald Jones II", Number = 27 } },
            new DepthChartEntry { TeamId = "TB", Position = "RB", PositionDepth = 2, Player = new Player { Name = "Ke'Shawn Vaughn", Number = 21 } },
            new DepthChartEntry { TeamId = "TB", Position = "RB", PositionDepth = 3, Player = new Player { Name = "Giovani Bernard", Number = 25 } },
            new DepthChartEntry { TeamId = "TB", Position = "LWR", PositionDepth = 0, Player = new Player { Name = "Mike Evans", Number = 13 } },
            new DepthChartEntry { TeamId = "TB", Position = "LWR", PositionDepth = 1, Player = new Player { Name = "Jaelon Darden", Number = 1 } },
            new DepthChartEntry { TeamId = "TB", Position = "LWR", PositionDepth = 2, Player = new Player { Name = "Scott Miller", Number = 10 } },
            new DepthChartEntry { TeamId = "TB", Position = "RWR", PositionDepth = 0, Player = new Player { Name = "Tyler Johnson", Number = 18 } },
            new DepthChartEntry { TeamId = "TB", Position = "RWR", PositionDepth = 1, Player = new Player { Name = "Breshad Perriman", Number = 16 } },
            new DepthChartEntry { TeamId = "TB", Position = "LT", PositionDepth = 0, Player = new Player { Name = "Donovan Smith", Number = 76 } },
            new DepthChartEntry { TeamId = "TB", Position = "LT", PositionDepth = 1, Player = new Player { Name = "Josh Wells", Number = 72 } },
            new DepthChartEntry { TeamId = "TB", Position = "RT", PositionDepth = 0, Player = new Player { Name = "Tristan Wirfs", Number = 78 } },
            new DepthChartEntry { TeamId = "TB", Position = "RT", PositionDepth = 1, Player = new Player { Name = "Josh Wells", Number = 72 } },
            new DepthChartEntry { TeamId = "TB", Position = "LG", PositionDepth = 0, Player = new Player { Name = "Ali Marpet", Number = 74 } },
            new DepthChartEntry { TeamId = "TB", Position = "LG", PositionDepth = 1, Player = new Player { Name = "Nick Leverett", Number = 60 } },
            new DepthChartEntry { TeamId = "TB", Position = "C", PositionDepth = 0, Player = new Player { Name = "Ryan Jensen", Number = 66 } },
            new DepthChartEntry { TeamId = "TB", Position = "C", PositionDepth = 1, Player = new Player { Name = "Robert Hainsey", Number = 70 } },
            new DepthChartEntry { TeamId = "TB", Position = "RG", PositionDepth = 0, Player = new Player { Name = "Alex Cappa", Number = 65 } },
            new DepthChartEntry { TeamId = "TB", Position = "RG", PositionDepth = 1, Player = new Player { Name = "Aaron Stinnie", Number = 64 } },
            new DepthChartEntry { TeamId = "TB", Position = "TE", PositionDepth = 0, Player = new Player { Name = "Rob Gronkowski", Number = 87 } },
            new DepthChartEntry { TeamId = "TB", Position = "TE", PositionDepth = 1, Player = new Player { Name = "OJ Howard", Number = 80 } },
            new DepthChartEntry { TeamId = "TB", Position = "TE", PositionDepth = 2, Player = new Player { Name = "Cameron Brate", Number = 84 } }
        );

        db.SaveChanges();
    }
}
