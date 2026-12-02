using FootballDatabase.Data.Entities;
using FootballDatabase.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Repositories.Implementations
{
    public class DashboardService
    {
        private readonly IRepository<Match> _matchRepository;
        private readonly IRepository<Team> _teamRepository;
        private readonly IRepository<Goal> _goalRepository;
        private readonly IRepository<Tournament> _tournamentRepository;

        public DashboardService(IRepository<Match> matchRepository, IRepository<Team> teamRepository, IRepository<Goal> goalRepository, IRepository<Tournament> tournamentRepository)
        {
            _matchRepository = matchRepository;
            _teamRepository = teamRepository;
            _goalRepository = goalRepository;
            _tournamentRepository = tournamentRepository;
        }

        public async Task<(int Matches, int Teams, int Goals, int Tournaments)>GetStatisticsAsync()
        {
            int matches = await _matchRepository.CountAsync();
            int teams = await _teamRepository.CountAsync();
            int goals = await _goalRepository.CountAsync();
            int tournaments = await _tournamentRepository.CountAsync();

            return (matches, teams, goals, tournaments);
        }
    }
}
