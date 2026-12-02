using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.Data.Entities
{
    public class Goal
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public string? Scorer { get; set; }
        public int? Minute { get; set; }

        public bool OwnGoal { get; set; }
        public bool Penalty { get; set; }
    }
}
