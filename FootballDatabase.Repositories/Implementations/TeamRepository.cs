using FootballDatabase.Data;
using FootballDatabase.Data.Entities;
using FootballDatabase.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Repositories.Implementations
{
    public class TeamRepository : Repository<Team>, ITeamRepository
    {
        public TeamRepository(FootballDbContext context)
            : base(context)
        {
        }

        public async Task<Team?> GetByNameAsync(string name)
        {
            return await _context.Teams.FirstOrDefaultAsync(t => t.Name == name);
        }

        public async Task<List<Team>> GetTeamsWithMatchesAsync(int teamId)
        {
            return await _context.Teams
                .Where(t => t.Id == teamId)
                .Include(t => t.HomeMatches)
                .Include(t => t.AwayMatches)
                .ToListAsync();
        }
    }
}
