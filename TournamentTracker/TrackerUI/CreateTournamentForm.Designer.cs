namespace TrackerUI
{
    partial class CreateTournamentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateTournamentForm));
            createTournamentLabel = new Label();
            tournamentNameBox = new TextBox();
            tournamentName = new Label();
            entryFeeValue = new TextBox();
            entryFeeLabel = new Label();
            teamDropDown = new ComboBox();
            selectteamLabel = new Label();
            createTeamLink = new LinkLabel();
            addTeamButton = new Button();
            playersListbox = new ListBox();
            tournamentplayersLabel = new Label();
            deleteSelectedTeam = new Button();
            deleteSelectedPrize = new Button();
            prizeLabel = new Label();
            prizeListBox = new ListBox();
            createTournamentButton = new Button();
            createPrizeButton = new Button();
            SuspendLayout();
            // 
            // createTournamentLabel
            // 
            createTournamentLabel.AutoSize = true;
            createTournamentLabel.Font = new Font("Segoe UI Light", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
            createTournamentLabel.ForeColor = SystemColors.MenuHighlight;
            createTournamentLabel.Location = new Point(2, 8);
            createTournamentLabel.Name = "createTournamentLabel";
            createTournamentLabel.Size = new Size(325, 50);
            createTournamentLabel.TabIndex = 1;
            createTournamentLabel.Text = "Create Tournament:";
            createTournamentLabel.Click += createTournamentLabel_Click;
            // 
            // tournamentNameBox
            // 
            tournamentNameBox.Location = new Point(12, 102);
            tournamentNameBox.Name = "tournamentNameBox";
            tournamentNameBox.Size = new Size(307, 35);
            tournamentNameBox.TabIndex = 10;
            // 
            // tournamentName
            // 
            tournamentName.AutoSize = true;
            tournamentName.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            tournamentName.ForeColor = SystemColors.MenuHighlight;
            tournamentName.Location = new Point(12, 67);
            tournamentName.Name = "tournamentName";
            tournamentName.Size = new Size(214, 32);
            tournamentName.TabIndex = 9;
            tournamentName.Text = "Tournament Name";
            // 
            // entryFeeValue
            // 
            entryFeeValue.Location = new Point(150, 146);
            entryFeeValue.Name = "entryFeeValue";
            entryFeeValue.Size = new Size(124, 35);
            entryFeeValue.TabIndex = 12;
            entryFeeValue.Text = "0";
            entryFeeValue.TextAlign = HorizontalAlignment.Right;
            entryFeeValue.TextChanged += t1ScoreValue_TextChanged;
            // 
            // entryFeeLabel
            // 
            entryFeeLabel.AutoSize = true;
            entryFeeLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            entryFeeLabel.ForeColor = SystemColors.MenuHighlight;
            entryFeeLabel.Location = new Point(12, 143);
            entryFeeLabel.Name = "entryFeeLabel";
            entryFeeLabel.Size = new Size(113, 32);
            entryFeeLabel.TabIndex = 11;
            entryFeeLabel.Text = "Entry Fee";
            // 
            // teamDropDown
            // 
            teamDropDown.FormattingEnabled = true;
            teamDropDown.Location = new Point(12, 281);
            teamDropDown.Name = "teamDropDown";
            teamDropDown.Size = new Size(307, 38);
            teamDropDown.TabIndex = 14;
            // 
            // selectteamLabel
            // 
            selectteamLabel.AutoSize = true;
            selectteamLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            selectteamLabel.ForeColor = SystemColors.MenuHighlight;
            selectteamLabel.Location = new Point(12, 246);
            selectteamLabel.Name = "selectteamLabel";
            selectteamLabel.Size = new Size(142, 32);
            selectteamLabel.TabIndex = 13;
            selectteamLabel.Text = "Select Team";
            // 
            // createTeamLink
            // 
            createTeamLink.AutoSize = true;
            createTeamLink.LinkColor = Color.Coral;
            createTeamLink.Location = new Point(197, 246);
            createTeamLink.Name = "createTeamLink";
            createTeamLink.Size = new Size(122, 30);
            createTeamLink.TabIndex = 15;
            createTeamLink.TabStop = true;
            createTeamLink.Text = "CreateTeam";
            createTeamLink.VisitedLinkColor = Color.Black;
            createTeamLink.LinkClicked += createTeamLink_LinkClicked;
            // 
            // addTeamButton
            // 
            addTeamButton.FlatAppearance.BorderColor = Color.Silver;
            addTeamButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            addTeamButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            addTeamButton.FlatStyle = FlatStyle.Flat;
            addTeamButton.ForeColor = SystemColors.MenuHighlight;
            addTeamButton.Location = new Point(63, 344);
            addTeamButton.Name = "addTeamButton";
            addTeamButton.Size = new Size(196, 45);
            addTeamButton.TabIndex = 16;
            addTeamButton.Text = "Add Team";
            addTeamButton.UseVisualStyleBackColor = true;
            addTeamButton.Click += addTeamButton_Click;
            // 
            // playersListbox
            // 
            playersListbox.FormattingEnabled = true;
            playersListbox.ItemHeight = 30;
            playersListbox.Location = new Point(348, 100);
            playersListbox.Name = "playersListbox";
            playersListbox.Size = new Size(295, 154);
            playersListbox.TabIndex = 18;
            playersListbox.SelectedIndexChanged += matchupListbox_SelectedIndexChanged;
            // 
            // tournamentplayersLabel
            // 
            tournamentplayersLabel.AutoSize = true;
            tournamentplayersLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            tournamentplayersLabel.ForeColor = SystemColors.MenuHighlight;
            tournamentplayersLabel.Location = new Point(348, 65);
            tournamentplayersLabel.Name = "tournamentplayersLabel";
            tournamentplayersLabel.Size = new Size(164, 32);
            tournamentplayersLabel.TabIndex = 19;
            tournamentplayersLabel.Text = "Teams/Players";
            // 
            // deleteSelectedTeam
            // 
            deleteSelectedTeam.FlatAppearance.BorderColor = Color.Silver;
            deleteSelectedTeam.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            deleteSelectedTeam.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            deleteSelectedTeam.FlatStyle = FlatStyle.Flat;
            deleteSelectedTeam.ForeColor = SystemColors.MenuHighlight;
            deleteSelectedTeam.Location = new Point(649, 183);
            deleteSelectedTeam.Name = "deleteSelectedTeam";
            deleteSelectedTeam.Size = new Size(123, 71);
            deleteSelectedTeam.TabIndex = 20;
            deleteSelectedTeam.Text = "Delete Selected";
            deleteSelectedTeam.UseVisualStyleBackColor = true;
            deleteSelectedTeam.Click += deleteSelectedTeam_Click_1;
            // 
            // deleteSelectedPrize
            // 
            deleteSelectedPrize.FlatAppearance.BorderColor = Color.Silver;
            deleteSelectedPrize.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            deleteSelectedPrize.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            deleteSelectedPrize.FlatStyle = FlatStyle.Flat;
            deleteSelectedPrize.ForeColor = SystemColors.MenuHighlight;
            deleteSelectedPrize.Location = new Point(649, 383);
            deleteSelectedPrize.Name = "deleteSelectedPrize";
            deleteSelectedPrize.Size = new Size(123, 71);
            deleteSelectedPrize.TabIndex = 23;
            deleteSelectedPrize.Text = "Delete Selected";
            deleteSelectedPrize.UseVisualStyleBackColor = true;
            deleteSelectedPrize.Click += deleteSelectedPrize_Click;
            // 
            // prizeLabel
            // 
            prizeLabel.AutoSize = true;
            prizeLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            prizeLabel.ForeColor = SystemColors.MenuHighlight;
            prizeLabel.Location = new Point(348, 265);
            prizeLabel.Name = "prizeLabel";
            prizeLabel.Size = new Size(75, 32);
            prizeLabel.TabIndex = 22;
            prizeLabel.Text = "Prizes";
            // 
            // prizeListBox
            // 
            prizeListBox.FormattingEnabled = true;
            prizeListBox.ItemHeight = 30;
            prizeListBox.Location = new Point(348, 300);
            prizeListBox.Name = "prizeListBox";
            prizeListBox.Size = new Size(295, 154);
            prizeListBox.TabIndex = 21;
            // 
            // createTournamentButton
            // 
            createTournamentButton.FlatAppearance.BorderColor = Color.Silver;
            createTournamentButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createTournamentButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createTournamentButton.FlatStyle = FlatStyle.Flat;
            createTournamentButton.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);
            createTournamentButton.ForeColor = SystemColors.MenuHighlight;
            createTournamentButton.Location = new Point(197, 488);
            createTournamentButton.Name = "createTournamentButton";
            createTournamentButton.Size = new Size(283, 45);
            createTournamentButton.TabIndex = 24;
            createTournamentButton.Text = "Create Tournament";
            createTournamentButton.UseVisualStyleBackColor = true;
            createTournamentButton.Click += createTournamentButton_Click;
            // 
            // createPrizeButton
            // 
            createPrizeButton.FlatAppearance.BorderColor = Color.Silver;
            createPrizeButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createPrizeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createPrizeButton.FlatStyle = FlatStyle.Flat;
            createPrizeButton.ForeColor = SystemColors.MenuHighlight;
            createPrizeButton.Location = new Point(649, 300);
            createPrizeButton.Name = "createPrizeButton";
            createPrizeButton.Size = new Size(123, 71);
            createPrizeButton.TabIndex = 17;
            createPrizeButton.Text = "Create Prize";
            createPrizeButton.UseVisualStyleBackColor = true;
            createPrizeButton.Click += createPrizeButton_Click;
            // 
            // CreateTournamentForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(793, 551);
            Controls.Add(createTournamentButton);
            Controls.Add(deleteSelectedPrize);
            Controls.Add(prizeLabel);
            Controls.Add(prizeListBox);
            Controls.Add(deleteSelectedTeam);
            Controls.Add(tournamentplayersLabel);
            Controls.Add(playersListbox);
            Controls.Add(createPrizeButton);
            Controls.Add(addTeamButton);
            Controls.Add(createTeamLink);
            Controls.Add(teamDropDown);
            Controls.Add(selectteamLabel);
            Controls.Add(entryFeeValue);
            Controls.Add(entryFeeLabel);
            Controls.Add(tournamentNameBox);
            Controls.Add(tournamentName);
            Controls.Add(createTournamentLabel);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "CreateTournamentForm";
            Text = "Create Tournament";
            Load += CreateTournamentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label createTournamentLabel;
        private TextBox tournamentNameBox;
        private Label tournamentName;
        private TextBox entryFeeValue;
        private Label entryFeeLabel;
        private ComboBox teamDropDown;
        private Label selectteamLabel;
        private LinkLabel createTeamLink;
        private Button addTeamButton;
        private ListBox playersListbox;
        private Label tournamentplayersLabel;
        private Button deleteSelectedTeam;
        private Button deleteSelectedPrize;
        private Label prizeLabel;
        private ListBox prizeListBox;
        private Button createTournamentButton;
        private Button createPrizeButton;
    }
}