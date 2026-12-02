namespace FootballDatabase.UI.Forms
{
    partial class MatchesForm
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
            textBoxSearch = new TextBox();
            dateTimePickerStart = new DateTimePicker();
            dateTimePickerEnd = new DateTimePicker();
            dataGridViewMatches = new DataGridView();
            ColumnMatchId = new DataGridViewTextBoxColumn();
            ColumnDate = new DataGridViewTextBoxColumn();
            ColumnHomeTeam = new DataGridViewTextBoxColumn();
            ColumnScore = new DataGridViewTextBoxColumn();
            ColumnAwayTeam = new DataGridViewTextBoxColumn();
            ColumnTournament = new DataGridViewTextBoxColumn();
            ColumnLocation = new DataGridViewTextBoxColumn();
            buttonDeleteMatch = new Button();
            buttonEditMatch = new Button();
            buttonAddMatch = new Button();
            labelDateTo = new Label();
            labelDateFrom = new Label();
            buttonDetails = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(30, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(389, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Список футбольних матчів";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Font = new Font("Segoe UI", 10F);
            textBoxSearch.Location = new Point(30, 80);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(400, 30);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Format = DateTimePickerFormat.Short;
            dateTimePickerStart.Location = new Point(450, 80);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.ShowCheckBox = true;
            dateTimePickerStart.Size = new Size(160, 27);
            dateTimePickerStart.TabIndex = 2;
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Format = DateTimePickerFormat.Short;
            dateTimePickerEnd.Location = new Point(630, 80);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.ShowCheckBox = true;
            dateTimePickerEnd.Size = new Size(160, 27);
            dateTimePickerEnd.TabIndex = 3;
            // 
            // dataGridViewMatches
            // 
            dataGridViewMatches.AllowUserToAddRows = false;
            dataGridViewMatches.AllowUserToDeleteRows = false;
            dataGridViewMatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatches.Columns.AddRange(new DataGridViewColumn[] { ColumnMatchId, ColumnDate, ColumnHomeTeam, ColumnScore, ColumnAwayTeam, ColumnTournament, ColumnLocation });
            dataGridViewMatches.Location = new Point(30, 140);
            dataGridViewMatches.MultiSelect = false;
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.ReadOnly = true;
            dataGridViewMatches.RowHeadersVisible = false;
            dataGridViewMatches.RowHeadersWidth = 51;
            dataGridViewMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMatches.Size = new Size(1120, 530);
            dataGridViewMatches.TabIndex = 4;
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
            // ColumnDate
            // 
            ColumnDate.DataPropertyName = "Date";
            ColumnDate.HeaderText = "Дата";
            ColumnDate.MinimumWidth = 6;
            ColumnDate.Name = "ColumnDate";
            ColumnDate.ReadOnly = true;
            // 
            // ColumnHomeTeam
            // 
            ColumnHomeTeam.DataPropertyName = "HomeTeamName";
            ColumnHomeTeam.HeaderText = "Господарі";
            ColumnHomeTeam.MinimumWidth = 6;
            ColumnHomeTeam.Name = "ColumnHomeTeam";
            ColumnHomeTeam.ReadOnly = true;
            // 
            // ColumnScore
            // 
            ColumnScore.DataPropertyName = "ScoreText";
            ColumnScore.HeaderText = "Рахунок";
            ColumnScore.MinimumWidth = 6;
            ColumnScore.Name = "ColumnScore";
            ColumnScore.ReadOnly = true;
            // 
            // ColumnAwayTeam
            // 
            ColumnAwayTeam.DataPropertyName = "AwayTeamName";
            ColumnAwayTeam.HeaderText = "Гості";
            ColumnAwayTeam.MinimumWidth = 6;
            ColumnAwayTeam.Name = "ColumnAwayTeam";
            ColumnAwayTeam.ReadOnly = true;
            // 
            // ColumnTournament
            // 
            ColumnTournament.DataPropertyName = "TournamentName";
            ColumnTournament.HeaderText = "Турнір";
            ColumnTournament.MinimumWidth = 6;
            ColumnTournament.Name = "ColumnTournament";
            ColumnTournament.ReadOnly = true;
            // 
            // ColumnLocation
            // 
            ColumnLocation.DataPropertyName = "LocationName";
            ColumnLocation.HeaderText = "Місце проведення";
            ColumnLocation.MinimumWidth = 6;
            ColumnLocation.Name = "ColumnLocation";
            ColumnLocation.ReadOnly = true;
            // 
            // buttonDeleteMatch
            // 
            buttonDeleteMatch.Location = new Point(320, 685);
            buttonDeleteMatch.Name = "buttonDeleteMatch";
            buttonDeleteMatch.Size = new Size(130, 35);
            buttonDeleteMatch.TabIndex = 5;
            buttonDeleteMatch.Text = "Видалити";
            buttonDeleteMatch.UseVisualStyleBackColor = true;
            buttonDeleteMatch.Click += buttonDeleteMatch_Click;
            // 
            // buttonEditMatch
            // 
            buttonEditMatch.Location = new Point(175, 685);
            buttonEditMatch.Name = "buttonEditMatch";
            buttonEditMatch.Size = new Size(130, 35);
            buttonEditMatch.TabIndex = 6;
            buttonEditMatch.Text = "Редагувати";
            buttonEditMatch.UseVisualStyleBackColor = true;
            buttonEditMatch.Click += buttonEditMatch_Click;
            // 
            // buttonAddMatch
            // 
            buttonAddMatch.Location = new Point(30, 685);
            buttonAddMatch.Name = "buttonAddMatch";
            buttonAddMatch.Size = new Size(130, 35);
            buttonAddMatch.TabIndex = 7;
            buttonAddMatch.Text = "Додати матч";
            buttonAddMatch.UseVisualStyleBackColor = true;
            buttonAddMatch.Click += buttonAddMatch_Click;
            // 
            // labelDateTo
            // 
            labelDateTo.AutoSize = true;
            labelDateTo.Location = new Point(630, 60);
            labelDateTo.Name = "labelDateTo";
            labelDateTo.Size = new Size(31, 20);
            labelDateTo.TabIndex = 8;
            labelDateTo.Text = "До:";
            // 
            // labelDateFrom
            // 
            labelDateFrom.AutoSize = true;
            labelDateFrom.Location = new Point(450, 60);
            labelDateFrom.Name = "labelDateFrom";
            labelDateFrom.Size = new Size(33, 20);
            labelDateFrom.TabIndex = 9;
            labelDateFrom.Text = "Від:";
            // 
            // buttonDetails
            // 
            buttonDetails.FlatAppearance.BorderSize = 0;
            buttonDetails.FlatStyle = FlatStyle.Flat;
            buttonDetails.Font = new Font("Segoe UI", 10F);
            buttonDetails.Location = new Point(484, 679);
            buttonDetails.Name = "buttonDetails";
            buttonDetails.Size = new Size(190, 45);
            buttonDetails.TabIndex = 10;
            buttonDetails.Text = "Деталі матчу";
            buttonDetails.TextAlign = ContentAlignment.MiddleLeft;
            buttonDetails.UseVisualStyleBackColor = true;
            buttonDetails.Click += buttonDetails_Click;
            // 
            // MatchesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 734);
            Controls.Add(buttonDetails);
            Controls.Add(labelDateFrom);
            Controls.Add(labelDateTo);
            Controls.Add(buttonAddMatch);
            Controls.Add(buttonEditMatch);
            Controls.Add(buttonDeleteMatch);
            Controls.Add(dataGridViewMatches);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(dateTimePickerStart);
            Controls.Add(textBoxSearch);
            Controls.Add(labelTitle);
            MinimumSize = new Size(1000, 650);
            Name = "MatchesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Футбольні матчі";
            Load += MatchesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private TextBox textBoxSearch;
        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private DataGridView dataGridViewMatches;
        private DataGridViewTextBoxColumn ColumnMatchId;
        private DataGridViewTextBoxColumn ColumnDate;
        private DataGridViewTextBoxColumn ColumnHomeTeam;
        private DataGridViewTextBoxColumn ColumnScore;
        private DataGridViewTextBoxColumn ColumnAwayTeam;
        private DataGridViewTextBoxColumn ColumnTournament;
        private DataGridViewTextBoxColumn ColumnLocation;
        private Button buttonDeleteMatch;
        private Button buttonEditMatch;
        private Button buttonAddMatch;
        private Label labelDateTo;
        private Label labelDateFrom;
        private Button buttonDetails;
    }
}