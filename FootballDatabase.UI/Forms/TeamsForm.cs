using FootballDatabase.Services.Implementations;
using Microsoft.VisualBasic;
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
    public partial class TeamsForm : Form
    {
        private readonly TeamService _teamService;
        public TeamsForm(TeamService teamService)
        {
            InitializeComponent();

            _teamService = teamService;
        }

        private async void TeamsForm_Load(object sender, EventArgs e)
        {
            await LoadTeamsAsync();
        }
        private async Task LoadTeamsAsync()
        {
            try
            {
                var teams = await _teamService.GetAllTeamsAsync();

                dataGridViewTeams.DataSource = teams.Select(t => new
                    {
                        t.Id,
                        t.Name
                    })
                    .OrderBy(t => t.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося завантажити команди: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var teams = await _teamService.SearchTeamsAsync(textBoxSearch.Text);

                dataGridViewTeams.DataSource = teams.Select(t => new
                    {
                        t.Id,
                        t.Name
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка пошуку команд: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void buttonAddTeam_Click(object sender, EventArgs e)
        {
            string teamName = Interaction.InputBox("Введіть назву нової команди:", "Додавання команди");

            if (string.IsNullOrWhiteSpace(teamName))
                return;

            try
            {
                await _teamService.AddTeamAsync(teamName);

                await LoadTeamsAsync();

                MessageBox.Show(
                    "Команду успішно додано!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося додати команду: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void buttonEditTeam_Click(object sender, EventArgs e)
        {
            if (dataGridViewTeams.CurrentRow == null)
            {
                MessageBox.Show(
                    "Спочатку виберіть команду для редагування.",
                    "Увага",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int teamId = Convert.ToInt32(dataGridViewTeams.CurrentRow.Cells["columnTeamId"].Value);

            string currentName = Convert.ToString(dataGridViewTeams.CurrentRow.Cells["columnTeamName"].Value) ?? "";

            string newName = Interaction.InputBox("Введіть нову назву команди:", "Редагування команди", currentName);

            if (string.IsNullOrWhiteSpace(newName))
                return;

            try
            {
                await _teamService.UpdateTeamAsync(teamId, newName);

                await LoadTeamsAsync();

                MessageBox.Show(
                    "Назву команди успішно змінено!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося редагувати команду: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void buttonDeleteTeam_Click(object sender, EventArgs e)
        {
            if (dataGridViewTeams.CurrentRow == null)
            {
                MessageBox.Show(
                    "Спочатку виберіть команду для видалення.",
                    "Увага",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int teamId = Convert.ToInt32(dataGridViewTeams.CurrentRow.Cells["columnTeamId"].Value);

            string teamName = Convert.ToString(dataGridViewTeams.CurrentRow.Cells["columnTeamName"].Value) ?? "";

            DialogResult result = MessageBox.Show(
                $"Ви дійсно хочете видалити команду «{teamName}»?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await _teamService.DeleteTeamAsync(teamId);

                await LoadTeamsAsync();

                MessageBox.Show(
                    "Команду успішно видалено!",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося видалити команду: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
