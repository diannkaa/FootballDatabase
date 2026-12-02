using FootballDatabase.Data;
using FootballDatabase.Data.Entities;
using FootballDatabase.Repositories.Implementations;
using FootballDatabase.Services.Implementations;
using FootballDatabase.Services.Import;
using Microsoft.EntityFrameworkCore;

namespace FootballDatabase.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var context = new FootballDbContext();

            context.Database.Migrate();

            var teamRepository = new TeamRepository(context);
            var matchRepository = new MatchRepository(context);
            var goalRepository = new Repository<Goal>(context);
            var tournamentRepository = new Repository<Tournament>(context);
            var locationRepository = new Repository<Location>(context);

            var dashboardService = new DashboardService(matchRepository, teamRepository, goalRepository, tournamentRepository);

            var teamService = new TeamService(teamRepository);
            var matchService = new MatchService(matchRepository, teamRepository, tournamentRepository, locationRepository);
            var matchSearchService = new MatchSearchService(matchRepository);

            var importer = new FootballDataImporter(context);

            Application.Run(new MainForm(importer, teamService, matchService, matchSearchService, dashboardService));
        }
    }
}