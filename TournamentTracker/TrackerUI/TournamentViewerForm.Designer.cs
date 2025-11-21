namespace TrackerUI
{
    partial class TournamentViewerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TournamentViewerForm));
            headerLabel = new Label();
            tournamentName = new Label();
            roundLabel = new Label();
            roundDropDown = new ComboBox();
            unplayedOnlyCheckbox = new CheckBox();
            matchupListbox = new ListBox();
            teamOneName = new Label();
            teamOneScore = new Label();
            t1ScoreValue = new TextBox();
            t2ScoreValue = new TextBox();
            teamTwoScore = new Label();
            teamTwoName = new Label();
            vsLabel = new Label();
            scoreButton = new Button();
            deleteTournamentButton = new Button();
            SuspendLayout();
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI Light", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
            headerLabel.ForeColor = SystemColors.MenuHighlight;
            headerLabel.Location = new Point(21, 23);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(214, 50);
            headerLabel.TabIndex = 0;
            headerLabel.Text = "Tournament:";
            // 
            // tournamentName
            // 
            tournamentName.AutoSize = true;
            tournamentName.Font = new Font("Segoe UI Light", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
            tournamentName.ForeColor = SystemColors.MenuHighlight;
            tournamentName.Location = new Point(241, 23);
            tournamentName.Name = "tournamentName";
            tournamentName.Size = new Size(150, 50);
            tournamentName.TabIndex = 1;
            tournamentName.Text = "<none>";
            // 
            // roundLabel
            // 
            roundLabel.AutoSize = true;
            roundLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point);
            roundLabel.ForeColor = SystemColors.MenuHighlight;
            roundLabel.Location = new Point(21, 92);
            roundLabel.Name = "roundLabel";
            roundLabel.Size = new Size(97, 38);
            roundLabel.TabIndex = 2;
            roundLabel.Text = "Round";
            // 
            // roundDropDown
            // 
            roundDropDown.FormattingEnabled = true;
            roundDropDown.Location = new Point(124, 92);
            roundDropDown.Name = "roundDropDown";
            roundDropDown.Size = new Size(232, 38);
            roundDropDown.TabIndex = 3;
            roundDropDown.SelectedIndexChanged += roundDropDown_SelectedIndexChanged;
            // 
            // unplayedOnlyCheckbox
            // 
            unplayedOnlyCheckbox.AutoSize = true;
            unplayedOnlyCheckbox.FlatStyle = FlatStyle.Flat;
            unplayedOnlyCheckbox.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            unplayedOnlyCheckbox.ForeColor = SystemColors.MenuHighlight;
            unplayedOnlyCheckbox.Location = new Point(124, 136);
            unplayedOnlyCheckbox.Name = "unplayedOnlyCheckbox";
            unplayedOnlyCheckbox.Size = new Size(209, 41);
            unplayedOnlyCheckbox.TabIndex = 4;
            unplayedOnlyCheckbox.Text = "Unplayed Only";
            unplayedOnlyCheckbox.UseVisualStyleBackColor = true;
            unplayedOnlyCheckbox.CheckedChanged += unplayedOnlyCheckbox_CheckedChanged;
            // 
            // matchupListbox
            // 
            matchupListbox.FormattingEnabled = true;
            matchupListbox.ItemHeight = 30;
            matchupListbox.Location = new Point(21, 199);
            matchupListbox.Name = "matchupListbox";
            matchupListbox.Size = new Size(335, 244);
            matchupListbox.TabIndex = 5;
            matchupListbox.SelectedIndexChanged += matchupListbox_SelectedIndexChanged;
            // 
            // teamOneName
            // 
            teamOneName.AutoSize = true;
            teamOneName.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point);
            teamOneName.ForeColor = SystemColors.MenuHighlight;
            teamOneName.Location = new Point(375, 187);
            teamOneName.Name = "teamOneName";
            teamOneName.Size = new Size(169, 38);
            teamOneName.TabIndex = 6;
            teamOneName.Text = "<teamOne>";
            // 
            // teamOneScore
            // 
            teamOneScore.AutoSize = true;
            teamOneScore.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point);
            teamOneScore.ForeColor = SystemColors.MenuHighlight;
            teamOneScore.Location = new Point(378, 231);
            teamOneScore.Name = "teamOneScore";
            teamOneScore.Size = new Size(86, 38);
            teamOneScore.TabIndex = 7;
            teamOneScore.Text = "Score";
            // 
            // t1ScoreValue
            // 
            t1ScoreValue.Location = new Point(470, 233);
            t1ScoreValue.Name = "t1ScoreValue";
            t1ScoreValue.Size = new Size(93, 35);
            t1ScoreValue.TabIndex = 8;
            // 
            // t2ScoreValue
            // 
            t2ScoreValue.Location = new Point(470, 389);
            t2ScoreValue.Name = "t2ScoreValue";
            t2ScoreValue.Size = new Size(93, 35);
            t2ScoreValue.TabIndex = 11;
            // 
            // teamTwoScore
            // 
            teamTwoScore.AutoSize = true;
            teamTwoScore.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point);
            teamTwoScore.ForeColor = SystemColors.MenuHighlight;
            teamTwoScore.Location = new Point(378, 386);
            teamTwoScore.Name = "teamTwoScore";
            teamTwoScore.Size = new Size(86, 38);
            teamTwoScore.TabIndex = 10;
            teamTwoScore.Text = "Score";
            // 
            // teamTwoName
            // 
            teamTwoName.AutoSize = true;
            teamTwoName.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point);
            teamTwoName.ForeColor = SystemColors.MenuHighlight;
            teamTwoName.Location = new Point(378, 345);
            teamTwoName.Name = "teamTwoName";
            teamTwoName.Size = new Size(166, 38);
            teamTwoName.TabIndex = 9;
            teamTwoName.Text = "<teamTwo>";
            // 
            // vsLabel
            // 
            vsLabel.AutoSize = true;
            vsLabel.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point);
            vsLabel.ForeColor = SystemColors.MenuHighlight;
            vsLabel.Location = new Point(437, 294);
            vsLabel.Name = "vsLabel";
            vsLabel.Size = new Size(71, 38);
            vsLabel.TabIndex = 12;
            vsLabel.Text = "-VS-";
            // 
            // scoreButton
            // 
            scoreButton.FlatAppearance.BorderColor = Color.Silver;
            scoreButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            scoreButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            scoreButton.FlatStyle = FlatStyle.Flat;
            scoreButton.Location = new Point(602, 287);
            scoreButton.Name = "scoreButton";
            scoreButton.Size = new Size(94, 45);
            scoreButton.TabIndex = 13;
            scoreButton.Text = "Score";
            scoreButton.UseVisualStyleBackColor = true;
            scoreButton.Click += scoreButton_Click;
            // 
            // deleteTournamentButton
            // 
            deleteTournamentButton.ForeColor = Color.Red;
            deleteTournamentButton.Location = new Point(21, 461);
            deleteTournamentButton.Name = "deleteTournamentButton";
            deleteTournamentButton.Size = new Size(223, 48);
            deleteTournamentButton.TabIndex = 14;
            deleteTournamentButton.Text = "Delete Button";
            deleteTournamentButton.UseVisualStyleBackColor = true;
            deleteTournamentButton.Click += deleteTournamentButton_Click;
            // 
            // TournamentViewerForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(708, 521);
            Controls.Add(deleteTournamentButton);
            Controls.Add(scoreButton);
            Controls.Add(vsLabel);
            Controls.Add(t2ScoreValue);
            Controls.Add(teamTwoScore);
            Controls.Add(teamTwoName);
            Controls.Add(t1ScoreValue);
            Controls.Add(teamOneScore);
            Controls.Add(teamOneName);
            Controls.Add(matchupListbox);
            Controls.Add(unplayedOnlyCheckbox);
            Controls.Add(roundDropDown);
            Controls.Add(roundLabel);
            Controls.Add(tournamentName);
            Controls.Add(headerLabel);
            Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            ForeColor = SystemColors.MenuHighlight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "TournamentViewerForm";
            Text = "Tournament Viewer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headerLabel;
        private Label tournamentName;
        private Label roundLabel;
        private ComboBox roundDropDown;
        private CheckBox unplayedOnlyCheckbox;
        private ListBox matchupListbox;
        private Label teamOneName;
        private Label teamOneScore;
        private TextBox t1ScoreValue;
        private TextBox t2ScoreValue;
        private Label teamTwoScore;
        private Label teamTwoName;
        private Label vsLabel;
        private Button scoreButton;
        private Button deleteTournamentButton;
    }
}