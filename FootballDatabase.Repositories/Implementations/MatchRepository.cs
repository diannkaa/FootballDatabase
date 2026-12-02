using FootballDatabase.Data;
using FootballDatabase.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballDatabase.Data.Entities;

namespace FootballDatabase.Repositories.Implementations
{
    public class MatchRepository : Repository<Match>, IMatchRepository
    {
        public MatchRepository(FootballDbContext context)
            : base(context)
        {
        }

        public async Task<List<Match>> GetMatchesByTeamAsync(int teamId)
        {
            return await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Tournament)
                .Include(m => m.Location)
                .Where(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task UpdateResultWithGoalsAsync(int matchId, int homeScore, int awayScore, List<Goal> goals)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var match = await _context.Matches.FirstOrDefaultAsync(m => m.Id == matchId);

                if (match == null)
                    throw new InvalidOperationException("Матч не знайдено.");

                match.HomeScore = homeScore;
                match.AwayScore = awayScore;

                foreach (var goal in goals)
                {
                    goal.MatchId = matchId;
                }

                await _context.Goals.AddRangeAsync(goals);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

        }
        public async Task<List<Match>> GetLatestMatchesAsync(int count)
        {
            return await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Tournament)
                .OrderByDescending(m => m.Date)
                .ThenByDescending(m => m.Id).Take(count)
                .ToListAsync();
        }
        public async Task<List<Match>> GetAllMatchesWithDetailsAsync()
        {
            return await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Tournament)
                .Include(m => m.Location)
                .OrderByDescending(m => m.Date)
                .ThenByDescending(m => m.Id)
                .ToListAsync();
        }
        public async Task<Match?> GetMatchDetailsAsync(int matchId)
        {
            return await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Tournament)
                .Include(m => m.Location)
                .Include(m => m.Goals).ThenInclude(g => g.Team)
                .Include(m => m.Shootout).ThenInclude(s => s!.WinnerTeam)
                .Include(m => m.Shootout).ThenInclude(s => s!.FirstShooter)
                .FirstOrDefaultAsync(m => m.Id == matchId);
        }
    }
}
