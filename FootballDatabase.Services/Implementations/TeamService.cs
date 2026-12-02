using FootballDatabase.Data.Entities;
using FootballDatabase.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Services.Implementations
{
    public class TeamService
    {
        private readonly ITeamRepository _teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task AddTeamAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва команди не може бути порожньою.");

            name = name.Trim();

            var existingTeam = await _teamRepository.GetByNameAsync(name);

            if (existingTeam != null)
                throw new InvalidOperationException("Команда з такою назвою вже існує.");

            var team = new Team
            {
                Name = name
            };

            await _teamRepository.AddAsync(team);
            await _teamRepository.SaveChangesAsync();
        }
        public async Task<List<Team>> GetAllTeamsAsync()
        {
            return await _teamRepository.GetAllAsync();
        }
        public async Task<List<Team>> SearchTeamsAsync(string searchText)
        {
            var teams = await _teamRepository.GetAllAsync();

            if (string.IsNullOrWhiteSpace(searchText))
                return teams.OrderBy(t => t.Name).ToList();

            return teams
                .Where(t => t.Name.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Name)
                .ToList();
        }
        public async Task UpdateTeamAsync(int id, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Назва команди не може бути порожньою.");

            newName = newName.Trim();

            var team = await _teamRepository.GetByIdAsync(id);

            if (team == null)
                throw new InvalidOperationException("Команду не знайдено.");

            var existingTeam = await _teamRepository.GetByNameAsync(newName);

            if (existingTeam != null && existingTeam.Id != id)
                throw new InvalidOperationException("Команда з такою назвою вже існує.");

            team.Name = newName;

            _teamRepository.Update(team);
            await _teamRepository.SaveChangesAsync();
        }
        public async Task DeleteTeamAsync(int id)
        {
            var team = await _teamRepository.GetByIdAsync(id);

            if (team == null)
                throw new InvalidOperationException("Команду не знайдено.");

            _teamRepository.Delete(team);
            await _teamRepository.SaveChangesAsync();
        }
    }
}
