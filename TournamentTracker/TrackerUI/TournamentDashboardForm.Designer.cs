namespace TrackerUI
{
    partial class TournamentDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TournamentDashboardForm));
            createTeamLabel = new Label();
            loadOldTournamentLabel = new Label();
            loadTournamentDropDown = new ComboBox();
            loadTournamentButton = new Button();
            createNewTournamentButton = new Button();
            refreshButton = new Button();
            SuspendLayout();
            // 
            // createTeamLabel
            // 
            createTeamLabel.AutoSize = true;
            createTeamLabel.Font = new Font("Segoe UI Light", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            createTeamLabel.ForeColor = SystemColors.MenuHighlight;
            createTeamLabel.Location = new Point(16, 33);
            createTeamLabel.Name = "createTeamLabel";
            createTeamLabel.Size = new Size(405, 50);
            createTeamLabel.TabIndex = 4;
            createTeamLabel.Text = "Tournament Dashboard";
            // 
            // loadOldTournamentLabel
            // 
            loadOldTournamentLabel.AutoSize = true;
            loadOldTournamentLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            loadOldTournamentLabel.ForeColor = SystemColors.MenuHighlight;
            loadOldTournamentLabel.Location = new Point(49, 115);
            loadOldTournamentLabel.Name = "loadOldTournamentLabel";
            loadOldTournamentLabel.Size = new Size(322, 37);
            loadOldTournamentLabel.TabIndex = 5;
            loadOldTournamentLabel.Text = "Load Existing Tournament";
            // 
            // loadTournamentDropDown
            // 
            loadTournamentDropDown.FormattingEnabled = true;
            loadTournamentDropDown.Location = new Point(16, 171);
            loadTournamentDropDown.Name = "loadTournamentDropDown";
            loadTournamentDropDown.Size = new Size(385, 38);
            loadTournamentDropDown.TabIndex = 16;
            // 
            // loadTournamentButton
            // 
            loadTournamentButton.FlatAppearance.BorderColor = Color.Silver;
            loadTournamentButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            loadTournamentButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            loadTournamentButton.FlatStyle = FlatStyle.Flat;
            loadTournamentButton.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);
            loadTournamentButton.ForeColor = SystemColors.MenuHighlight;
            loadTournamentButton.Location = new Point(85, 215);
            loadTournamentButton.Name = "loadTournamentButton";
            loadTournamentButton.Size = new Size(243, 51);
            loadTournamentButton.TabIndex = 24;
            loadTournamentButton.Text = "Load Tournament";
            loadTournamentButton.UseVisualStyleBackColor = true;
            loadTournamentButton.Click += loadTournamentButton_Click;
            // 
            // createNewTournamentButton
            // 
            createNewTournamentButton.FlatAppearance.BorderColor = Color.Silver;
            createNewTournamentButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createNewTournamentButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createNewTournamentButton.FlatStyle = FlatStyle.Flat;
            createNewTournamentButton.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point);
            createNewTournamentButton.ForeColor = SystemColors.MenuHighlight;
            createNewTournamentButton.Location = new Point(49, 310);
            createNewTournamentButton.Name = "createNewTournamentButton";
            createNewTournamentButton.Size = new Size(322, 116);
            createNewTournamentButton.TabIndex = 25;
            createNewTournamentButton.Text = "Create Tournament";
            createNewTournamentButton.UseVisualStyleBackColor = true;
            createNewTournamentButton.Click += createNewTournamentButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.ForeColor = SystemColors.MenuHighlight;
            refreshButton.Location = new Point(128, 272);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(146, 32);
            refreshButton.TabIndex = 26;
            refreshButton.Text = "Refresh Form";
            refreshButton.UseVisualStyleBackColor = true;
            refreshButton.Click += refreshButton_Click;
            // 
            // TournamentDashboardForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(433, 451);
            Controls.Add(refreshButton);
            Controls.Add(createNewTournamentButton);
            Controls.Add(loadTournamentButton);
            Controls.Add(loadTournamentDropDown);
            Controls.Add(loadOldTournamentLabel);
            Controls.Add(createTeamLabel);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "TournamentDashboardForm";
            Text = "Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label createTeamLabel;
        private Label loadOldTournamentLabel;
        private ComboBox loadTournamentDropDown;
        private Button loadTournamentButton;
        private Button createNewTournamentButton;
        private Button refreshButton;
    }
}