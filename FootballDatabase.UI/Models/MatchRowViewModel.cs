using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.UI.Models
{
    public class MatchRowViewModel
    {
        public int Id { get; set; }
        public string Date { get; set; } = "";
        public string HomeTeamName { get; set; } = "";
        public string ScoreText { get; set; } = "";
        public string AwayTeamName { get; set; } = "";
        public string TournamentName { get; set; } = "";
        public string LocationName { get; set; } = "";
    }
}
