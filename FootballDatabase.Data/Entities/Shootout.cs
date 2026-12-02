using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Data.Entities
{
    public class Shootout
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public int WinnerTeamId { get; set; }
        public Team WinnerTeam { get; set; } = null!;

        public int? FirstShooterId { get; set; }
        public Team? FirstShooter { get; set; }
    }
}
