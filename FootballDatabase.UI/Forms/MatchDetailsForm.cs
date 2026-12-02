using FootballDatabase.Services.Implementations;
using FootballDatabase.UI.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FootballDatabase.UI.Forms
{
    public partial class MatchDetailsForm : Form
    {
        private readonly MatchService _matchService;
        private readonly int _matchId;
        public MatchDetailsForm(MatchService matchService, int matchId)
        {
            InitializeComponent();
            _matchService = matchService;
            _matchId = matchId;

            dataGridViewGoals.AutoGenerateColumns = false;
        }

        private async void MatchDetailsForm_Load(object sender, EventArgs e)
        {
            try
            {
                var match = await _matchService.GetMatchDetailsAsync(_matchId);

                if (match == null)
                {
                    MessageBox.Show(
                        "Матч не знайдено.",
                        "Інформація",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                    return;
                }

                labelDate.Text = $"Дата: {match.Date:dd.MM.yyyy}";
                labelTeams.Text = $"Команди: {match.HomeTeam.Name} — {match.AwayTeam.Name}";
                labelScore.Text = $"Рахунок: {match.HomeScore}:{match.AwayScore}";
                labelTournament.Text = $"Турнір: {match.Tournament.Name}";
                labelLocation.Text = $"Місце проведення: {match.Location.City}, {match.Location.Country}";
                labelNeutral.Text = $"Нейтральне поле: {(match.Neutral ? "Так" : "Ні")}";

                dataGridViewGoals.DataSource = match.Goals
                    .Select(g => new GoalRowViewModel
                    {
                        Scorer = g.Scorer ?? "Невідомий автор",
                        TeamName = g.Team.Name,
                        MinuteText = g.Minute.HasValue ? $"{g.Minute}'" : "Невідомо",
                        OwnGoalText = g.OwnGoal ? "Так" : "Ні",
                        PenaltyText = g.Penalty ? "Так" : "Ні"
                    })
                    .ToList();

                if (match.Shootout != null)
                {
                    labelShootoutWinner.Text = $"Переможець: {match.Shootout.WinnerTeam.Name}";

                    labelFirstShooter.Text = $"Перший виконавець: {match.Shootout.FirstShooter?.Name ?? "Невідомо"}";
                }
                else
                {
                    labelShootoutWinner.Text = "Переможець: —";
                    labelFirstShooter.Text = "Перший виконавець: —";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження деталей матчу: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
