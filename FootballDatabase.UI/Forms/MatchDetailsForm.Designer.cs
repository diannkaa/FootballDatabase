namespace FootballDatabase.UI.Forms
{
    partial class MatchDetailsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelDate = new Label();
            labelTeams = new Label();
            labelTournament = new Label();
            labelScore = new Label();
            labelLocation = new Label();
            labelNeutral = new Label();
            labelGoals = new Label();
            dataGridViewGoals = new DataGridView();
            ColumnScorer = new DataGridViewTextBoxColumn();
            ColumnTeam = new DataGridViewTextBoxColumn();
            Minute = new DataGridViewTextBoxColumn();
            ColumnOwnGoal = new DataGridViewTextBoxColumn();
            ColumnPenalty = new DataGridViewTextBoxColumn();
            labelShootout = new Label();
            labelFirstShooter = new Label();
            labelShootoutWinner = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGoals).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(30, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(384, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Деталі футбольного матчу";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(30, 85);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(44, 20);
            labelDate.TabIndex = 1;
            labelDate.Text = "Дата:";
            // 
            // labelTeams
            // 
            labelTeams.AutoSize = true;
            labelTeams.Location = new Point(30, 120);
            labelTeams.Name = "labelTeams";
            labelTeams.Size = new Size(75, 20);
            labelTeams.TabIndex = 2;
            labelTeams.Text = "Команди:";
            // 
            // labelTournament
            // 
            labelTournament.AutoSize = true;
            labelTournament.Location = new Point(30, 200);
            labelTournament.Name = "labelTournament";
            labelTournament.Size = new Size(58, 20);
            labelTournament.TabIndex = 3;
            labelTournament.Text = "Турнір:";
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.Location = new Point(30, 160);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(67, 20);
            labelScore.TabIndex = 4;
            labelScore.Text = "Рахунок:";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Location = new Point(30, 235);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(142, 20);
            labelLocation.TabIndex = 5;
            labelLocation.Text = "Місце проведення:";
            // 
            // labelNeutral
            // 
            labelNeutral.AutoSize = true;
            labelNeutral.Location = new Point(30, 270);
            labelNeutral.Name = "labelNeutral";
            labelNeutral.Size = new Size(134, 20);
            labelNeutral.TabIndex = 6;
            labelNeutral.Text = "Нейтральне поле:";
            // 
            // labelGoals
            // 
            labelGoals.AutoSize = true;
            labelGoals.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelGoals.Location = new Point(30, 320);
            labelGoals.Name = "labelGoals";
            labelGoals.Size = new Size(57, 28);
            labelGoals.TabIndex = 7;
            labelGoals.Text = "Голи";
            // 
            // dataGridViewGoals
            // 
            dataGridViewGoals.AllowUserToAddRows = false;
            dataGridViewGoals.AllowUserToDeleteRows = false;
            dataGridViewGoals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewGoals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGoals.Columns.AddRange(new DataGridViewColumn[] { ColumnScorer, ColumnTeam, Minute, ColumnOwnGoal, ColumnPenalty });
            dataGridViewGoals.Location = new Point(30, 360);
            dataGridViewGoals.Name = "dataGridViewGoals";
            dataGridViewGoals.ReadOnly = true;
            dataGridViewGoals.RowHeadersVisible = false;
            dataGridViewGoals.RowHeadersWidth = 51;
            dataGridViewGoals.Size = new Size(920, 200);
            dataGridViewGoals.TabIndex = 8;
            // 
            // ColumnScorer
            // 
            ColumnScorer.DataPropertyName = "Scorer";
            ColumnScorer.HeaderText = "Автор гола";
            ColumnScorer.MinimumWidth = 6;
            ColumnScorer.Name = "ColumnScorer";
            ColumnScorer.ReadOnly = true;
            // 
            // ColumnTeam
            // 
            ColumnTeam.DataPropertyName = "TeamName";
            ColumnTeam.HeaderText = "Команда";
            ColumnTeam.MinimumWidth = 6;
            ColumnTeam.Name = "ColumnTeam";
            ColumnTeam.ReadOnly = true;
            // 
            // Minute
            // 
            Minute.DataPropertyName = "MinuteText";
            Minute.HeaderText = "Хвилина";
            Minute.MinimumWidth = 6;
            Minute.Name = "Minute";
            Minute.ReadOnly = true;
            // 
            // ColumnOwnGoal
            // 
            ColumnOwnGoal.DataPropertyName = "OwnGoalText";
            ColumnOwnGoal.HeaderText = "Автогол";
            ColumnOwnGoal.MinimumWidth = 6;
            ColumnOwnGoal.Name = "ColumnOwnGoal";
            ColumnOwnGoal.ReadOnly = true;
            // 
            // ColumnPenalty
            // 
            ColumnPenalty.DataPropertyName = "PenaltyText";
            ColumnPenalty.HeaderText = "Пенальті";
            ColumnPenalty.MinimumWidth = 6;
            ColumnPenalty.Name = "ColumnPenalty";
            ColumnPenalty.ReadOnly = true;
            // 
            // labelShootout
            // 
            labelShootout.AutoSize = true;
            labelShootout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelShootout.Location = new Point(30, 580);
            labelShootout.Name = "labelShootout";
            labelShootout.Size = new Size(153, 28);
            labelShootout.TabIndex = 9;
            labelShootout.Text = "Серія пенальті";
            // 
            // labelFirstShooter
            // 
            labelFirstShooter.AutoSize = true;
            labelFirstShooter.Location = new Point(500, 620);
            labelFirstShooter.Name = "labelFirstShooter";
            labelFirstShooter.Size = new Size(157, 20);
            labelFirstShooter.TabIndex = 10;
            labelFirstShooter.Text = "Перший виконавець:";
            // 
            // labelShootoutWinner
            // 
            labelShootoutWinner.AutoSize = true;
            labelShootoutWinner.Location = new Point(30, 620);
            labelShootoutWinner.Name = "labelShootoutWinner";
            labelShootoutWinner.Size = new Size(104, 20);
            labelShootoutWinner.TabIndex = 11;
            labelShootoutWinner.Text = "Переможець:";
            // 
            // MatchDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 703);
            Controls.Add(labelShootoutWinner);
            Controls.Add(labelFirstShooter);
            Controls.Add(labelShootout);
            Controls.Add(dataGridViewGoals);
            Controls.Add(labelGoals);
            Controls.Add(labelNeutral);
            Controls.Add(labelLocation);
            Controls.Add(labelScore);
            Controls.Add(labelTournament);
            Controls.Add(labelTeams);
            Controls.Add(labelDate);
            Controls.Add(labelTitle);
            MinimumSize = new Size(900, 650);
            Name = "MatchDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Деталі матчу";
            Load += MatchDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewGoals).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDate;
        private Label labelTeams;
        private Label labelTournament;
        private Label labelScore;
        private Label labelLocation;
        private Label labelNeutral;
        private Label labelGoals;
        private DataGridView dataGridViewGoals;
        private Label labelShootout;
        private DataGridViewTextBoxColumn ColumnScorer;
        private DataGridViewTextBoxColumn ColumnTeam;
        private DataGridViewTextBoxColumn Minute;
        private DataGridViewTextBoxColumn ColumnOwnGoal;
        private DataGridViewTextBoxColumn ColumnPenalty;
        private Label labelFirstShooter;
        private Label labelShootoutWinner;
    }
}