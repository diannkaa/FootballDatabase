using FootballDatabase.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Repositories.Interfaces
{
    public interface ITeamRepository : IRepository<Team>
    {
        Task<Team?> GetByNameAsync(string name);
        Task<List<Team>> GetTeamsWithMatchesAsync(int teamId);
    }
}
