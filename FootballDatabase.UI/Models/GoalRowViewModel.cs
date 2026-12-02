using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballDatabase.UI.Models
{
    public class GoalRowViewModel
    {
        public string Scorer { get; set; } = "";
        public string TeamName { get; set; } = "";
        public string MinuteText { get; set; } = "";
        public string OwnGoalText { get; set; } = "";
        public string PenaltyText { get; set; } = "";
    }
}
