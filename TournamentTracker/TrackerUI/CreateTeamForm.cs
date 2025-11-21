using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrackerLibrary;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class CreateTeamForm : Form
    {

        private List<PersonModel> availableTeamMembers = GlobalConfig.Connection.GetPerson_All();
        private List<PersonModel> selectedTeamMembers = new List<PersonModel>();

        private ITeamRequester callingForm;
        public CreateTeamForm(ITeamRequester caller)
        {
            InitializeComponent();

            callingForm = caller;
            WireUpLists();
        }

        
        private void WireUpLists()
        {
            teamDropDown.DataSource = null;

            teamDropDown.DataSource = availableTeamMembers;
            teamDropDown.DisplayMember = "FullName";

            teamMembersListBox.DataSource = null;

            teamMembersListBox.DataSource = selectedTeamMembers;
            teamMembersListBox.DisplayMember = "FullName";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// starts when the create member button is clicked and create a new member entry
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void createMemberButton_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                PersonModel p = new PersonModel();
                p.FirstName = firstNameValue.Text;
                p.LastName = lastNameValue.Text;
                p.EmailAddress = emailValue.Text;
                p.CellphoneNumber = cellphoneNumberValue.Text;

                GlobalConfig.Connection.CreatePerson(p);

                selectedTeamMembers.Add(p);
                WireUpLists();

                firstNameValue.Text = "";
                lastNameValue.Text = "";
                emailValue.Text = "";
                cellphoneNumberValue.Text = "";

            }
            else
            {
                MessageBox.Show("You need to fill in all fields");
            }


        }

        private bool ValidateForm()
        {
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            string email = emailValue.Text;
            Match match = regex.Match(email);   

            if (firstNameValue.Text.StartsWith(" "))
            {
                return false;
            }
            if (lastNameValue.Text.StartsWith(" "))
            {
                return false;
            }
            if (emailValue.Text.StartsWith(" ") || !match.Success)
            {
                return false;
            }
            if (cellphoneNumberValue.Text.StartsWith(" ") || !(cellphoneNumberValue.Text.StartsWith("98") || cellphoneNumberValue.Text.StartsWith("97")))
            {
                return false;

            }

            return true;
        }

        private void addMemberButton_Click(object sender, EventArgs e)
        {
            PersonModel p = (PersonModel)teamDropDown.SelectedItem;

            if (p != null)
            {
                availableTeamMembers.Remove(p);
                selectedTeamMembers.Add(p);

                WireUpLists();
            }


        }

        private void teamDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void removeTeamMemberButton_Click(object sender, EventArgs e)
        {
            PersonModel p = (PersonModel)teamMembersListBox.SelectedItem;
            if (p != null)
            {

                selectedTeamMembers.Remove(p);
                availableTeamMembers.Add(p);

                WireUpLists();
            }

        }
        private bool ValidateTeamForm()
        {

            if (teamNameTextbox.Text.StartsWith(" "))
            {
                return false;
            }
            else
            {
                return true;
            }
            
        }

        private void createTeamButton_Click(object sender, EventArgs e)
        {
            if (ValidateTeamForm())
            {
                TeamModel t = new TeamModel();

                t.TeamName = teamNameTextbox.Text;
                t.TeamMembers = selectedTeamMembers;

                GlobalConfig.Connection.CreateTeam(t);
                callingForm.TeamCreated(t);

                this.Close();
            }
            else
            {
                teamNameTextbox.Text = "";
                MessageBox.Show("Enter a TeamName", "Team Name Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


        }
    }
}
