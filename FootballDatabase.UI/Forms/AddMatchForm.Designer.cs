namespace FootballDatabase.UI.Forms
{
    partial class AddMatchForm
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
            dateTimePickerDate = new DateTimePicker();
            labelHomeTeam = new Label();
            comboBoxHomeTeam = new ComboBox();
            labelAwayTeam = new Label();
            comboBoxAwayTeam = new ComboBox();
            labelHomeScore = new Label();
            numericUpDownHomeScore = new NumericUpDown();
            labelAwayScore = new Label();
            numericUpDownAwayScore = new NumericUpDown();
            labelTournament = new Label();
            comboBoxTournament = new ComboBox();
            labelLocation = new Label();
            comboBoxLocation = new ComboBox();
            checkBoxNeutral = new CheckBox();
            buttonCancel = new Button();
            buttonSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHomeScore).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAwayScore).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(30, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(362, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "\tДодавання нового матчу";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(30, 85);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(85, 20);
            labelDate.TabIndex = 1;
            labelDate.Text = "Дата матчу";
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(250, 82);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(250, 27);
            dateTimePickerDate.TabIndex = 2;
            // 
            // labelHomeTeam
            // 
            labelHomeTeam.AutoSize = true;
            labelHomeTeam.Location = new Point(30, 135);
            labelHomeTeam.Name = "labelHomeTeam";
            labelHomeTeam.Size = new Size(142, 20);
            labelHomeTeam.TabIndex = 3;
            labelHomeTeam.Text = "Команда-господар";
            // 
            // comboBoxHomeTeam
            // 
            comboBoxHomeTeam.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxHomeTeam.FormattingEnabled = true;
            comboBoxHomeTeam.Location = new Point(250, 132);
            comboBoxHomeTeam.Name = "comboBoxHomeTeam";
            comboBoxHomeTeam.Size = new Size(350, 28);
            comboBoxHomeTeam.TabIndex = 4;
            // 
            // labelAwayTeam
            // 
            labelAwayTeam.AutoSize = true;
            labelAwayTeam.Location = new Point(30, 185);
            labelAwayTeam.Name = "labelAwayTeam";
            labelAwayTeam.Size = new Size(108, 20);
            labelAwayTeam.TabIndex = 5;
            labelAwayTeam.Text = "Команда-гість";
            // 
            // comboBoxAwayTeam
            // 
            comboBoxAwayTeam.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAwayTeam.FormattingEnabled = true;
            comboBoxAwayTeam.Location = new Point(250, 182);
            comboBoxAwayTeam.Name = "comboBoxAwayTeam";
            comboBoxAwayTeam.Size = new Size(350, 28);
            comboBoxAwayTeam.TabIndex = 6;
            // 
            // labelHomeScore
            // 
            labelHomeScore.AutoSize = true;
            labelHomeScore.Location = new Point(30, 235);
            labelHomeScore.Name = "labelHomeScore";
            labelHomeScore.Size = new Size(145, 20);
            labelHomeScore.TabIndex = 7;
            labelHomeScore.Text = "Рахунок господарів";
            // 
            // numericUpDownHomeScore
            // 
            numericUpDownHomeScore.Location = new Point(250, 232);
            numericUpDownHomeScore.Name = "numericUpDownHomeScore";
            numericUpDownHomeScore.Size = new Size(120, 27);
            numericUpDownHomeScore.TabIndex = 8;
            // 
            // labelAwayScore
            // 
            labelAwayScore.AutoSize = true;
            labelAwayScore.Location = new Point(30, 285);
            labelAwayScore.Name = "labelAwayScore";
            labelAwayScore.Size = new Size(113, 20);
            labelAwayScore.TabIndex = 9;
            labelAwayScore.Text = "Рахунок гостей";
            // 
            // numericUpDownAwayScore
            // 
            numericUpDownAwayScore.Location = new Point(250, 282);
            numericUpDownAwayScore.Name = "numericUpDownAwayScore";
            numericUpDownAwayScore.Size = new Size(120, 27);
            numericUpDownAwayScore.TabIndex = 10;
            // 
            // labelTournament
            // 
            labelTournament.AutoSize = true;
            labelTournament.Location = new Point(30, 335);
            labelTournament.Name = "labelTournament";
            labelTournament.Size = new Size(55, 20);
            labelTournament.TabIndex = 11;
            labelTournament.Text = "Турнір";
            // 
            // comboBoxTournament
            // 
            comboBoxTournament.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTournament.FormattingEnabled = true;
            comboBoxTournament.Location = new Point(250, 332);
            comboBoxTournament.Name = "comboBoxTournament";
            comboBoxTournament.Size = new Size(350, 28);
            comboBoxTournament.TabIndex = 12;
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Location = new Point(30, 385);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(139, 20);
            labelLocation.TabIndex = 13;
            labelLocation.Text = "Місце проведення";
            // 
            // comboBoxLocation
            // 
            comboBoxLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLocation.FormattingEnabled = true;
            comboBoxLocation.Location = new Point(250, 382);
            comboBoxLocation.Name = "comboBoxLocation";
            comboBoxLocation.Size = new Size(350, 28);
            comboBoxLocation.TabIndex = 14;
            // 
            // checkBoxNeutral
            // 
            checkBoxNeutral.AutoSize = true;
            checkBoxNeutral.Location = new Point(250, 435);
            checkBoxNeutral.Name = "checkBoxNeutral";
            checkBoxNeutral.Size = new Size(153, 24);
            checkBoxNeutral.TabIndex = 15;
            checkBoxNeutral.Text = "Нейтральне поле";
            checkBoxNeutral.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(475, 500);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(125, 40);
            buttonCancel.TabIndex = 16;
            buttonCancel.Text = "Скасувати";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(330, 500);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(125, 40);
            buttonSave.TabIndex = 17;
            buttonSave.Text = "Зберегти";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // AddMatchForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 553);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Controls.Add(checkBoxNeutral);
            Controls.Add(comboBoxLocation);
            Controls.Add(labelLocation);
            Controls.Add(comboBoxTournament);
            Controls.Add(labelTournament);
            Controls.Add(numericUpDownAwayScore);
            Controls.Add(labelAwayScore);
            Controls.Add(numericUpDownHomeScore);
            Controls.Add(labelHomeScore);
            Controls.Add(comboBoxAwayTeam);
            Controls.Add(labelAwayTeam);
            Controls.Add(comboBoxHomeTeam);
            Controls.Add(labelHomeTeam);
            Controls.Add(dateTimePickerDate);
            Controls.Add(labelDate);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddMatchForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Додавання матчу";
            Load += AddMatchForm_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownHomeScore).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAwayScore).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Label labelHomeTeam;
        private ComboBox comboBoxHomeTeam;
        private Label labelAwayTeam;
        private ComboBox comboBoxAwayTeam;
        private Label labelHomeScore;
        private NumericUpDown numericUpDownHomeScore;
        private Label labelAwayScore;
        private NumericUpDown numericUpDownAwayScore;
        private Label labelTournament;
        private ComboBox comboBoxTournament;
        private Label labelLocation;
        private ComboBox comboBoxLocation;
        private CheckBox checkBoxNeutral;
        private Button buttonCancel;
        private Button buttonSave;
    }
}