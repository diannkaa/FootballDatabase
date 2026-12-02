using FootballDatabase.Services.Implementations;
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
    public partial class AddMatchForm : Form
    {
        private readonly MatchService _matchService;
        private readonly int? _matchId;
        public AddMatchForm(MatchService matchService)
        {
            InitializeComponent();

            _matchService = matchService;
        }
        public AddMatchForm(MatchService matchService, int matchId)
        {
            InitializeComponent();
            _matchService = matchService;
            _matchId = matchId;
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxHomeTeam.SelectedValue == null ||
                comboBoxAwayTeam.SelectedValue == null ||
                comboBoxTournament.SelectedValue == null ||
                comboBoxLocation.SelectedValue == null)
            {
                MessageBox.Show(
                    "Заповніть усі поля.",
                    "Увага",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_matchId.HasValue)
                {
                    await _matchService.UpdateMatchAsync(
                        _matchId.Value,
                        dateTimePickerDate.Value,
                        Convert.ToInt32(comboBoxHomeTeam.SelectedValue),
                        Convert.ToInt32(comboBoxAwayTeam.SelectedValue),
                        (int)numericUpDownHomeScore.Value,
                        (int)numericUpDownAwayScore.Value,
                        Convert.ToInt32(comboBoxTournament.SelectedValue),
                        Convert.ToInt32(comboBoxLocation.SelectedValue),
                        checkBoxNeutral.Checked);
                }
                else
                {
                    await _matchService.AddMatchAsync(
                        dateTimePickerDate.Value,
                        Convert.ToInt32(comboBoxHomeTeam.SelectedValue),
                        Convert.ToInt32(comboBoxAwayTeam.SelectedValue),
                        (int)numericUpDownHomeScore.Value,
                        (int)numericUpDownAwayScore.Value,
                        Convert.ToInt32(comboBoxTournament.SelectedValue),
                        Convert.ToInt32(comboBoxLocation.SelectedValue),
                        checkBoxNeutral.Checked);
                }

                MessageBox.Show(
                    _matchId.HasValue
                        ? "Матч успішно відредаговано!"
                        : "Матч успішно додано!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося зберегти матч: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void AddMatchForm_Load(object sender, EventArgs e)
        {
            await LoadReferenceDataAsync();

            if (_matchId.HasValue)
            {
                await LoadMatchDataAsync(_matchId.Value);

                labelTitle.Text = "Редагування матчу";
                buttonSave.Text = "Зберегти зміни";
            }
        }
        private async Task LoadMatchDataAsync(int matchId)
        {
            try
            {
                var match = await _matchService.GetMatchByIdAsync(matchId);

                if (match == null)
                {
                    MessageBox.Show(
                        "Матч не знайдено.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    Close();
                    return;
                }

                dateTimePickerDate.Value = match.Date;
                comboBoxHomeTeam.SelectedValue = match.HomeTeamId;
                comboBoxAwayTeam.SelectedValue = match.AwayTeamId;
                numericUpDownHomeScore.Value = match.HomeScore;
                numericUpDownAwayScore.Value = match.AwayScore;
                comboBoxTournament.SelectedValue = match.TournamentId;
                comboBoxLocation.SelectedValue = match.LocationId;
                checkBoxNeutral.Checked = match.Neutral;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося завантажити дані матчу: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }
        private async Task LoadReferenceDataAsync()
        {
            try
            {
                var teams = await _matchService.GetAllTeamsAsync();
                var tournaments = await _matchService.GetAllTournamentsAsync();
                var locations = await _matchService.GetAllLocationsAsync();

                comboBoxHomeTeam.DataSource = teams.OrderBy(t => t.Name).ToList();
                comboBoxHomeTeam.DisplayMember = "Name";
                comboBoxHomeTeam.ValueMember = "Id";

                comboBoxAwayTeam.DataSource = teams.OrderBy(t => t.Name).ToList();
                comboBoxAwayTeam.DisplayMember = "Name";
                comboBoxAwayTeam.ValueMember = "Id";

                comboBoxTournament.DataSource = tournaments.OrderBy(t => t.Name).ToList();
                comboBoxTournament.DisplayMember = "Name";
                comboBoxTournament.ValueMember = "Id";

                comboBoxLocation.DataSource = locations.Select(l => new
                    {
                        l.Id,
                        DisplayName = $"{l.City}, {l.Country}"
                    })
                    .OrderBy(l => l.DisplayName)
                    .ToList();
                comboBoxLocation.DisplayMember = "DisplayName";
                comboBoxLocation.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося завантажити довідники: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
