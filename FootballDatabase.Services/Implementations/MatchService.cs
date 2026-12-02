using FootballDatabase.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballDatabase.Data.Entities;

namespace FootballDatabase.Services.Implementations
{
    public class MatchService
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IRepository<Tournament> _tournamentRepository;
        private readonly IRepository<Location> _locationRepository;

        public MatchService(IMatchRepository matchRepository, ITeamRepository teamRepository, IRepository<Tournament> tournamentRepository, IRepository<Location> locationRepository)
        {
            _matchRepository = matchRepository;
            _teamRepository = teamRepository;
            _tournamentRepository = tournamentRepository;
            _locationRepository = locationRepository;
        }

        public async Task AddMatchAsync(DateTime date, int homeTeamId, int awayTeamId, int homeScore, int awayScore, int tournamentId, int locationId, bool neutral)
        {
            if (homeTeamId <= 0 || awayTeamId <= 0)
                throw new ArgumentException("Необхідно вибрати обидві команди.");

            if (homeTeamId == awayTeamId)
                throw new ArgumentException("Команди-господарі та гості мають бути різними.");

            if (homeScore < 0 || awayScore < 0)
                throw new ArgumentException("Рахунок не може бути від'ємним.");

            var homeTeam = await _teamRepository.GetByIdAsync(homeTeamId);
            var awayTeam = await _teamRepository.GetByIdAsync(awayTeamId);
            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
            var location = await _locationRepository.GetByIdAsync(locationId);

            if (homeTeam == null || awayTeam == null)
                throw new InvalidOperationException("Одну або обидві команди не знайдено.");

            if (tournament == null)
                throw new InvalidOperationException("Турнір не знайдено.");

            if (location == null)
                throw new InvalidOperationException("Місце проведення не знайдено.");

            var match = new Match
            {
                Date = date,
                HomeTeamId = homeTeamId,
                AwayTeamId = awayTeamId,
                HomeScore = homeScore,
                AwayScore = awayScore,
                TournamentId = tournamentId,
                LocationId = locationId,
                Neutral = neutral
            };

            await _matchRepository.AddAsync(match);
            await _matchRepository.SaveChangesAsync();
        }
        public async Task<List<Team>> GetAllTeamsAsync()
        {
            return await _teamRepository.GetAllAsync();
        }

        public async Task<List<Tournament>> GetAllTournamentsAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<List<Location>> GetAllLocationsAsync()
        {
            return await _locationRepository.GetAllAsync();
        }
        public async Task DeleteMatchAsync(int matchId)
        {
            if (matchId <= 0)
                throw new ArgumentException("Некоректний ідентифікатор матчу.");

            var match = await _matchRepository.GetByIdAsync(matchId);

            if (match == null)
                throw new InvalidOperationException("Матч не знайдено.");

            _matchRepository.Delete(match);
            await _matchRepository.SaveChangesAsync();
        }
        public async Task UpdateMatchAsync(int matchId, DateTime date, int homeTeamId, int awayTeamId, int homeScore, int awayScore, int tournamentId, int locationId, bool neutral)
        {
            if (matchId <= 0)
                throw new ArgumentException("Некоректний ідентифікатор матчу.");

            if (homeTeamId <= 0 || awayTeamId <= 0)
                throw new ArgumentException("Необхідно вибрати обидві команди.");

            if (homeTeamId == awayTeamId)
                throw new ArgumentException("Команди-господарі та гості мають бути різними.");

            if (homeScore < 0 || awayScore < 0)
                throw new ArgumentException("Рахунок не може бути від'ємним.");

            var match = await _matchRepository.GetByIdAsync(matchId);

            if (match == null)
                throw new InvalidOperationException("Матч не знайдено.");

            var homeTeam = await _teamRepository.GetByIdAsync(homeTeamId);
            var awayTeam = await _teamRepository.GetByIdAsync(awayTeamId);
            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
            var location = await _locationRepository.GetByIdAsync(locationId);

            if (homeTeam == null || awayTeam == null)
                throw new InvalidOperationException("Одну або обидві команди не знайдено.");

            if (tournament == null)
                throw new InvalidOperationException("Турнір не знайдено.");

            if (location == null)
                throw new InvalidOperationException("Місце проведення не знайдено.");

            match.Date = date;
            match.HomeTeamId = homeTeamId;
            match.AwayTeamId = awayTeamId;
            match.HomeScore = homeScore;
            match.AwayScore = awayScore;
            match.TournamentId = tournamentId;
            match.LocationId = locationId;
            match.Neutral = neutral;

            _matchRepository.Update(match);
            await _matchRepository.SaveChangesAsync();
        }
        public async Task<Match?> GetMatchByIdAsync(int matchId)
        {
            if (matchId <= 0)
                throw new ArgumentException("Некоректний ідентифікатор матчу.");

            return await _matchRepository.GetByIdAsync(matchId);
        }
        public async Task<Match?> GetMatchDetailsAsync(int matchId)
        {
            if (matchId <= 0)
                throw new ArgumentException("Некоректний ідентифікатор матчу.");

            return await _matchRepository.GetMatchDetailsAsync(matchId);
        }
    }
}
