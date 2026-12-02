namespace FootballDatabase.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonImport = new Button();
            panelSidebar = new Panel();
            buttonMatches = new Button();
            buttonTeams = new Button();
            labelLogo = new Label();
            panelHeader = new Panel();
            labelSubtitle = new Label();
            labelHeader = new Label();
            panelContent = new Panel();
            dataGridViewRecentMatches = new DataGridView();
            ColumnDate = new DataGridViewTextBoxColumn();
            ColumnMatchId = new DataGridViewTextBoxColumn();
            ColumnHomeTeam = new DataGridViewTextBoxColumn();
            ColumnScore = new DataGridViewTextBoxColumn();
            ColumnAwayTeam = new DataGridViewTextBoxColumn();
            ColumnTournament = new DataGridViewTextBoxColumn();
            labelRecentMatches = new Label();
            panel3 = new Panel();
            labelTournamentsValue = new Label();
            labelTournamentsTitle = new Label();
            panel1 = new Panel();
            labelGoalsValue = new Label();
            labelGoalsTitle = new Label();
            panel2 = new Panel();
            labelTeamsValue = new Label();
            labelTeamsTitle = new Label();
            panelMatchesCard = new Panel();
            labelMatchesValue = new Label();
            labelMatchesTitle = new Label();
            labelStatistics = new Label();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecentMatches).BeginInit();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelMatchesCard.SuspendLayout();
            SuspendLayout();
            // 
            // buttonImport
            // 
            buttonImport.FlatAppearance.BorderSize = 0;
            buttonImport.FlatStyle = FlatStyle.Flat;
            buttonImport.Font = new Font("Segoe UI", 10F);
            buttonImport.Location = new Point(15, 275);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(190, 45);
            buttonImport.TabIndex = 0;
            buttonImport.Text = "Імпорт даних";
            buttonImport.TextAlign = ContentAlignment.MiddleLeft;
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += buttonImport_Click;
            // 
            // panelSidebar
            // 
            panelSidebar.Controls.Add(buttonImport);
            panelSidebar.Controls.Add(buttonMatches);
            panelSidebar.Controls.Add(buttonTeams);
            panelSidebar.Controls.Add(labelLogo);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 625);
            panelSidebar.TabIndex = 1;
            // 
            // buttonMatches
            // 
            buttonMatches.FlatAppearance.BorderSize = 0;
            buttonMatches.FlatStyle = FlatStyle.Flat;
            buttonMatches.Font = new Font("Segoe UI", 10F);
            buttonMatches.Location = new Point(15, 165);
            buttonMatches.Name = "buttonMatches";
            buttonMatches.Size = new Size(190, 45);
            buttonMatches.TabIndex = 3;
            buttonMatches.Text = "Матчі";
            buttonMatches.TextAlign = ContentAlignment.MiddleLeft;
            buttonMatches.UseVisualStyleBackColor = true;
            buttonMatches.Click += buttonMatches_Click;
            // 
            // buttonTeams
            // 
            buttonTeams.FlatAppearance.BorderSize = 0;
            buttonTeams.FlatStyle = FlatStyle.Flat;
            buttonTeams.Font = new Font("Segoe UI", 10F);
            buttonTeams.Location = new Point(15, 220);
            buttonTeams.Name = "buttonTeams";
            buttonTeams.Size = new Size(190, 45);
            buttonTeams.TabIndex = 2;
            buttonTeams.Text = "Команди";
            buttonTeams.TextAlign = ContentAlignment.MiddleLeft;
            buttonTeams.UseVisualStyleBackColor = true;
            buttonTeams.Click += buttonTeams_Click;
            // 
            // labelLogo
            // 
            labelLogo.AutoSize = true;
            labelLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelLogo.Location = new Point(20, 25);
            labelLogo.Name = "labelLogo";
            labelLogo.Size = new Size(181, 35);
            labelLogo.TabIndex = 0;
            labelLogo.Text = "FOOTBALL DB";
            labelLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.Controls.Add(labelSubtitle);
            panelHeader.Controls.Add(labelHeader);
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(913, 80);
            panelHeader.TabIndex = 2;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Location = new Point(30, 50);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(293, 20);
            labelSubtitle.TabIndex = 4;
            labelSubtitle.Text = "Статистика футбольних матчів та команд";
            // 
            // labelHeader
            // 
            labelHeader.AutoSize = true;
            labelHeader.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelHeader.Location = new Point(30, 12);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(233, 38);
            labelHeader.TabIndex = 3;
            labelHeader.Text = "Головна панель";
            // 
            // panelContent
            // 
            panelContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContent.Controls.Add(dataGridViewRecentMatches);
            panelContent.Controls.Add(labelRecentMatches);
            panelContent.Controls.Add(panel3);
            panelContent.Controls.Add(panel1);
            panelContent.Controls.Add(panel2);
            panelContent.Controls.Add(panelMatchesCard);
            panelContent.Controls.Add(labelStatistics);
            panelContent.Location = new Point(220, 80);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(910, 545);
            panelContent.TabIndex = 3;
            // 
            // dataGridViewRecentMatches
            // 
            dataGridViewRecentMatches.AllowUserToAddRows = false;
            dataGridViewRecentMatches.AllowUserToDeleteRows = false;
            dataGridViewRecentMatches.AllowUserToResizeRows = false;
            dataGridViewRecentMatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRecentMatches.BorderStyle = BorderStyle.None;
            dataGridViewRecentMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRecentMatches.Columns.AddRange(new DataGridViewColumn[] { ColumnDate, ColumnMatchId, ColumnHomeTeam, ColumnScore, ColumnAwayTeam, ColumnTournament });
            dataGridViewRecentMatches.Location = new Point(25, 240);
            dataGridViewRecentMatches.MultiSelect = false;
            dataGridViewRecentMatches.Name = "dataGridViewRecentMatches";
            dataGridViewRecentMatches.ReadOnly = true;
            dataGridViewRecentMatches.RowHeadersVisible = false;
            dataGridViewRecentMatches.RowHeadersWidth = 51;
            dataGridViewRecentMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRecentMatches.Size = new Size(860, 280);
            dataGridViewRecentMatches.TabIndex = 5;
            // 
            // ColumnDate
            // 
            ColumnDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnDate.DataPropertyName = "Date";
            ColumnDate.HeaderText = "Дата";
            ColumnDate.MinimumWidth = 6;
            ColumnDate.Name = "ColumnDate";
            ColumnDate.ReadOnly = true;
            // 
            // ColumnMatchId
            // 
            ColumnMatchId.DataPropertyName = "Id";
            ColumnMatchId.HeaderText = "ID";
            ColumnMatchId.MinimumWidth = 6;
            ColumnMatchId.Name = "ColumnMatchId";
            ColumnMatchId.ReadOnly = true;
            ColumnMatchId.Visible = false;
            // 
            // ColumnHomeTeam
            // 
            ColumnHomeTeam.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnHomeTeam.DataPropertyName = "HomeTeamName";
            ColumnHomeTeam.HeaderText = "Господарі";
            ColumnHomeTeam.MinimumWidth = 6;
            ColumnHomeTeam.Name = "ColumnHomeTeam";
            ColumnHomeTeam.ReadOnly = true;
            // 
            // ColumnScore
            // 
            ColumnScore.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnScore.DataPropertyName = "ScoreText";
            ColumnScore.HeaderText = "Рахунок";
            ColumnScore.MinimumWidth = 6;
            ColumnScore.Name = "ColumnScore";
            ColumnScore.ReadOnly = true;
            // 
            // ColumnAwayTeam
            // 
            ColumnAwayTeam.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAwayTeam.DataPropertyName = "AwayTeamName";
            ColumnAwayTeam.HeaderText = "Гості";
            ColumnAwayTeam.MinimumWidth = 6;
            ColumnAwayTeam.Name = "ColumnAwayTeam";
            ColumnAwayTeam.ReadOnly = true;
            // 
            // ColumnTournament
            // 
            ColumnTournament.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTournament.DataPropertyName = "TournamentName";
            ColumnTournament.HeaderText = "Турнір";
            ColumnTournament.MinimumWidth = 6;
            ColumnTournament.Name = "ColumnTournament";
            ColumnTournament.ReadOnly = true;
            // 
            // labelRecentMatches
            // 
            labelRecentMatches.AutoSize = true;
            labelRecentMatches.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelRecentMatches.Location = new Point(25, 195);
            labelRecentMatches.Name = "labelRecentMatches";
            labelRecentMatches.Size = new Size(166, 31);
            labelRecentMatches.TabIndex = 4;
            labelRecentMatches.Text = "Останні матчі";
            // 
            // panel3
            // 
            panel3.Controls.Add(labelTournamentsValue);
            panel3.Controls.Add(labelTournamentsTitle);
            panel3.Location = new Point(687, 75);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 115);
            panel3.TabIndex = 3;
            // 
            // labelTournamentsValue
            // 
            labelTournamentsValue.AutoSize = true;
            labelTournamentsValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTournamentsValue.Location = new Point(15, 45);
            labelTournamentsValue.Name = "labelTournamentsValue";
            labelTournamentsValue.Size = new Size(40, 46);
            labelTournamentsValue.TabIndex = 5;
            labelTournamentsValue.Text = "0";
            // 
            // labelTournamentsTitle
            // 
            labelTournamentsTitle.AutoSize = true;
            labelTournamentsTitle.Location = new Point(15, 10);
            labelTournamentsTitle.Name = "labelTournamentsTitle";
            labelTournamentsTitle.Size = new Size(64, 20);
            labelTournamentsTitle.TabIndex = 4;
            labelTournamentsTitle.Text = "Турніри";
            // 
            // panel1
            // 
            panel1.Controls.Add(labelGoalsValue);
            panel1.Controls.Add(labelGoalsTitle);
            panel1.Location = new Point(463, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(195, 115);
            panel1.TabIndex = 2;
            // 
            // labelGoalsValue
            // 
            labelGoalsValue.AutoSize = true;
            labelGoalsValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelGoalsValue.Location = new Point(15, 45);
            labelGoalsValue.Name = "labelGoalsValue";
            labelGoalsValue.Size = new Size(40, 46);
            labelGoalsValue.TabIndex = 6;
            labelGoalsValue.Text = "0";
            // 
            // labelGoalsTitle
            // 
            labelGoalsTitle.AutoSize = true;
            labelGoalsTitle.Location = new Point(15, 10);
            labelGoalsTitle.Name = "labelGoalsTitle";
            labelGoalsTitle.Size = new Size(42, 20);
            labelGoalsTitle.TabIndex = 5;
            labelGoalsTitle.Text = "Голи";
            // 
            // panel2
            // 
            panel2.Controls.Add(labelTeamsValue);
            panel2.Controls.Add(labelTeamsTitle);
            panel2.Location = new Point(246, 75);
            panel2.Name = "panel2";
            panel2.Size = new Size(195, 115);
            panel2.TabIndex = 2;
            // 
            // labelTeamsValue
            // 
            labelTeamsValue.AutoSize = true;
            labelTeamsValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTeamsValue.Location = new Point(15, 45);
            labelTeamsValue.Name = "labelTeamsValue";
            labelTeamsValue.Size = new Size(40, 46);
            labelTeamsValue.TabIndex = 7;
            labelTeamsValue.Text = "0";
            // 
            // labelTeamsTitle
            // 
            labelTeamsTitle.AutoSize = true;
            labelTeamsTitle.Font = new Font("Segoe UI", 10F);
            labelTeamsTitle.Location = new Point(15, 10);
            labelTeamsTitle.Name = "labelTeamsTitle";
            labelTeamsTitle.Size = new Size(80, 23);
            labelTeamsTitle.TabIndex = 6;
            labelTeamsTitle.Text = "Команди";
            // 
            // panelMatchesCard
            // 
            panelMatchesCard.Controls.Add(labelMatchesValue);
            panelMatchesCard.Controls.Add(labelMatchesTitle);
            panelMatchesCard.Location = new Point(25, 75);
            panelMatchesCard.Name = "panelMatchesCard";
            panelMatchesCard.Size = new Size(195, 115);
            panelMatchesCard.TabIndex = 1;
            // 
            // labelMatchesValue
            // 
            labelMatchesValue.AutoSize = true;
            labelMatchesValue.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelMatchesValue.Location = new Point(15, 45);
            labelMatchesValue.Name = "labelMatchesValue";
            labelMatchesValue.Size = new Size(40, 46);
            labelMatchesValue.TabIndex = 8;
            labelMatchesValue.Text = "0";
            // 
            // labelMatchesTitle
            // 
            labelMatchesTitle.AutoSize = true;
            labelMatchesTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelMatchesTitle.Location = new Point(15, 10);
            labelMatchesTitle.Name = "labelMatchesTitle";
            labelMatchesTitle.Size = new Size(55, 23);
            labelMatchesTitle.TabIndex = 7;
            labelMatchesTitle.Text = "Матчі";
            // 
            // labelStatistics
            // 
            labelStatistics.AutoSize = true;
            labelStatistics.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelStatistics.Location = new Point(25, 20);
            labelStatistics.Name = "labelStatistics";
            labelStatistics.Size = new Size(235, 31);
            labelStatistics.TabIndex = 0;
            labelStatistics.Text = "Загальна статистика";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 625);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(900, 550);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Football Database";
            Load += MainForm_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecentMatches).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelMatchesCard.ResumeLayout(false);
            panelMatchesCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonImport;
        private Panel panelSidebar;
        private Button buttonMatches;
        private Button buttonTeams;
        private Label labelLogo;
        private Panel panelHeader;
        private Label labelHeader;
        private Label labelSubtitle;
        private Panel panelContent;
        private Panel panelMatchesCard;
        private Panel panel1;
        private Panel panel2;
        private Label labelStatistics;
        private Panel panel3;
        private Label labelMatchesTitle;
        private Label labelTournamentsTitle;
        private Label labelGoalsTitle;
        private Label labelTeamsTitle;
        private Label labelRecentMatches;
        private Label labelTournamentsValue;
        private Label labelGoalsValue;
        private Label labelTeamsValue;
        private Label labelMatchesValue;
        private DataGridView dataGridViewRecentMatches;
        private DataGridViewTextBoxColumn ColumnDate;
        private DataGridViewTextBoxColumn ColumnMatchId;
        private DataGridViewTextBoxColumn ColumnHomeTeam;
        private DataGridViewTextBoxColumn ColumnScore;
        private DataGridViewTextBoxColumn ColumnAwayTeam;
        private DataGridViewTextBoxColumn ColumnTournament;
    }
}
