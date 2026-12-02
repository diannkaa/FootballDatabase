using FootballDatabase.Data.Entities;
using FootballDatabase.Repositories.Implementations;
using FootballDatabase.Services.Implementations;
using FootballDatabase.Services.Import;
using FootballDatabase.UI.Forms;
using FootballDatabase.UI.Models;

namespace FootballDatabase.UI
{
    public partial class MainForm : Form
    {
        private readonly FootballDataImporter _importer;
        private readonly TeamService _teamService;
        private readonly MatchService _matchService;
        private readonly MatchSearchService _matchSearchService;
        private readonly DashboardService _dashboardService;
        public MainForm(FootballDataImporter importer, TeamService teamService, MatchService matchService, MatchSearchService matchSearchService, DashboardService dashboardService)
        {
            InitializeComponent();

            dataGridViewRecentMatches.AutoGenerateColumns = false;

            _importer = importer;
            _teamService = teamService;
            _matchService = matchService;
            _matchSearchService = matchSearchService;
            _dashboardService = dashboardService;

        }

        private async void buttonImport_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Виберіть папку з CSV-файлами";

                if (folderDialog.ShowDialog() != DialogResult.OK)
                    return;

                string folder = folderDialog.SelectedPath;

                string resultsPath = Path.Combine(folder, "results.csv");
                string goalsPath = Path.Combine(folder, "goalscorers.csv");
                string shootoutsPath = Path.Combine(folder, "shootouts.csv");
                string formerNamesPath = Path.Combine(folder, "former_names.csv");

                if (!File.Exists(resultsPath) || !File.Exists(goalsPath) || !File.Exists(shootoutsPath) || !File.Exists(formerNamesPath))
                {
                    MessageBox.Show(
                        "У вибраній папці відсутні необхідні CSV-файли.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                try
                {
                    var importer = _importer;

                    UseWaitCursor = true;
                    buttonImport.Enabled = false;

                    string result = await importer.ImportAllAsync(resultsPath, goalsPath, shootoutsPath, formerNamesPath);

                    MessageBox.Show(
                        "Імпорт даних завершено!\n\n" + result,
                        "Діагностика імпорту голів",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Помилка імпорту: {ex.Message}",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    UseWaitCursor = false;
                    buttonImport.Enabled = true;
                }
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                var statistics = await _dashboardService.GetStatisticsAsync();

                labelMatchesValue.Text = statistics.Matches.ToString("N0");
                labelTeamsValue.Text = statistics.Teams.ToString("N0");
                labelGoalsValue.Text = statistics.Goals.ToString("N0");
                labelTournamentsValue.Text = statistics.Tournaments.ToString("N0");

                var matches = await _matchSearchService.GetLatestMatchesAsync(10);

                var rows = matches.Select(m => new MatchRowViewModel
                {
                    Id = m.Id,
                    Date = m.Date.ToString("dd.MM.yyyy"),
                    HomeTeamName = m.HomeTeam.Name,
                    ScoreText = $"{m.HomeScore}:{m.AwayScore}",
                    AwayTeamName = m.AwayTeam.Name,
                    TournamentName = m.Tournament.Name
                }).ToList();

                dataGridViewRecentMatches.DataSource = rows;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося завантажити останні матчі: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonTeams_Click(object sender, EventArgs e)
        {
            using (var teamsForm = new FootballDatabase.UI.Forms.TeamsForm(_teamService))
            {
                teamsForm.ShowDialog(this);
            }
        }

        private void buttonMatches_Click(object sender, EventArgs e)
        {
            using (var form = new FootballDatabase.UI.Forms.MatchesForm(_matchSearchService, _matchService))
            {
                form.ShowDialog(this);
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewRecentMatches.CurrentRow == null)
            {
                MessageBox.Show("Спочатку виберіть матч.");
                return;
            }

            var selectedMatch = dataGridViewRecentMatches.CurrentRow.DataBoundItem as MatchRowViewModel;

            if (selectedMatch == null || selectedMatch.Id <= 0)
            {
                MessageBox.Show(
                    "Не вдалося отримати ідентифікатор матчу.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            using var detailsForm = new MatchDetailsForm(_matchService, selectedMatch.Id);

            detailsForm.ShowDialog(this);
        }
    }
}
