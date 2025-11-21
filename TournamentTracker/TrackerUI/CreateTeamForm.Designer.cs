namespace TrackerUI
{
    partial class CreateTeamForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateTeamForm));
            createTeamLabel = new Label();
            teamNameLabel = new Label();
            teamNameTextbox = new TextBox();
            selctNewMemberLabel = new Label();
            teamDropDown = new ComboBox();
            addMemberButton = new Button();
            addNewMemberBox = new GroupBox();
            createMemberButton = new Button();
            cellphoneLabel = new Label();
            cellphoneNumberValue = new TextBox();
            emailLabel = new Label();
            emailValue = new TextBox();
            lastNameLabel = new Label();
            lastNameValue = new TextBox();
            firstNameLabel = new Label();
            firstNameValue = new TextBox();
            teamMembersListBox = new ListBox();
            createTeamButton = new Button();
            removeTeamMemberButton = new Button();
            addNewMemberBox.SuspendLayout();
            SuspendLayout();
            // 
            // createTeamLabel
            // 
            createTeamLabel.AutoSize = true;
            createTeamLabel.Font = new Font("Segoe UI Light", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
            createTeamLabel.ForeColor = SystemColors.MenuHighlight;
            createTeamLabel.Location = new Point(12, 9);
            createTeamLabel.Name = "createTeamLabel";
            createTeamLabel.Size = new Size(221, 50);
            createTeamLabel.TabIndex = 2;
            createTeamLabel.Text = "Create Team:";
            // 
            // teamNameLabel
            // 
            teamNameLabel.AutoSize = true;
            teamNameLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            teamNameLabel.ForeColor = SystemColors.MenuHighlight;
            teamNameLabel.Location = new Point(19, 72);
            teamNameLabel.Name = "teamNameLabel";
            teamNameLabel.Size = new Size(142, 32);
            teamNameLabel.TabIndex = 10;
            teamNameLabel.Text = "Team Name";
            // 
            // teamNameTextbox
            // 
            teamNameTextbox.Location = new Point(19, 107);
            teamNameTextbox.Name = "teamNameTextbox";
            teamNameTextbox.Size = new Size(352, 35);
            teamNameTextbox.TabIndex = 11;
            // 
            // selctNewMemberLabel
            // 
            selctNewMemberLabel.AutoSize = true;
            selctNewMemberLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            selctNewMemberLabel.ForeColor = SystemColors.MenuHighlight;
            selctNewMemberLabel.Location = new Point(19, 151);
            selctNewMemberLabel.Name = "selctNewMemberLabel";
            selctNewMemberLabel.Size = new Size(240, 32);
            selctNewMemberLabel.TabIndex = 12;
            selctNewMemberLabel.Text = "Select Team Member";
            // 
            // teamDropDown
            // 
            teamDropDown.FormattingEnabled = true;
            teamDropDown.Location = new Point(19, 186);
            teamDropDown.Name = "teamDropDown";
            teamDropDown.Size = new Size(352, 38);
            teamDropDown.TabIndex = 15;
            teamDropDown.SelectedIndexChanged += teamDropDown_SelectedIndexChanged;
            // 
            // addMemberButton
            // 
            addMemberButton.FlatAppearance.BorderColor = Color.Silver;
            addMemberButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            addMemberButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            addMemberButton.FlatStyle = FlatStyle.Flat;
            addMemberButton.ForeColor = SystemColors.MenuHighlight;
            addMemberButton.Location = new Point(91, 235);
            addMemberButton.Name = "addMemberButton";
            addMemberButton.Size = new Size(177, 39);
            addMemberButton.TabIndex = 17;
            addMemberButton.Text = "Add Member";
            addMemberButton.UseVisualStyleBackColor = true;
            addMemberButton.Click += addMemberButton_Click;
            // 
            // addNewMemberBox
            // 
            addNewMemberBox.Controls.Add(createMemberButton);
            addNewMemberBox.Controls.Add(cellphoneLabel);
            addNewMemberBox.Controls.Add(cellphoneNumberValue);
            addNewMemberBox.Controls.Add(emailLabel);
            addNewMemberBox.Controls.Add(emailValue);
            addNewMemberBox.Controls.Add(lastNameLabel);
            addNewMemberBox.Controls.Add(lastNameValue);
            addNewMemberBox.Controls.Add(firstNameLabel);
            addNewMemberBox.Controls.Add(firstNameValue);
            addNewMemberBox.ForeColor = SystemColors.MenuHighlight;
            addNewMemberBox.Location = new Point(19, 294);
            addNewMemberBox.Name = "addNewMemberBox";
            addNewMemberBox.Size = new Size(360, 267);
            addNewMemberBox.TabIndex = 19;
            addNewMemberBox.TabStop = false;
            addNewMemberBox.Text = "Add New Member";
            addNewMemberBox.Enter += groupBox1_Enter;
            // 
            // createMemberButton
            // 
            createMemberButton.FlatAppearance.BorderColor = Color.Silver;
            createMemberButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createMemberButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createMemberButton.FlatStyle = FlatStyle.Flat;
            createMemberButton.ForeColor = SystemColors.MenuHighlight;
            createMemberButton.Location = new Point(72, 218);
            createMemberButton.Name = "createMemberButton";
            createMemberButton.Size = new Size(177, 37);
            createMemberButton.TabIndex = 18;
            createMemberButton.Text = "Create Member";
            createMemberButton.UseVisualStyleBackColor = true;
            createMemberButton.Click += createMemberButton_Click;
            // 
            // cellphoneLabel
            // 
            cellphoneLabel.AutoSize = true;
            cellphoneLabel.Location = new Point(6, 176);
            cellphoneLabel.Name = "cellphoneLabel";
            cellphoneLabel.Size = new Size(106, 30);
            cellphoneLabel.TabIndex = 8;
            cellphoneLabel.Text = "Cellphone";
            // 
            // cellphoneNumberValue
            // 
            cellphoneNumberValue.Location = new Point(125, 173);
            cellphoneNumberValue.Name = "cellphoneNumberValue";
            cellphoneNumberValue.Size = new Size(229, 35);
            cellphoneNumberValue.TabIndex = 7;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(6, 131);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(63, 30);
            emailLabel.TabIndex = 6;
            emailLabel.Text = "Email";
            // 
            // emailValue
            // 
            emailValue.Location = new Point(125, 128);
            emailValue.Name = "emailValue";
            emailValue.Size = new Size(229, 35);
            emailValue.TabIndex = 5;
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(6, 89);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(112, 30);
            lastNameLabel.TabIndex = 4;
            lastNameLabel.Text = "Last Name";
            // 
            // lastNameValue
            // 
            lastNameValue.Location = new Point(125, 86);
            lastNameValue.Name = "lastNameValue";
            lastNameValue.Size = new Size(229, 35);
            lastNameValue.TabIndex = 3;
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(6, 45);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(113, 30);
            firstNameLabel.TabIndex = 2;
            firstNameLabel.Text = "First Name";
            // 
            // firstNameValue
            // 
            firstNameValue.Location = new Point(125, 42);
            firstNameValue.Name = "firstNameValue";
            firstNameValue.Size = new Size(229, 35);
            firstNameValue.TabIndex = 1;
            firstNameValue.TextChanged += textBox1_TextChanged;
            // 
            // teamMembersListBox
            // 
            teamMembersListBox.FormattingEnabled = true;
            teamMembersListBox.ItemHeight = 30;
            teamMembersListBox.Location = new Point(397, 107);
            teamMembersListBox.Name = "teamMembersListBox";
            teamMembersListBox.Size = new Size(246, 454);
            teamMembersListBox.TabIndex = 20;
            // 
            // createTeamButton
            // 
            createTeamButton.FlatAppearance.BorderColor = Color.Silver;
            createTeamButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createTeamButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createTeamButton.FlatStyle = FlatStyle.Flat;
            createTeamButton.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);
            createTeamButton.ForeColor = SystemColors.MenuHighlight;
            createTeamButton.Location = new Point(260, 567);
            createTeamButton.Name = "createTeamButton";
            createTeamButton.Size = new Size(260, 49);
            createTeamButton.TabIndex = 21;
            createTeamButton.Text = "Create Team";
            createTeamButton.UseVisualStyleBackColor = true;
            createTeamButton.Click += createTeamButton_Click;
            // 
            // removeTeamMemberButton
            // 
            removeTeamMemberButton.FlatAppearance.BorderColor = Color.Silver;
            removeTeamMemberButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            removeTeamMemberButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            removeTeamMemberButton.FlatStyle = FlatStyle.Flat;
            removeTeamMemberButton.ForeColor = SystemColors.MenuHighlight;
            removeTeamMemberButton.Location = new Point(649, 107);
            removeTeamMemberButton.Name = "removeTeamMemberButton";
            removeTeamMemberButton.Size = new Size(121, 79);
            removeTeamMemberButton.TabIndex = 22;
            removeTeamMemberButton.Text = "Remove Selected";
            removeTeamMemberButton.UseVisualStyleBackColor = true;
            removeTeamMemberButton.Click += removeTeamMemberButton_Click;
            // 
            // CreateTeamForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(784, 642);
            Controls.Add(removeTeamMemberButton);
            Controls.Add(createTeamButton);
            Controls.Add(teamMembersListBox);
            Controls.Add(addNewMemberBox);
            Controls.Add(addMemberButton);
            Controls.Add(teamDropDown);
            Controls.Add(selctNewMemberLabel);
            Controls.Add(teamNameTextbox);
            Controls.Add(teamNameLabel);
            Controls.Add(createTeamLabel);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "CreateTeamForm";
            Text = "Create Team";
            addNewMemberBox.ResumeLayout(false);
            addNewMemberBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label createTeamLabel;
        private Label teamNameLabel;
        private TextBox teamNameTextbox;
        private Label selctNewMemberLabel;
        private ComboBox teamDropDown;
        private Button addMemberButton;
        private GroupBox addNewMemberBox;
        private Label firstNameLabel;
        private TextBox firstNameValue;
        private Label cellphoneLabel;
        private TextBox cellphoneNumberValue;
        private Label emailLabel;
        private TextBox emailValue;
        private Label lastNameLabel;
        private TextBox lastNameValue;
        private Button createMemberButton;
        private ListBox teamMembersListBox;
        private Button createTeamButton;
        private Button removeTeamMemberButton;
    }
}