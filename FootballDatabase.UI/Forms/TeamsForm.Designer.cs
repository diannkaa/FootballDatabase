namespace FootballDatabase.UI.Forms
{
    partial class TeamsForm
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
            dataGridViewTeams = new DataGridView();
            buttonDeleteTeam = new Button();
            buttonEditTeam = new Button();
            buttonAddTeam = new Button();
            ColumnTeamId = new DataGridViewTextBoxColumn();
            ColumnTeamName = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTeams).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(30, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(402, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Список футбольних команд";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Font = new Font("Segoe UI", 10F);
            textBoxSearch.Location = new Point(30, 85);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(350, 30);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // dataGridViewTeams
            // 
            dataGridViewTeams.AllowUserToAddRows = false;
            dataGridViewTeams.AllowUserToDeleteRows = false;
            dataGridViewTeams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTeams.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTeams.Columns.AddRange(new DataGridViewColumn[] { ColumnTeamId, ColumnTeamName });
            dataGridViewTeams.Location = new Point(30, 140);
            dataGridViewTeams.MultiSelect = false;
            dataGridViewTeams.Name = "dataGridViewTeams";
            dataGridViewTeams.ReadOnly = true;
            dataGridViewTeams.RowHeadersVisible = false;
            dataGridViewTeams.RowHeadersWidth = 51;
            dataGridViewTeams.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTeams.Size = new Size(920, 420);
            dataGridViewTeams.TabIndex = 2;
            // 
            // buttonDeleteTeam
            // 
            buttonDeleteTeam.Location = new Point(820, 83);
            buttonDeleteTeam.Name = "buttonDeleteTeam";
            buttonDeleteTeam.Size = new Size(110, 35);
            buttonDeleteTeam.TabIndex = 3;
            buttonDeleteTeam.Text = "Видалити";
            buttonDeleteTeam.UseVisualStyleBackColor = true;
            buttonDeleteTeam.Click += buttonDeleteTeam_Click;
            // 
            // buttonEditTeam
            // 
            buttonEditTeam.Location = new Point(695, 83);
            buttonEditTeam.Name = "buttonEditTeam";
            buttonEditTeam.Size = new Size(110, 35);
            buttonEditTeam.TabIndex = 4;
            buttonEditTeam.Text = "Редагувати";
            buttonEditTeam.UseVisualStyleBackColor = true;
            buttonEditTeam.Click += buttonEditTeam_Click;
            // 
            // buttonAddTeam
            // 
            buttonAddTeam.Location = new Point(570, 83);
            buttonAddTeam.Name = "buttonAddTeam";
            buttonAddTeam.Size = new Size(110, 35);
            buttonAddTeam.TabIndex = 5;
            buttonAddTeam.Text = "Додати";
            buttonAddTeam.UseVisualStyleBackColor = true;
            buttonAddTeam.Click += buttonAddTeam_Click;
            // 
            // ColumnTeamId
            // 
            ColumnTeamId.DataPropertyName = "Id";
            ColumnTeamId.HeaderText = "ID";
            ColumnTeamId.MinimumWidth = 6;
            ColumnTeamId.Name = "ColumnTeamId";
            ColumnTeamId.ReadOnly = true;
            ColumnTeamId.Visible = false;
            // 
            // ColumnTeamName
            // 
            ColumnTeamName.DataPropertyName = "Name";
            ColumnTeamName.HeaderText = "Назва команди";
            ColumnTeamName.MinimumWidth = 6;
            ColumnTeamName.Name = "ColumnTeamName";
            ColumnTeamName.ReadOnly = true;
            // 
            // TeamsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 603);
            Controls.Add(buttonAddTeam);
            Controls.Add(buttonEditTeam);
            Controls.Add(buttonDeleteTeam);
            Controls.Add(dataGridViewTeams);
            Controls.Add(textBoxSearch);
            Controls.Add(labelTitle);
            MinimumSize = new Size(900, 550);
            Name = "TeamsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Команди";
            Load += TeamsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTeams).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private TextBox textBoxSearch;
        private DataGridView dataGridViewTeams;
        private Button buttonDeleteTeam;
        private Button buttonEditTeam;
        private Button buttonAddTeam;
        private DataGridViewTextBoxColumn ColumnTeamId;
        private DataGridViewTextBoxColumn ColumnTeamName;
    }
}