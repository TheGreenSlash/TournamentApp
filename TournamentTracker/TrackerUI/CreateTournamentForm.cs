using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrackerLibrary;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class CreateTournamentForm : Form, IPrizeRequester, ITeamRequester
    {
        List<TeamModel> availableTeams = GlobalConfig.Connection.GetTeam_All();
        List<TeamModel> selectedTeams = new List<TeamModel>();
        List<PrizeModel> selectedPrizes = new List<PrizeModel>();
        public CreateTournamentForm()
        {
            InitializeComponent();
            InitializeLists();
        }
        //refreshes the listboxes after changes are made
        private void InitializeLists()
        {

            teamDropDown.DataSource = null;
            teamDropDown.DataSource = availableTeams;
            teamDropDown.DisplayMember = "TeamName";

            playersListbox.DataSource = null;
            playersListbox.DataSource = selectedTeams;
            playersListbox.DisplayMember = "TeamName";

            prizeListBox.DataSource = null;
            prizeListBox.DataSource = selectedPrizes;
            prizeListBox.DisplayMember = "PlaceName";
        }

        private void createTournamentLabel_Click(object sender, EventArgs e)
        {

        }

        private void t1ScoreValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void createTeamLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateTeamForm tf = new CreateTeamForm(this);
            tf.Show();

        }
        //add teams from dropdown to listbox
        private void addTeamButton_Click(object sender, EventArgs e)
        {
            TeamModel t = (TeamModel)teamDropDown.SelectedItem;

            if (t != null)
            {
                availableTeams.Remove(t);
                selectedTeams.Add(t);

                InitializeLists();
            }
        }
        //removes selected team from box to dropdown, doesn't delete
        private void deleteSelectedTeam_Click_1(object sender, EventArgs e)
        {
            TeamModel t = (TeamModel)playersListbox.SelectedItem;
            if (t != null)
            {

                selectedTeams.Remove(t);
                availableTeams.Add(t);

                InitializeLists();
            }
        }
        private void matchupListbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CreateTournamentForm_Load(object sender, EventArgs e)
        {

        }

        private void createPrizeButton_Click(object sender, EventArgs e)
        {
            //call the createprizeform
            CreatePrizeForm frm = new CreatePrizeForm(this);
            frm.Show();
        }

        public void PrizeComplete(PrizeModel model)
        {
            //adding the returned prize model to our list
            selectedPrizes.Add(model);
            InitializeLists();
        }

        public void TeamCreated(TeamModel t)
        {
            selectedTeams.Add(t);
            InitializeLists();
        }
        //removes selected prize from box, doesn't delete it tho
        private void deleteSelectedPrize_Click(object sender, EventArgs e)
        {
            PrizeModel p = (PrizeModel)prizeListBox.SelectedItem;

            selectedPrizes.Remove(p);
            InitializeLists();
        }

        private void createTournamentButton_Click(object sender, EventArgs e)
        {
            //validate data
            decimal fee = 0;
            bool feeAcceptable = decimal.TryParse(entryFeeValue.Text, out fee); 

            if (!feeAcceptable)
            {
                MessageBox.Show("Enter a valid entry fee", "Invalid Fee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (tournamentNameBox.Text.StartsWith(" "))
            {
                MessageBox.Show("Tournament must have a name.", "Name not specified", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // create tournament model and its parts
            TournamentModel tm = new TournamentModel();

            tm.TournamentName = tournamentNameBox.Text;
            tm.EntryFee = fee;

            tm.Prizes = selectedPrizes;
            tm.EnteredTeams = selectedTeams;

            // make matchups
            TournamentLogic.CreateRounds(tm);


            //call the tournament to load it kinda
            GlobalConfig.Connection.CreateTournament(tm);

            tm.AlertUsersToNewRound();

            

            TournamentViewerForm frm = new TournamentViewerForm(tm);
            frm.Show();
            
            this.Close();
        }
    }
}
