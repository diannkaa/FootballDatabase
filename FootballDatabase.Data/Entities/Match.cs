using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Data.Entities
{
    public class Match
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;

        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;

        public int HomeScore { get; set; }
        public int AwayScore { get; set; }

        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;

        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;

        public bool Neutral { get; set; }

        public ICollection<Goal> Goals { get; set; } = new List<Goal>();

        public Shootout? Shootout { get; set; }
    }
}
