using FootballDatabase.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballDatabase.Data.Entities;

namespace FootballDatabase.Services.Implementations
{
    public class MatchSearchService
    {
        private readonly IMatchRepository _matchRepository;

        public MatchSearchService(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        public async Task<List<Match>> GetLatestMatchesAsync(int count = 10)
        {
            if (count <= 0)
                throw new ArgumentException("Кількість матчів повинна бути більшою за нуль.");

            return await _matchRepository.GetLatestMatchesAsync(count);
        }
        public async Task<List<Match>> GetAllMatchesWithDetailsAsync()
        {
            return await _matchRepository.GetAllMatchesWithDetailsAsync();
        }
    }
}
