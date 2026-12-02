using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballDatabase.Data.Entities;

namespace FootballDatabase.Repositories.Interfaces
{
    public interface IMatchRepository : IRepository<Match>
    {
        Task<List<Match>> GetMatchesByTeamAsync(int teamId);
        Task UpdateResultWithGoalsAsync(int matchId, int homeScore, int awayScore, List<Goal> goals);
        Task<List<Match>> GetLatestMatchesAsync(int count);
        Task<List<Match>> GetAllMatchesWithDetailsAsync();
        Task<Match?> GetMatchDetailsAsync(int matchId);
    }
}
