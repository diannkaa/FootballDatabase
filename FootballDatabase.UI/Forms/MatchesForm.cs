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
    public partial class MatchesForm : Form
    {
        private readonly MatchSearchService _matchSearchService;
        private readonly MatchService _matchService;
        private List<MatchRowViewModel> _allMatchRows = new();

        public MatchesForm(MatchSearchService matchSearchService, MatchService matchService)
        {
            InitializeComponent();

            _matchSearchService = matchSearchService;
            _matchService = matchService;

            dataGridViewMatches.AutoGenerateColumns = false;
        }

        private async void MatchesForm_Load(object sender, EventArgs e)
        {
            buttonAddMatch.Enabled = false;

            try
            {
                await LoadMatchesAsync();
            }
            finally
            {
                buttonAddMatch.Enabled = true;
            }
        }

        private async Task LoadMatchesAsync()
        {
            try
            {
                var matches = await _matchSearchService.GetAllMatchesWithDetailsAsync();

                var rows = matches.Select(m => new MatchRowViewModel
                {
                    Id = m.Id,
                    Date = m.Date.ToString("dd.MM.yyyy"),
                    HomeTeamName = m.HomeTeam.Name,
                    ScoreText = $"{m.HomeScore}:{m.AwayScore}",
                    AwayTeamName = m.AwayTeam.Name,
                    TournamentName = m.Tournament.Name,
                    LocationName = $"{m.Location.City}, {m.Location.Country}"
                }).ToList();

                _allMatchRows = rows;
                dataGridViewMatches.DataSource = _allMatchRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося завантажити матчі: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            string searchText = textBoxSearch.Text.Trim();

            var filteredRows = _allMatchRows
                .Where(m =>
                    (m.HomeTeamName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                     m.AwayTeamName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                     m.TournamentName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) &&
                    (!dateTimePickerStart.Checked ||
                     DateTime.ParseExact(m.Date, "dd.MM.yyyy", null).Date >= dateTimePickerStart.Value.Date) &&
                    (!dateTimePickerEnd.Checked ||
                     DateTime.ParseExact(m.Date, "dd.MM.yyyy", null).Date <= dateTimePickerEnd.Value.Date))
                .ToList();

            dataGridViewMatches.DataSource = filteredRows;
        }

        private async void buttonAddMatch_Click(object sender, EventArgs e)
        {
            using (var form = new AddMatchForm(_matchService))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadMatchesAsync();
                    ApplyFilters();
                }
            }
        }

        private async void buttonDeleteMatch_Click(object sender, EventArgs e)
        {
            if (dataGridViewMatches.CurrentRow == null)
            {
                MessageBox.Show(
                    "Виберіть матч для видалення.",
                    "Увага",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int matchId = Convert.ToInt32(dataGridViewMatches.CurrentRow.Cells["columnMatchId"].Value);

            var result = MessageBox.Show(
                "Ви дійсно хочете видалити вибраний матч?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await _matchService.DeleteMatchAsync(matchId);

                MessageBox.Show(
                    "Матч успішно видалено!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadMatchesAsync();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося видалити матч: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void buttonEditMatch_Click(object sender, EventArgs e)
        {
            if (dataGridViewMatches.CurrentRow == null)
            {
                MessageBox.Show(
                    "Виберіть матч для редагування.",
                    "Увага",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int matchId = Convert.ToInt32(dataGridViewMatches.CurrentRow.Cells["columnMatchId"].Value);

            using (var form = new AddMatchForm(_matchService, matchId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadMatchesAsync();
                    ApplyFilters();
                }
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewMatches.CurrentRow?.DataBoundItem is not MatchRowViewModel selectedMatch)
            {
                MessageBox.Show(
                    "Спочатку виберіть матч у таблиці.",
                    "Увага",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var detailsForm = new MatchDetailsForm(_matchService, selectedMatch.Id);
            detailsForm.ShowDialog(this);
        }
    }
}
